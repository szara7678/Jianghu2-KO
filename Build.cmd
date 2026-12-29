@echo off
setlocal
pushd "%~dp0"
where py >nul 2>&1
if errorlevel 1 goto usepython
py -3 -I build_patch.py
goto end
:usepython
where python >nul 2>&1
if errorlevel 1 goto help
python -I build_patch.py
goto end
:help
echo Python 3.10+ required. https://www.python.org/downloads/windows/
:end
pause
popd
