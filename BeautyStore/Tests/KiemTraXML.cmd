@echo off
setlocal
pushd "%~dp0..\BeautyStore_XML" || exit /b 1
set "cc=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%cc%" set "cc=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%cc%" goto noCompiler
set "out=%TEMP%\BeautyStore_Check_%RANDOM%_%RANDOM%"
if exist "%out%" goto failed
mkdir "%out%\Reports" || goto failed
copy /Y "Reports\SanPham.xsd" "%out%\Reports\SanPham.xsd" >nul || goto failed
"%cc%" /nologo /target:exe /main:BeautyStore_XML.XmlTests /out:"%out%\XmlTests.exe" /reference:System.dll,System.Core.dll,System.Configuration.dll,System.Data.dll,System.Data.DataSetExtensions.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Xml.dll,System.Xml.Linq.dll Program.cs Forms\*.cs Pages\*.cs Controls\*.cs Services\*.cs Data\*.cs ..\Tests\XmlTests.cs
if errorlevel 1 goto failed
"%out%\XmlTests.exe"
if errorlevel 1 goto failed
echo OK - All XML tests passed. No SQL changes.
del "%out%\XmlTests.exe" "%out%\test.xml" "%out%\Reports\SanPham.xsd"
rmdir "%out%\Reports"
rmdir "%out%"
popd
pause
exit /b 0
:noCompiler
echo Cannot find .NET Framework C# compiler.
:failed
echo Check failed. See details above.
popd
pause
exit /b 1
