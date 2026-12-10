from pathlib import Path
from xml.sax.saxutils import escape
import json
from docx import Document
from docx.oxml.ns import qn
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, PageBreak, Table, TableStyle
from reportlab.lib.styles import ParagraphStyle
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from pypdf import PdfReader
import subprocess

out = Path('D:/UnityProjects/22_RM_Gacha/Reports/GameFunctions')
pdfmetrics.registerFont(TTFont('Calibri', 'C:/Windows/Fonts/calibri.ttf'))
pdfmetrics.registerFont(TTFont('CalibriBold', 'C:/Windows/Fonts/calibrib.ttf'))
styles = {
 'Normal': ParagraphStyle('body', fontName='Calibri', fontSize=11, leading=14, spaceAfter=6),
 'Title': ParagraphStyle('title', fontName='CalibriBold', fontSize=25, leading=29, spaceAfter=12),
 'Subtitle': ParagraphStyle('sub', fontName='Calibri', fontSize=13, leading=17, spaceAfter=12),
 'Heading 1': ParagraphStyle('h1', fontName='CalibriBold', fontSize=19, leading=23, spaceAfter=11, keepWithNext=True),
 'Heading 2': ParagraphStyle('h2', fontName='CalibriBold', fontSize=12, leading=16, spaceBefore=7, spaceAfter=5, keepWithNext=True),
 'source': ParagraphStyle('source', fontName='Calibri', fontSize=9, leading=11, spaceBefore=3, spaceAfter=4),
 'cell': ParagraphStyle('cell', fontName='Calibri', fontSize=10.5, leading=12.5),
 'th': ParagraphStyle('th', fontName='CalibriBold', fontSize=10.5, leading=12.5)
}
document = Document(out/'Rapport_fonctions_Gacha_Nox.docx')
story = []
paragraphs = {p._p:p for p in document.paragraphs}
tables = {t._tbl:t for t in document.tables}
for element in document.element.body:
 if element in paragraphs:
  para=paragraphs[element]
  if any(br.get(qn('w:type'))=='page' for br in element.iter(qn('w:br'))): story.append(PageBreak()); continue
  if not para.text: continue
  text=para.text
  if text=='Absence de modification du jeu': pass
  if text.startswith('Le rapport et son inventaire sont écrits'):
   text='Le rapport PDF et son inventaire sont écrits uniquement dans Reports/GameFunctions. La comparaison des empreintes de 3 094 fichiers sous Assets, Packages et ProjectSettings ne montre aucune modification pendant la génération. Le résultat est conservé dans verification_lecture_seule.json.'
  style='source' if text.startswith('Sources du projet') else para.style.name
  story.append(Paragraph(escape(text), styles.get(style, styles['Normal'])))
 elif element in tables:
  table=tables[element]
  data=[[Paragraph(escape(c.text), styles['th' if i==0 else 'cell']) for c in r.cells] for i,r in enumerate(table.rows)]
  widths=[float(c.width)/914400*72 for c in table.rows[0].cells]
  layout=Table(data,colWidths=widths,repeatRows=1,hAlign='LEFT')
  layout.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#EEEAF5')),('VALIGN',(0,0),(-1,-1),'TOP'),('LEFTPADDING',(0,0),(-1,-1),7),('RIGHTPADDING',(0,0),(-1,-1),7),('TOPPADDING',(0,0),(-1,-1),6),('BOTTOMPADDING',(0,0),(-1,-1),6),('LINEBELOW',(0,0),(-1,0),.5,colors.HexColor('#C7C0D5')),('LINEBELOW',(0,1),(-1,-1),.25,colors.HexColor('#E5E2EB'))]))
  story.extend([layout,Spacer(1,8)])

def decorate(canvas, doc):
 canvas.setTitle('Rapport des fonctions du jeu Gacha Nox')
 canvas.setAuthor('Rapport de lecture du projet Unity')
 canvas.setFont('Calibri',9)
 canvas.drawString(54,762,'Gacha Nox   |   Inventaire fonctionnel   |   9 décembre 2026')
 canvas.drawRightString(558,28,f'Rapport de lecture du projet   |   {doc.page}')

pdf=out/'Rapport_fonctions_Gacha_Nox.pdf'
SimpleDocTemplate(str(pdf),pagesize=letter,leftMargin=54,rightMargin=54,topMargin=50,bottomMargin=46).build(story,onFirstPage=decorate,onLaterPages=decorate)
render=out/'qa_pdf';render.mkdir(exist_ok=True)
opened=PdfReader(pdf)
subprocess.run(['C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/native/poppler/Library/bin/pdftoppm.exe','-scale-to','1500','-png',str(pdf),str(render/'page')],check=True,creationflags=0x08000000)
stats=[]
for i,page in enumerate(opened.pages):
 stats.append({'page':i+1,'words':len(page.extract_text().split()),'firstLines':page.extract_text().splitlines()[:3]})
(out/'qa_pdf/pages.json').write_text(json.dumps(stats,ensure_ascii=False,indent=2),encoding='utf8')
print(json.dumps(stats,ensure_ascii=False))
