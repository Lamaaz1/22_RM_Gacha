from pathlib import Path
import re, csv, json, hashlib
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

ROOT = Path('D:/UnityProjects/22_RM_Gacha')
OUT = ROOT / 'Reports/GameFunctions'
OUT.mkdir(parents=True, exist_ok=True)

def fingerprint():
    result = {}
    for folder in ['Assets', 'Packages', 'ProjectSettings']:
        for p in (ROOT / folder).rglob('*'):
            if p.is_file():
                result[str(p.relative_to(ROOT))] = hashlib.sha256(p.read_bytes()).hexdigest()
    return result

before = fingerprint()
sources = []
for folder in ['Assets/_Game/Scripts', 'Assets/_RemoteControl/JsonLoader', 'Assets/_RemoteControl/GameReview']:
    sources += sorted((ROOT / folder).rglob('*.cs'))
sources = [p for p in sources if 'Editor' not in p.parts]
methods = []
pattern = re.compile(r'^\s*(?P<access>public|private|protected|internal)?\s*(?:(?:static|async|virtual|override|sealed|new)\s+)*(?P<return>[A-Za-z_][\w.<>,\[\]?]*)\s+(?P<name>[A-Za-z_]\w*)\s*\((?P<args>[^;{}]*?)\)\s*(?:where[^{}]+)?\s*(?:\{|=>)', re.M)
for p in sources:
    text = p.read_text(encoding='utf-8-sig')
    clean = re.sub(r'/\*.*?\*/', lambda m: '\n' * m.group(0).count('\n'), text, flags=re.S)
    clean = re.sub(r'//[^\n]*', '', clean)
    for m in pattern.finditer(clean):
        if m['return'] in ['return', 'new', 'else', 'throw', 'yield']:
            continue
        methods.append([str(p.relative_to(ROOT)).replace('\\','/'), m['access'] or 'private implicite', m['return'], m['name'], re.sub(r'\s+', ' ', m['args']).strip()])
with (OUT / 'Inventaire_methodes.csv').open('w', encoding='utf-8-sig', newline='') as f:
    w = csv.writer(f, delimiter=';')
    w.writerow(['Fichier', 'Visibilite', 'Retour', 'Methode', 'Parametres'])
    w.writerows(methods)

doc = Document()
sec = doc.sections[0]
sec.page_width = Inches(8.5); sec.page_height = Inches(11)
sec.top_margin = sec.bottom_margin = Inches(.65)
sec.left_margin = sec.right_margin = Inches(.75)
for name in ['Normal', 'Title', 'Subtitle', 'Heading 1', 'Heading 2']:
    s = doc.styles[name]
    s.font.name = 'Calibri'; s.font.color.rgb = RGBColor(0, 0, 0)
doc.styles['Normal'].font.size = Pt(11)
doc.styles['Normal'].paragraph_format.space_after = Pt(6)
doc.styles['Normal'].paragraph_format.line_spacing = 1.08
doc.styles['Title'].font.size = Pt(26)
doc.styles['Heading 1'].font.size = Pt(19)
doc.styles['Heading 2'].font.size = Pt(12)
doc.styles['Heading 1'].paragraph_format.space_after = Pt(10)
for style in ['Heading 1', 'Heading 2']:
    doc.styles[style].paragraph_format.keep_with_next = True
header = sec.header.paragraphs[0]
header.text = 'Gacha Nox   |   Inventaire fonctionnel   |   9 décembre 2026'
header.runs[0].font.size = Pt(9)
footer = sec.footer.paragraphs[0]; footer.alignment = 2
footer.add_run('Rapport de lecture du projet   •   ')
fld = OxmlElement('w:fldSimple'); fld.set(qn('w:instr'), 'PAGE'); footer._p.append(fld)
for r in footer.runs: r.font.size = Pt(9)

