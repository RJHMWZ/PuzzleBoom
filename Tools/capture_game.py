"""Capture running game states through Unity MCP, without desktop input."""
import json
from pathlib import Path
import time
from unity_mcp import command

out=Path(__file__).resolve().parents[1]/'Documentation/Verification'
captures=[]
for state in ['Menu','Classic','Pause','Rush','Puzzles','Flip','Settings']:
    command('manage_editor',{'action':'play'})
    time.sleep(.5)
    result=command('execute_menu_item',{'menuPath':'Bluzzle/Preview/'+state})
    time.sleep(.75)
    result=command('manage_camera',{'action':'screenshot','screenshot_file_name':'game-'+state.lower(),
        'output_folder':'Documentation/Verification','include_image':False})
    print(json.dumps(result))
    captures.append(result)
    time.sleep(.3)
command('execute_menu_item',{'menuPath':'Bluzzle/Preview/Menu'})
(out/'game-captures.json').write_text(json.dumps(captures,indent=2))
