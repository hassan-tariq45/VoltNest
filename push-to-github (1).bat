@echo off
setlocal
cd /d "%~dp0"
echo ================================================
echo  VoltNest: GitHub par sahi structure se upload
echo ================================================
echo Ye script is folder se git repo banati hai aur 9 alag commits mein push karti hai.
echo Purani galat files GitHub se hat jayengi (repo hassan-tariq45/VoltNest).
echo.
if not exist "VoltNest.sln" (
  echo GALAT FOLDER: yahan VoltNest.sln nahi hai. Ye file bahar wale VoltNest folder mein rakhein.
  pause
  exit /b 1
)
set /p OK="Jari rakhne ke liye YES likhein aur Enter dabayein: "
if /i not "%OK%"=="YES" exit /b 0

if exist "VoltNest.Web\.git" rmdir /s /q "VoltNest.Web\.git"
if exist ".git" rmdir /s /q ".git"

git init -q
git branch -M main
git config user.name >nul 2>&1
if errorlevel 1 set /p GN="Apna naam likhein (jaise Muhammad Hussain): "
if defined GN git config user.name "%GN%"
git config user.email >nul 2>&1
if errorlevel 1 set /p GE="Apni GitHub email likhein: "
if defined GE git config user.email "%GE%"

call :c "Add solution and web project setup" VoltNest.sln .gitignore VoltNest.Web/VoltNest.Web.csproj VoltNest.Web/appsettings.json VoltNest.Web/appsettings.Development.json VoltNest.Web/Program.cs
call :c "Add database models and DbContext" VoltNest.Web/Models VoltNest.Web/Data
call :c "Add initial EF Core migration" VoltNest.Web/Migrations
call :c "Add controllers, services and view models" VoltNest.Web/Controllers VoltNest.Web/Services VoltNest.Web/ViewModels VoltNest.Web/Areas/Admin/Controllers
call :c "Add views, admin views, styling and product photos" VoltNest.Web/Views VoltNest.Web/Areas/Admin/Views VoltNest.Web/wwwroot VoltNest.Web/Properties
call :c "Add Docker setup" VoltNest.Web/Dockerfile docker-compose.yml .dockerignore .env.example
call :c "Add unit tests for order service" VoltNest.Tests
call :c "Add GitHub Actions CI workflow" .github
call :c "Add project documentation" docs README.md START-HERE.txt

git add -A
git commit -q -m "Add remaining project files" >nul 2>&1

git remote add origin https://github.com/hassan-tariq45/VoltNest.git
echo.
echo GitHub login ki window aaye to login karein.
git push -u origin main --force
echo.
echo ================================================
echo  Ho gaya. Ab https://github.com/hassan-tariq45/VoltNest kholein.
echo ================================================
pause
exit /b 0

:c
set MSG=%~1
shift
set FILES=
:c_loop
if "%~1"=="" goto c_done
set FILES=%FILES% "%~1"
shift
goto c_loop
:c_done
git add -- %FILES% >nul 2>&1
git commit -q -m "%MSG%" && echo OK: %MSG%
exit /b 0