def p(text, style=None): return doc.add_paragraph(text, style)
def h(text): doc.add_heading(text, 2)
def page(title): doc.add_page_break(); doc.add_heading(title, 1)
def table(headers, rows, widths):
    t = doc.add_table(rows=1, cols=len(headers)); t.autofit = False
    for c, label, width in zip(t.rows[0].cells, headers, widths):
        c.width = Inches(width); c.text = label
        shade = OxmlElement('w:shd'); shade.set(qn('w:fill'), 'EEEAF5'); c._tc.get_or_add_tcPr().append(shade)
        for r in c.paragraphs[0].runs: r.bold = True
    repeat = OxmlElement('w:tblHeader'); t.rows[0]._tr.get_or_add_trPr().append(repeat)
    for row in rows:
        cells = t.add_row().cells
        for c, text, width in zip(cells, row, widths):
            c.width = Inches(width); c.text = text
            for para in c.paragraphs:
                para.paragraph_format.space_after = Pt(4)
                for r in para.runs: r.font.size = Pt(10.5)
        no_split = OxmlElement('w:cantSplit'); t.rows[-1]._tr.get_or_add_trPr().append(no_split)
    p('')
    return t
def source(text):
    para = p('Sources du projet : ' + text)
    for r in para.runs: r.font.size = Pt(9)

doc.add_heading('Rapport des fonctions du jeu Gacha Nox', 0)
p('Projet Unity 22 RM Gacha', 'Subtitle')
p('État du code consulté le 9 décembre 2026. Rapport destiné au propriétaire du jeu pour identifier les fonctions disponibles, leurs conditions et leurs limites.')
h('Objet et portée')
p('Le projet est un jeu de personnalisation de personnages avec habillage, choix des couleurs, décors, mise en scène et capture d’écran. ScenePilot fournit le contenu distant, le parcours de panneaux et la configuration des annonces. Le code conserve aussi plusieurs modules historiques.')
p('Cette lecture couvre les scripts du jeu, les contrôleurs ScenePilot, les scènes déclarées au build et les ressources de décors. Aucun fichier du jeu, aucune scène, aucun réglage et aucune sauvegarde du joueur ne sont modifiés pour produire ce rapport. Seuls les livrables du dossier Reports sont créés.')
h('Parcours du joueur')
p('Le build déclare deux scènes : StartScene, puis _Game. Le démarrage peut afficher les panneaux et chargements ScenePilot, puis poursuivre vers le jeu. Dans le jeu, le joueur choisit un personnage, sélectionne une catégorie et une partie, change les éléments ou les couleurs, puis choisit un décor. Le mode Studio permet de composer une scène ; le mode View allège l’interface avant la capture.')
h('Module local de démarrage')
p('GachaOnboardingController prévoit quatre étapes : Character, Style, World et Activity. Il gère les choix verrouillés, les boutons Previous et Next, la progression, un récapitulatif, les transitions et la zone sûre de l’écran. Les préférences ne sont enregistrées qu’après validation des quatre étapes. La présence du module ne prouve pas que ce parcours local est celui affiché par la configuration ScenePilot actuelle.')
h('Lecture des statuts')
p('« Présent dans le code » indique une capacité implémentée. Son affichage dépend parfois des références Inspector et du contenu distant. Les essais antérieurs sont identifiés séparément ; cette mission de rapport ne relance ni Play Mode, ni build, ni annonces réelles.')
source('EditorBuildSettings.asset ; StartGame.cs ; GachaOnboardingController.cs ; ScenePilotSequenceExit.cs.')

