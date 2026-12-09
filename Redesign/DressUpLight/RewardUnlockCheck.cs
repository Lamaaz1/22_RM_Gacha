using System;
using System.Reflection;
using Unity.Services.LevelPlay;
using UnityEngine;

public static class RewardUnlockCheck
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static ScenePilotAdsController ads;
    static LevelPlayAdInfo Info(string id) => (LevelPlayAdInfo)Activator.CreateInstance(
        typeof(LevelPlayAdInfo), Private, null, new object[] { "{\"adId\":\"" + id + "\"}" }, null);
    static void Event(string method, LevelPlayAdInfo info)
    {
        typeof(ScenePilotAdsController).GetMethod(method, Private).Invoke(ads,
            method == "HandleRewardGranted" ? new object[] { info, null } : new object[] { info });
    }
    static void Begin(LevelPlayAdInfo info, Action callback)
    {
        typeof(ScenePilotAdsController).GetField("pendingRewardCallback", Private).SetValue(ads, callback);
        Event("HandleRewardedDisplayed", info);
    }
    static void Check(bool valid, string message) { if (!valid) throw new Exception(message); }

    public static void Run()
    {
        var host = new GameObject("Reward callback validation"); host.SetActive(false);
        ads = host.AddComponent<ScenePilotAdsController>();
        var character = host.AddComponent<CharacterButtonScrpt>();
        character.Index = 90210;
        character.Lock = new GameObject("Lock");
        string key = "Character" + character.Index;
        bool existed = PlayerPrefs.HasKey(key); int prior = PlayerPrefs.GetInt(key);
        try
        {
            PlayerPrefs.DeleteKey(key);
            var closedFirst = Info("closed-first");
            Begin(closedFirst, character.Unlock);
            Event("HandleRewardedClosed", closedFirst);
            Check(character.Lock.activeSelf && PlayerPrefs.GetInt(key) == 0, "Closing alone unlocked the character.");
            Event("HandleRewardGranted", closedFirst);
            Check(!character.Lock.activeSelf && PlayerPrefs.GetInt(key) == 1, "Reward after close failed to unlock/save character.");

            int beforeClose = 0;
            var normal = Info("reward-first"); Begin(normal, () => beforeClose++);
            Event("HandleRewardGranted", normal); Event("HandleRewardedClosed", normal);
            Event("HandleRewardGranted", normal);
            Check(beforeClose == 1, "Reward-before-close or duplicate reward failed.");
            typeof(ScenePilotAdsController).GetField("pendingRewardCallback", Private).SetValue(ads, (Action)(() => beforeClose++));
            Event("HandleRewardGranted", normal);
            Check(beforeClose == 1, "An old duplicate reward unlocked a request that has not displayed yet.");
            var awaitingDisplay = Info("awaiting-display");
            Event("HandleRewardedDisplayed", awaitingDisplay);
            Event("HandleRewardGranted", awaitingDisplay); Event("HandleRewardedClosed", awaitingDisplay);
            Check(beforeClose == 2, "New request was lost after ignoring an old duplicate reward.");

            int oldReward = 0, newReward = 0;
            var older = Info("older"); var newer = Info("newer");
            Begin(older, () => oldReward++); Event("HandleRewardedClosed", older);
            Begin(newer, () => newReward++);
            Event("HandleRewardGranted", older);
            Check(oldReward == 1 && newReward == 0, "Late reward was assigned to the wrong character.");
            Event("HandleRewardGranted", newer); Event("HandleRewardedClosed", newer);
            Check(newReward == 1, "New reward was lost.");

            int skippedReward = 0;
            var skipped = Info("skipped"); Begin(skipped, () => skippedReward++);
            Event("HandleRewardedClosed", skipped);
            var next = Info("after-skipped"); Begin(next, () => newReward++);
            Event("HandleRewardGranted", next); Event("HandleRewardedClosed", next);
            Check(skippedReward == 0 && newReward == 2, "Skipped ad granted a reward or blocked next reward.");
            int editorRewards = 0;
            var editorMock = Info("editor_mock_ad_id");
            Begin(editorMock, () => editorRewards++);
            Event("HandleRewardedClosed", editorMock);
            Event("HandleRewardGranted", editorMock);
            Check(editorRewards == 0, "Editor Close granted a reward before the countdown finished.");
            Begin(editorMock, () => editorRewards++);
            typeof(ScenePilotAdsController).GetField("editorMockShownAt", Private).SetValue(ads, Time.timeAsDouble - 5.1d);
            Event("HandleRewardedClosed", editorMock);
            Event("HandleRewardGranted", editorMock);
            Check(editorRewards == 1, "Completed Editor countdown failed to grant a reward.");
            Debug.Log("REWARD_UNLOCK_CHECK_OK: close-before-reward, reward-before-close, duplicate, late reward isolation, skipped ad, character save and lock.");
        }
        finally
        {
            if (existed) PlayerPrefs.SetInt(key, prior); else PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
            UnityEngine.Object.DestroyImmediate(character.Lock);
            UnityEngine.Object.DestroyImmediate(host);
        }
    }
}
