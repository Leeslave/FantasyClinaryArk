import pathlib, hashlib, json, re, collections, argparse

root=pathlib.Path.cwd()
parser=argparse.ArgumentParser(description='Compare an external Unity Assets copy with the main Assets folder.')
parser.add_argument('--source', type=pathlib.Path, required=True)
parser.add_argument('--assets', type=pathlib.Path, default=root/'Assets')
parser.add_argument('--output', type=pathlib.Path, default=root/'Logs/TmpAssetsAudit.json')
args=parser.parse_args()
source=args.source.resolve()
assets=args.assets.resolve()
if not source.is_dir() or not assets.is_dir():
    parser.error('Both source and assets must be existing folders.')
rows=[]
for file in sorted(source.rglob('*')):
    if not file.is_file(): continue
    relative=file.relative_to(source)
    target=assets/relative
    same=target.is_file() and hashlib.sha256(file.read_bytes()).digest()==hashlib.sha256(target.read_bytes()).digest()
    rows.append({'path':relative.as_posix(),'same':same,'bytes':file.stat().st_size})
runtime=[]
for file in assets.rglob('*.cs'):
    if 'Editor' in file.relative_to(assets).parts: continue
    for line_number,line in enumerate(file.read_text(encoding='utf-8-sig').splitlines(),1):
        # Search code, excluding single-line comments, for tmp directory references.
        code=line.split('//',1)[0]
        if re.search(r'(?i)\btmp[/\\]|ScenarioStageQA|StashReview|AIStudioHistoryWork',code):
            runtime.append({'file':file.relative_to(root).as_posix(),'line':line_number,'text':line.strip()})
counts=collections.Counter(pathlib.Path(row['path']).suffix.lower() for row in rows)
report={'checked_on':'2026-12-04','source':str(source),'destination':str(assets),'compared_files':len(rows),'identical_files':sum(row['same'] for row in rows),'missing_or_different':[r['path'] for r in rows if not r['same']],'extensions':dict(counts),'runtime_tmp_path_references':runtime,'classifications':{'tmp/ScenarioStageQA/Assets':'Unity game assets; all compared against main Assets','tmp/ScenarioStageQA/Library':'Unity generated cache; excluded from game assets','tmp/ScenarioStageQA/Logs':'Editor and verification logs','tmp/ScenarioStageQA/Packages':'Separate project package configuration; main Packages not changed','tmp/ScenarioStageQA/ProjectSettings':'Separate project settings; main settings not overwritten','tmp/AIStudioHistoryWork':'C:/AIStudio local chat-history UI work; unrelated to this Unity game','tmp/StashReview':'Copies, backups, and staging files used for stash recovery; not runtime inputs','tmp/*.py':'One-time code-editing, packaging and audit scripts; not runtime inputs','tmp/idle_inventory.txt':'Historical audit inventory'},'files':rows,'limits':'File/hash and runtime source path inspection only. No new full playthrough or WebGL build.'}
out=args.output
out.parent.mkdir(parents=True,exist_ok=True)
out.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k not in ('files','classifications')},ensure_ascii=False,indent=2))
assert not report['missing_or_different'] and not runtime
