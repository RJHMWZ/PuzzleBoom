"""Capture the running reference through Android's framebuffer, not the emulator window.
Usage: python Tools/capture_reference.py NAME [--tap X Y] [--swipe X1 Y1 X2 Y2 MS] [--back]
"""
import argparse
from pathlib import Path
import subprocess
import time

parser = argparse.ArgumentParser()
parser.add_argument('name')
parser.add_argument('--adb', default='D:/software/MuMuPlayer/nx_main/adb.exe')
parser.add_argument('--serial', default='127.0.0.1:16448')
parser.add_argument('--tap', nargs=2, type=int)
parser.add_argument('--swipe', nargs=5, type=int)
parser.add_argument('--back', action='store_true')
args = parser.parse_args()
adb = [args.adb, '-s', args.serial]
if args.tap:
    subprocess.run(adb + ['shell', 'input', 'tap', *map(str, args.tap)], check=True)
if args.swipe:
    subprocess.run(adb + ['shell', 'input', 'swipe', *map(str, args.swipe)], check=True)
if args.back:
    subprocess.run(adb + ['shell', 'input', 'keyevent', '4'], check=True)
time.sleep(1)
out = Path(__file__).resolve().parents[1] / 'Documentation/Reference/Captures' / (args.name + '.png')
out.parent.mkdir(parents=True, exist_ok=True)
out.write_bytes(subprocess.run(adb + ['exec-out', 'screencap', '-p'], capture_output=True, check=True).stdout)
print(out)
