#!/bin/bash
# Runs PlayMode test classes one at a time through the unity CLI and prints each class's counts and failures.
# Usage (run it in the background, it takes minutes):
#   UMGUI_TEST_NAMESPACE=MyGame.Tests bash run_playmode_tests.sh SaveSlotsTests UiPolishTests ...
# Leave UMGUI_TEST_NAMESPACE unset when the test classes have no namespace. Do not edit .cs files while it runs, and
# start no other Unity job. test_status keeps reporting the last finished run until the new one is done, so a class
# only counts as finished when the status is "completed" and its results name that class.
ns="${UMGUI_TEST_NAMESPACE:+$UMGUI_TEST_NAMESPACE.}"
for cls in "$@"; do
  full="$ns$cls"
  pattern="\"$(printf '%s' "$full" | sed 's/\./\\./g')\\."
  timeout 120 unity command run_tests --mode PlayMode --async_tests true --filter "$full" > /dev/null 2>&1
  sleep 10
  r=""
  for i in $(seq 1 120); do
    r=$(timeout 60 unity command test_status 2>&1 | tail -1)
    if echo "$r" | grep -q '"status": *"completed"' && echo "$r" | grep -q "$pattern"; then break; fi
    r=""
    sleep 10
  done
  if [ -z "$r" ]; then echo "== $cls: no result after 20 minutes"; continue; fi
  echo "== $cls: $(echo "$r" | grep -o '"total": [0-9]*, *"passed": [0-9]*, *"failed": [0-9]*, *"skipped": [0-9]*')"
  echo "$r" | grep -o '"FullName": "[^"]*", *"Status": "Failed"[^}]*' | cut -c1-1500
done
