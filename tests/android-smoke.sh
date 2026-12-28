#!/usr/bin/env bash
set -euo pipefail
trap 'adb logcat -d -t 300 >&2 || true' ERR
apk="$1"
pkg="br.com.prezaofree.monitor"
adb wait-for-device
test "$(adb shell getprop ro.build.version.sdk | tr -d '\r')" = "36"
adb shell wm size 1080x2400
adb shell wm density 420
adb shell input keyevent 82
adb install -r "$apk"
component="$(adb shell cmd package resolve-activity --brief -a android.intent.action.MAIN -c android.intent.category.LAUNCHER -p "$pkg" | tr -d '\r' | tail -n 1)"
[[ "$component" == "$pkg/"* ]]
adb shell am start -W -n "$component"
dump() {
  adb shell uiautomator dump /sdcard/fpzr-smoke.xml >/dev/null
  adb pull /sdcard/fpzr-smoke.xml /tmp/fpzr-smoke.xml >/dev/null 2>&1
}
wait_text() {
  local desired="$1"
  for i in $(seq 1 12); do
    if dump && grep -Fq "text=\"$desired\"" /tmp/fpzr-smoke.xml; then
      return 0
    fi
    sleep 2
  done
  cat /tmp/fpzr-smoke.xml >&2 || true
  return 1
}
wait_text "Simulador de anúncios"
coords="$(python3 - <<'PY'
import re
from xml.etree import ElementTree as ET
root = ET.parse('/tmp/fpzr-smoke.xml')
node = next(n for n in root.iter('node') if n.get('text') == 'Iniciar simulação')
x1, y1, x2, y2 = map(int, re.findall(r'\d+', node.attrib['bounds']))
assert x2 > x1 and y2 > y1
print((x1+x2)//2, (y1+y2)//2)
PY
)"
read -r x y <<< "$coords"
adb shell input tap "$x" "$y"
wait_text "Simulação concluída"
grep -Fq 'text="3 de 3"' /tmp/fpzr-smoke.xml
grep -Fq 'text="30"' /tmp/fpzr-smoke.xml
adb shell pidof "$pkg"
echo "Android 16: launcher and three local simulated ads verified."