page('Personnages et personnalisation')
h('Sélection et verrouillage')
p('Le panneau Characters présente les emplacements sur deux colonnes, avec aperçu du personnage, cadre de sélection et indicateur de verrouillage. Un personnage accessible devient le personnage actif. Les aperçus sont synchronisés lorsque sa tenue ou ses couleurs changent.')
p('L’accès dépend du statut initial Active, de la clé locale Character suivie de son index, ou du drapeau RemoveAds. Pour un emplacement fermé, CharacterButtonScrpt demande une annonce avec ShowRewardedFor(Unlock). Le callback Unlock enregistre le déverrouillage et retire le cadenas ; la synchronisation met aussi à jour les emplacements du Studio. Aucun déverrouillage aléatoire de type tirage gacha n’est implémenté par ce bouton.')
h('Les six catégories et leurs parties')
table(['Catégorie', 'Parties disponibles dans le code actuel'], [
    ['Face', 'Eyes, Ears, Brows, Lips, Body, Blush, Nose'],
    ['Clothes', 'Tops ou TShirts, Jackets'],
    ['Hair', 'Front hair ou HairInFront, Back hair ou atTheBack, Tail'],
    ['Hat', 'Caps, Glasses'],
    ['Pants', 'Skirts, Shoes'],
    ['Props', 'Toys']
], [1.1,5.9])
p('L’énumération contient 17 parties. Le prefab RightPanel confirme les sept parties de Face. Les boutons de sous-parties changent selon la catégorie et peuvent utiliser deux rangées lorsque leur nombre dépasse quatre.')
h('Choix des éléments')
p('Le sélecteur affiche trois éléments par page. Les flèches sont désactivées aux limites. Il charge les sprites dans Resources/Sprites et leurs miniatures dans le dossier Icons correspondant. Un clic applique la pièce, conserve la partie réellement ciblée et enregistre le choix du personnage courant.')
p('Le bouton de retrait utilise le sprite 0 lorsqu’il existe. Body est protégé : le retrait remet le corps par défaut plutôt que de faire disparaître le personnage. Le code permet de rétablir le corps et sa couleur de référence.')
source('BodyParts.cs ; LightCustomizePanel.cs ; CharacterButtonScrpt.cs ; LightCharacterPanel.cs ; DressUpScript.cs ; RightPanel.prefab.')

page('Couleurs et sauvegarde locale')
h('Sélecteur de couleur')
p('Le bouton Color ouvre la roue dans le téléphone. La roue choisit la teinte et la saturation ; les bandes Brightness et Opacity règlent la luminosité et la transparence. Un aperçu et le code hexadécimal RGBA sont affichés. Le code hexadécimal est un affichage, pas un champ de saisie identifié dans cette interface.')
p('La couleur s’applique à la partie sélectionnée, puis aux aperçus associés. Back restaure le contenu de la garde-robe. Le bouton est indisponible si l’élément est absent ou si la partie figure dans disabledColorParts ; Eyes est exclu par défaut dans le script, sous réserve des valeurs sérialisées de la scène.')
h('Données conservées sur l’appareil')
table(['Donnée', 'Mécanisme local'], [
    ['Pièce de chaque partie', 'Player suivi de l’index, puis du nom de partie ; valeur = nom du sprite.'],
    ['Couleur personnalisée', 'Même clé avec suffixe RGBA ; les quatre canaux sont stockés en JSON.'],
    ['Ancienne palette', 'Suffixe Color ; l’ancien index reste utilisable en secours.'],
    ['Personnage débloqué', 'Character suivi de l’index ; valeur 1.'],
    ['Décor choisi', 'Background ; identifiant du décor.'],
    ['Musique et effets', 'Music et Sound ; 0 correspond à activé dans ce code.'],
    ['Autres états', 'RemoveAds, SavePermission, préférences du démarrage et état de demande de review.']
], [1.85,5.15])
h('Restauration et compatibilité')
p('Au chargement, le jeu reconstruit les personnages à partir des sprites et couleurs sauvegardés. Une couleur RGBA est prioritaire sur l’ancien index de palette. Si la lecture d’une couleur personnalisée échoue, le code essaie le format historique ou une couleur de repli. Un corps manquant ou invalide revient au corps par défaut.')
p('Ces données utilisent PlayerPrefs. Aucun compte utilisateur ni mécanisme de synchronisation cloud des personnages n’a été identifié dans les scripts examinés. Les positions de la composition Studio ne sont pas enregistrées par les scripts de sauvegarde consultés.')
source('ColorPicker.cs ; SavePanel.cs ; DressUpScript.cs ; SettingsMngr.cs ; ScenePilotNativeReviewController.cs.')

