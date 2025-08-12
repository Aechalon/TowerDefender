@echo off
echo Starting compression of Unity files...

:: Set source and destination directories
set "SOURCE_DIR=D:\ZKTeckSolutions\TowerDefenderProjectFiles\TowerDefender\TowerDefender\Build\TowerDefender\Build"
set "DEST_DIR=D:\ZKTeckSolutions\hive-app\public\towerdefender\Build"

:: Change to the Unity build directory
cd /d "%SOURCE_DIR%"

echo Creating GZIP versions...
:: Use 7-Zip to create gzipped versions with maximum compression
"C:\Program Files\7-Zip\7z.exe" a -tgzip -mx=9 "TowerDefender.data.unityweb.gz" "TowerDefender.data.unityweb"
"C:\Program Files\7-Zip\7z.exe" a -tgzip -mx=9 "TowerDefender.framework.js.unityweb.gz" "TowerDefender.framework.js.unityweb"
"C:\Program Files\7-Zip\7z.exe" a -tgzip -mx=9 "TowerDefender.wasm.unityweb.gz" "TowerDefender.wasm.unityweb"
"C:\Program Files\7-Zip\7z.exe" a -tgzip -mx=9 "TowerDefender.loader.js.gz" "TowerDefender.loader.js"

echo.
echo File size comparison:
echo Original files:
for %%F in (TowerDefender.data.unityweb TowerDefender.framework.js.unityweb TowerDefender.wasm.unityweb TowerDefender.loader.js) do (
    for %%A in ("%%F") do (
        echo %%~nxF: %%~zA bytes
    )
)

echo.
echo Compressed files:
for %%F in (*.gz) do (
    for %%A in ("%%F") do (
        echo %%~nxF: %%~zA bytes
    )
)

:: Copy both original and compressed files to destination
echo.
echo Copying files to web app directory...
if not exist "%DEST_DIR%" mkdir "%DEST_DIR%"

:: Copy original files
copy /Y "TowerDefender.data.unityweb" "%DEST_DIR%\"
copy /Y "TowerDefender.framework.js.unityweb" "%DEST_DIR%\"
copy /Y "TowerDefender.wasm.unityweb" "%DEST_DIR%\"
copy /Y "TowerDefender.loader.js" "%DEST_DIR%\"

:: Copy compressed files
copy /Y "*.gz" "%DEST_DIR%\"

echo.
echo Deployment complete! Files copied to: %DEST_DIR%
echo.
echo Press any key to exit...
pause