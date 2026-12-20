@echo off
cd /d "%~dp0"
if not exist ".git" (
  echo GALAT FOLDER: yahan .git nahi hai. Bahar wale VoltNest folder mein rakho.
  pause
  exit /b 1
)
git add -A
git commit -m "Fix CI smoke test: wait until app is ready"
git push
echo.
echo Ho gaya. GitHub ka Actions page kholein.
pause