page('Décors Studio capture et réglages')
h('Bibliothèque de décors')
p('Le dossier EmptyFloor contient 20 images JPEG ajoutées au projet. La première série utilise une large surface dégagée ; la seconde rapproche le décor et réduit cette surface. Le panneau affiche jusqu’à 12 choix par page, un cadre de sélection, un badge et le numéro de page. Les identifiants des nouveaux décors commencent à 100.')
p('Le choix met à jour les images de fond des dispositions portrait et paysage et est conservé dans Background. Les anciens décors peuvent rester présents comme ressources de compatibilité ; leur présence ne signifie pas qu’ils sont visibles dans la nouvelle liste.')
h('Studio et mode View')
p('AnimationPanel active le mode Studio et les boutons de personnages accessibles. PlayerSelector permet d’afficher un personnage débloqué dans la scène. DraggableUI déplace les éléments auxquels il est attaché lorsque AnimationMode est actif. Le retour à l’interface normale remet les positions et réactive le personnage 0.')
p('Le nom AnimationPanel ne suffit pas à confirmer un système d’animation : aucun montage de timeline, export vidéo ou enregistrement d’animation n’a été identifié dans ces contrôleurs. View masque les panneaux de personnalisation pour faciliter la visualisation.')
h('Capture et autorisation')
p('TakeScreenshot attend la fin de l’image, lit l’écran et transmet une texture à NativeGallery.SaveImageToGallery, dans l’album MyGameScreenshots. Le jeu possède une fenêtre d’autorisation locale pilotée par SavePermission ; les autorisations système effectives dépendent aussi de NativeGallery et de l’appareil. Aucun test de galerie sur appareil n’est effectué pour ce rapport.')
h('Audio et orientation')
p('Settings propose deux interrupteurs : Music et Sounds. La musique peut être jouée ou arrêtée ; SoundManager gère les clics et changements de tenue, avec priorité au son de tenue si plusieurs sons sont demandés dans la même image. Les réglages sont persistants.')
p('Le projet possède des dispositions portrait et paysage. Toutefois, OrientationUI force actuellement isLandscape à true : le comportement actif est donc le paysage, même si des fonctions de bascule portrait existent. Aucun changement de langue ni curseur de volume n’a été identifié dans ce menu.')
source('LightBackgroundPanel.cs ; BackgroundBtn.cs ; UiMnager.cs ; Player Selector.cs ; DraggableUI.cs ; PermissionSc.cs ; SettingsMngr.cs ; SoundManager.cs ; OrientationUI.cs.')

