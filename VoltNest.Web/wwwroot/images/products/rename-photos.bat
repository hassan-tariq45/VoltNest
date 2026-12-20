@echo off

cd /d "%~dp0"

echo Renaming photos 1.jpg to 20.jpg to product names...



if exist "1.jpg" (ren "1.jpg" "armor-shield-case.jpg") else echo Missing 1.jpg

if exist "2.jpg" (ren "2.jpg" "clear-crystal-case.jpg") else echo Missing 2.jpg

if exist "3.jpg" (ren "3.jpg" "leather-wallet-case.jpg") else echo Missing 3.jpg

if exist "4.jpg" (ren "4.jpg" "magsafe-silicone-case.jpg") else echo Missing 4.jpg

if exist "5.jpg" (ren "5.jpg" "65w-gan-fast-charger.jpg") else echo Missing 5.jpg

if exist "6.jpg" (ren "6.jpg" "braided-usb-c-cable-2m.jpg") else echo Missing 6.jpg

if exist "7.jpg" (ren "7.jpg" "20w-usb-c-wall-adapter.jpg") else echo Missing 7.jpg

if exist "8.jpg" (ren "8.jpg" "3-in-1-wireless-charging-stand.jpg") else echo Missing 8.jpg

if exist "9.jpg" (ren "9.jpg" "airbeat-wireless-earbuds.jpg") else echo Missing 9.jpg

if exist "10.jpg" (ren "10.jpg" "basspro-over-ear-headphones.jpg") else echo Missing 10.jpg

if exist "11.jpg" (ren "11.jpg" "sport-neckband-earphones.jpg") else echo Missing 11.jpg

if exist "12.jpg" (ren "12.jpg" "wired-earphones-with-mic.jpg") else echo Missing 12.jpg

if exist "13.jpg" (ren "13.jpg" "powermax-20000mah.jpg") else echo Missing 13.jpg

if exist "14.jpg" (ren "14.jpg" "slim-10000mah-power-bank.jpg") else echo Missing 14.jpg

if exist "15.jpg" (ren "15.jpg" "30000mah-laptop-power-bank.jpg") else echo Missing 15.jpg

if exist "16.jpg" (ren "16.jpg" "fitband-pro-smart-band.jpg") else echo Missing 16.jpg

if exist "17.jpg" (ren "17.jpg" "active-smart-watch.jpg") else echo Missing 17.jpg

if exist "18.jpg" (ren "18.jpg" "kids-gps-smart-watch.jpg") else echo Missing 18.jpg

if exist "19.jpg" (ren "19.jpg" "pocket-bluetooth-speaker.jpg") else echo Missing 19.jpg

if exist "20.jpg" (ren "20.jpg" "adjustable-phone-stand.jpg") else echo Missing 20.jpg



echo.

echo Done. Refresh the website in your browser.

pause

