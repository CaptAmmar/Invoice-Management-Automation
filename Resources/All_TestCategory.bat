@ECHO OFF
ECHO Demo Automation Execution Started

:: Path where TRX and HTML will be stored
set testcategory=BookHotel
set summarypath=C:\Users\ACS\source\repos\AutomationFirstFile\TestSummaryReport

:: Load Visual Studio Developer Command Prompt
call "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\Tools\vsdevcmd.bat"

:: Step 1: Run tests and generate TRX report
VSTest.Console.exe C:\Users\ACS\source\repos\AutomationFirstFile\bin\Debug\AutomationFirstFile.dll /TestCaseFilter:"TestCategory=%testcategory%" /Logger:"trx;LogFileName=%summarypath%\BookingHotel_TC001.trx"

:: Step 2: Convert TRX to HTML
cd C:\Users\ACS\source\repos\AutomationFirstFile\bin\Debug
TrxerConsole.exe "%summarypath%\BookingHotel_TC001.trx"

:: Step 3: Move HTML report to TestSummaryReport folder
move "%summarypath%\trx\BookingHotel_TC001.trx.html" "%summarypath%\BookingHotel_TC001.html" >nul

ECHO Report generated at: %summarypath%\BookingHotel_TC001.html
PAUSE
