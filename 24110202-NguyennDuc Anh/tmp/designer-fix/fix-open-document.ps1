$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$dte = [Runtime.InteropServices.Marshal]::GetActiveObject('VisualStudio.DTE.18.0')
Write-Output ('Solution: ' + $dte.Solution.FullName)
foreach ($document in $dte.Documents) {
    if ($document.FullName -eq 'C:\LTNC\24110202-NguyennDuc Anh\GUI\MainForm.cs') {
        $text = $document.Object('TextDocument')
        $edit = $text.StartPoint.CreateEditPoint()
        $source = $edit.GetText($text.EndPoint)
        Write-Output ('Open document saved: ' + $document.Saved)
        $source -split '\r?\n' | Select-String 'class .*MainForm|public .*MainForm\('
        $fixedSource = [regex]::Replace($source, '\bFMainForm\b', 'MainForm')
        if ($fixedSource -ne $source) {
            $source | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'MainForm.open-before-fix.txt') -Encoding UTF8
            $edit.ReplaceText($text.EndPoint, $fixedSource, 0)
            $document.Save()
            Write-Output 'Fixed class name in Visual Studio and saved MainForm.cs.'
        }
        $document.Activate()
    }
}
$dte.ExecuteCommand('View.ViewDesigner')
Write-Output ('Active window: ' + $dte.ActiveWindow.Caption)
foreach ($document in $dte.Documents) {
    if ($document.FullName -eq 'C:\LTNC\24110202-NguyennDuc Anh\Entity\Models.cs') {
        $text = $document.Object('TextDocument')
        $edit = $text.StartPoint.CreateEditPoint()
        $source = $edit.GetText($text.EndPoint)
        $fixedSource = [regex]::Replace($source, '\bFPhongBan\b', 'PhongBan')
        if ($fixedSource -ne $source) {
            $source | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'Models.open-before-fix.txt') -Encoding UTF8
            $edit.ReplaceText($text.EndPoint, $fixedSource, 0)
            $document.Save()
            Write-Output 'Fixed PhongBan class name and saved Models.cs.'
        }
    }
}