page('Contenu distant ScenePilot')
h('Téléchargement et cache')
p('RemoteContentController récupère une configuration JSON puis prépare les fichiers requis. Le contrôleur sait télécharger les images, réessayer après un échec, afficher la progression et utiliser des temporisations. Des contrôles de taille et SHA256 sont prévus avant de considérer un fichier comme valide.')
p('Le système distingue configuration active et configuration en attente. Il applique et vérifie les visuels avant de promouvoir le nouveau contenu. Le cache local et les images de repli permettent de continuer avec du contenu déjà disponible ou local selon les réglages ; cela ne garantit pas un premier démarrage hors ligne avec tout le contenu distant.')
h('Panneaux et navigation')
p('Les panneaux statiques et les slides dynamiques peuvent être enregistrés, ordonnés, affichés, masqués et alimentés en images par la configuration. Le code gère les états de sélection, des animations de panneaux, les étapes de chargement, la progression et la continuation après une séquence terminée.')
p('ScenePilotSequenceExit peut activer la racine du jeu, invoquer un événement de continuation et masquer la racine ScenePilot si ce comportement est configuré. LoadNextScene et StartGame fournissent également des points d’entrée pour changer de scène.')
h('Interactions configurables')
p('Un élément peut déclencher une annonce configurée ou ouvrir une URL HTTPS validée. Les panneaux de type Rate Us peuvent demander une review native puis continuer ; un délai de secours évite de rester bloqué lorsque la demande de review ne se termine pas comme prévu.')
h('Validation et diagnostic')
p('Le contrôleur propose une vérification de connexion : URL, identifiant du package, parents UI et événements de fin. Il peut signaler qu’une URL pointe vers un autre package que celui de l’application. Des états de chargement, messages de statut et journaux aident à suivre les erreurs et la configuration appliquée.')
p('La configuration réellement publiée sur ScenePilot reste une donnée externe. Elle n’a pas été modifiée ni téléchargée pour établir ce rapport. Les fonctionnalités décrites sont les capacités du client Unity ; leur activation réelle dépend des données reçues et des références assignées.')
source('RemoteContentController et ses fichiers partiels ; RemoteStaticPanel ; RemoteStaticAdInteraction ; RemoteStaticUrlInteraction ; RemoteStaticLoadingStep ; RemoteEndlessLoading ; RemoteRateUsPanel ; ScenePilotSequenceExit.')

page('Annonces déverrouillage et avis natifs')
h('Formats publicitaires')
p('ScenePilotAdsController pilote LevelPlay : bannière, interstitiel et rewarded. Les réglages distinguent Android et iOS, avec activation générale, activation par plateforme, kill switch, app key et identifiants des unités. Les règles peuvent inclure placements, cadence, intervalle et plafond de session. Le code expose aussi les réglages de consentement et une suite de test.')
p('Les interstitiels sont demandés directement par des boutons ou par une planification automatique avec compte à rebours. Une demande qui arrive pendant le chargement peut être conservée. Le contrôleur gère le rechargement, les erreurs, les pauses et le retour au premier plan. La disponibilité dépend du SDK, des unités et de la configuration reçue.')
h('Contrat de déverrouillage rewarded')
p('ShowRewardedFor reçoit un callback propre à la demande, par exemple Unlock pour un personnage. Seul le signal OnAdRewarded doit attribuer la récompense. La fermeture seule ne débloque rien. Le callback peut être conservé après la fermeture pour un signal de reward tardif, identifié par la même impression publicitaire, et ne doit pas être attribué à une nouvelle demande.')
p('Le mock de LevelPlay 9.5.1 dans Unity Editor émet aussi un reward sur Close anticipé. Le correctif actuel filtre ce cas dans l’Editor : avant les cinq secondes du mock, aucun déverrouillage ; après le compte à rebours et le signal de reward, déverrouillage. Cette règle de simulation n’impose pas une durée fixe aux annonces réelles sur téléphone.')
h('Avis natifs')
p('ScenePilotNativeReviewController prévoit une demande native après du temps de jeu actif, par défaut 260 secondes dans le script. Le délai commence après la séquence statique, est sauvegardé et tient compte de la pause et du focus. Le code évite les annonces plein écran concurrentes. Android utilise Google Play Review ; iOS utilise StoreKit. La présentation effective de la fenêtre reste décidée par la plateforme.')
h('Ancien système Remove Ads')
p('AdsController et AdsMediation existent encore. NoAdsBtn appelle l’ancien AdsController.NoAds, positionne RemoveAds et demande l’ouverture de tous les personnages. Aucun achat intégré avec transaction de boutique n’est établi par ce bouton. Son raccordement complet avec la désactivation des annonces ScenePilot reste à vérifier ; le rapport ne considère pas cette migration comme terminée.')
source('ScenePilotAdsController.cs ; InterstitialAds.cs ; CharacterButtonScrpt.cs ; NoAdsBtn.cs ; AdsController.cs ; ScenePilotNativeReviewController.cs ; GameReviewPanel.cs.')

