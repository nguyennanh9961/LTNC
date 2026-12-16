$ErrorActionPreference = 'Stop'
$dte = [Runtime.InteropServices.Marshal]::GetActiveObject('VisualStudio.DTE.18.0')
$path = 'C:\LTNC\24110202-NguyennDuc Anh\GUI\MainForm.Designer.cs'
$source = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Designer.fixed.txt'))
foreach ($document in $dte.Documents) {
    if ($document.FullName -eq $path) {
        $document.Activate()
        $dte.ExecuteCommand('View.ViewCode')
        $text = $document.Object('TextDocument')
        $edit = $text.StartPoint.CreateEditPoint()
        $edit.ReplaceText($text.EndPoint, $source, 0)
        $document.Save()
        Write-Output 'Restored complete initialization, including all seven columns, in the open editor.'
    }
}
