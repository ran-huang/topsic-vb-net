#!/usr/bin/env bash
# 新建一道题解: scripts/new_problem.sh <ModuleName> ["题目标题"]
# 例: scripts/new_problem.sh ABC300A "A - Cat Snuke and a Voyage"
set -euo pipefail

if [ $# -lt 1 ]; then
  echo "Usage: $0 <ModuleName> [title]" >&2
  exit 1
fi

MODULE_NAME="$1"
TITLE="${2:-TODO}"

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
TEMPLATE="$ROOT_DIR/templates/Solution.vb.template"
DEST="$ROOT_DIR/topsic/Solutions/$MODULE_NAME.vb"

if [ -e "$DEST" ]; then
  echo "Error: $DEST already exists" >&2
  exit 1
fi

sed -e "s/{{MODULE_NAME}}/$MODULE_NAME/g" \
    -e "s/{{PROBLEM_TITLE}}/$TITLE/g" \
    "$TEMPLATE" > "$DEST"

echo "Created $DEST"
