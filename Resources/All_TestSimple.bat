@ECHO OFF
ECHO Demo Automation Execution Started

set summarypath=C:\Users\ACS\source\repos\AutomationFirstFile\TestSummaryReport

call "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\Tools\vsdevcmd.bat"

VSTest.Console.exe C:\Users\ACS\source\repos\AutomationFirstFile\bin\Debug\AutomationFirstFile.dll ^
/Logger:"trx;LogFileName=%summarypath%\TestResult.trx"

cd C:\Users\ACS\source\repos\AutomationFirstFile\bin\Debug
TrxerConsole.exe "%summarypath%\TestResult.trx"

PAUSE