page('Vérification et inventaire technique')
h('Ce qui a été contrôlé')
p('Pour ce rapport, la vérification est une lecture des fichiers actuels. Les deux scènes de build, les six catégories, l’énumération des 17 parties, les 20 décors JPEG, les clés de sauvegarde et les points d’entrée publicitaires ont été examinés. Aucun test réseau, build complet ou annonce réelle supplémentaire n’a été lancé.')
p('Lors de la correction précédente du rewarded, un test Unity a couvert reward avant et après fermeture, doublons, isolation entre demandes, fermeture sans reward et actualisation du cadenas. Le test a aussi simulé le mock Editor avant et après ses cinq secondes. Ces résultats ciblés ne constituent pas une validation complète du jeu sur appareil.')
h('Points à confirmer sur téléphone')
p('Les annonces réelles et leurs conditions de récompense, le retour d’une pause, la persistance après relancement, la capture et l’autorisation de galerie, la présentation des avis natifs, ainsi que les références Inspector doivent encore être évalués dans un parcours complet. Le rapport ne déclare pas que la totalité du jeu est validée en production.')
h('Limites identifiées dans le code')
p('Le mode paysage est forcé. Une partie du système publicitaire historique subsiste. Des scripts tels que AddCharacterBtn et SavingSystem sont des conteneurs sans fonctionnalité active identifiable. Les méthodes nommées level completed ou les valeurs de récompense coins sont des mécanismes de l’infrastructure ; elles ne prouvent pas l’existence d’un jeu de niveaux ni d’une économie de monnaie jouable.')
p('Aucun système de compte, multijoueur, synchronisation cloud des personnages, export vidéo ou achat intégré finalisé n’a été identifié dans le périmètre examiné. Les sélecteurs et panneaux hérités existent à côté des nouveaux contrôleurs ; leur présence ne garantit pas leur utilisation dans le parcours actif.')
h('Inventaire des méthodes joint')
p(f'Le fichier Inventaire_methodes.csv contient {len(methods)} déclarations de méthodes détectées dans {len(sources)} fichiers de scripts du jeu et de ScenePilot. Il indique le fichier, la visibilité, le retour, le nom et les paramètres. Les méthodes internes et les callbacks Unity sont inclus ; les propriétés, lambdas, constructeurs, outils Editor et SDK tiers sont exclus. Le relevé est une extraction syntaxique, pas une preuve que chaque méthode est appelée dans la scène active.')
h('Absence de modification du jeu')
p('Le rapport et son inventaire sont écrits uniquement dans Reports/GameFunctions. Une comparaison des empreintes des fichiers Assets, Packages et ProjectSettings est effectuée avant et après la génération. Le résultat est conservé dans verification_lecture_seule.json.')
source('Scripts applicatifs sous Assets/_Game/Scripts, Assets/_RemoteControl/JsonLoader et Assets/_RemoteControl/GameReview ; ProjectSettings/EditorBuildSettings.asset ; ressources EmptyFloor.')

doc.save(OUT / 'Rapport_fonctions_Gacha_Nox.docx')
after = fingerprint()
changed = [name for name in set(before) | set(after) if before.get(name) != after.get(name)]
(OUT / 'verification_lecture_seule.json').write_text(json.dumps({'date':'2026-12-09','gameFilesChecked':len(before),'gameFilesChanged':changed,'runtimeScriptsInventoried':len(sources),'methodsDetected':len(methods)}, indent=2), encoding='utf-8')
if changed: raise RuntimeError('Game files changed during report generation: ' + str(changed))
print(json.dumps({'docx':str(OUT / 'Rapport_fonctions_Gacha_Nox.docx'), 'scripts':len(sources),'methods':len(methods),'unchangedGameFiles':len(before)}))
