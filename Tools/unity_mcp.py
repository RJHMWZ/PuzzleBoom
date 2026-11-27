"""Use the installed Unity MCP server HTTP command API, without desktop automation."""
import argparse
import json
from pathlib import Path
import urllib.request

BASE = 'http://127.0.0.1:8080'

def command(name, params):
    payload = json.dumps({'type': name, 'params': params, 'unity_instance': 'PuzzleBoom'}).encode()
    request = urllib.request.Request(BASE + '/api/command', data=payload, headers={'Content-Type':'application/json'})
    with urllib.request.urlopen(request, timeout=55) as response:
        result = json.load(response)
    return result

if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('action', choices=['state','refresh','play','stop','errors','clear','menu','capture','request'])
    parser.add_argument('value', nargs='?')
    args = parser.parse_args()
    presets = {
        'state': ('manage_scene', {'action':'get_active'}),
        'refresh': ('refresh_unity', {'mode':'force','scope':'all','compile':'request','wait_for_ready':True}),
        'play': ('manage_editor', {'action':'play'}),
        'stop': ('manage_editor', {'action':'stop'}),
        'errors': ('read_console', {'action':'get','types':['error','warning'],'count':30,'includeStacktrace':True}),
        'clear': ('read_console', {'action':'clear'}),
        'menu': ('execute_menu_item', {'menuPath':args.value})
        ,'capture': ('manage_scene', {'action':'screenshot','fileName':args.value or 'bluzzle','outputFolder':'Documentation/Verification','includeImage':False,'superSize':1})
    }
    if args.action == 'request':
        data = json.loads(Path(args.value).read_text(encoding='utf-8-sig'))
        result = command(data['type'], data.get('params',{}))
    else:
        result = command(*presets[args.action])
    print(json.dumps(result,ensure_ascii=False,indent=2))
