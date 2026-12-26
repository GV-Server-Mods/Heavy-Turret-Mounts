<#
.SYNOPSIS
  Reads the mod's names and descriptions in every language with the game's own text code, as the G-menu does.
  setk's engine leaves the {LOC:...} lookup off, so no scenario can check them.
  Needs Windows PowerShell 5.1: the game's DLLs are .NET Framework.
#>
param([string] $Game = 'C:\Program Files (x86)\Steam\steamapps\common\SpaceEngineers')
$ErrorActionPreference = 'Stop'
$bin = Join-Path $Game 'Bin64'
$data = Join-Path (Split-Path $PSScriptRoot) 'Content\Data'
[Environment]::CurrentDirectory = $bin
foreach ($dll in 'VRage.Library', 'VRage', 'VRage.Math', 'VRage.Game') { [void][Reflection.Assembly]::LoadFrom((Join-Path $bin "$dll.dll")) }
[VRage.FileSystem.MyFileSystem]::Init((Join-Path $Game 'Content'), $env:TEMP, 'Mods', $null)

[VRage.MyXmlSerializerManager]::RegisterSerializer([VRage.Game.ObjectBuilders.MyObjectBuilder_Localization])   # the game registers all its file types at start
$texts = [VRage.Game.Localization.MyLocalization]::Static
$texts.InitLoader([Action] {})
$bundle = New-Object 'VRage.Game.Localization.MyLocalization+MyBundle'
$bundle.FilePaths = New-Object 'System.Collections.Generic.List[string]'
Get-ChildItem (Join-Path $data 'Localization') -Filter *.sbl | ForEach-Object { $bundle.FilePaths.Add($_.FullName) }
$texts.LoadBundle($bundle, $null, $true)

$keys = Get-ChildItem $data -Filter *.sbc | Select-String '\{LOC:[^}]+\}' -AllMatches | ForEach-Object { $_.Matches.Value } | Sort-Object -Unique
$codes = 'cs-CZ sk-SK de-DE ru-RU es-ES fr-FR it-IT da-DK nl-NL is-IS pl-PL fi-FI hu-HU pt-BR et-EE nb-NO es sv-SE ca-ES hr-HR ro-RO uk-UA tr-TR lv-LV zh-CN ja-JP' -split ' '   # MyLanguage.ConvertLangEnum
function Read-Text($key, $language) { $texts.Switch($language); [VRage.MyTexts]::GetString([VRage.Utils.MyStringId]::GetOrCompute($key)) }

$bad = @()
if ($keys.Count -ne 4) { $bad += "expected 4 text keys in the .sbc files, found $($keys.Count)" }
foreach ($key in $keys) {
    if (-not [VRage.MyTexts]::MatchesReplaceFormat($key)) { $bad += "$key is not a text key to the game" }
    $english = Read-Text $key 'en-US'
    if (-not $english -or $english -match '_|LOC') { $bad += "$key has no English text: '$english'" }
    if ((Read-Text $key 'xx-XX') -ne $english) { $bad += "$key does not fall back to English" }
    foreach ($code in $codes) {
        $text = Read-Text $key $code
        if (-not $text -or $text -eq $english -or $text -match '_|LOC') { $bad += "$key in ${code}: '$text'" }
        if ($key -match '(\dx\d)x1' -and $text -notmatch $Matches[1]) { $bad += "$key in $code lacks its size: '$text'" }
    }
}
if ($bad) { $bad; exit 1 }
"names: $($keys.Count) texts in $($codes.Count + 1) languages, for example '$(Read-Text $keys[1] 'de-DE')' and '$(Read-Text $keys[1] 'fr-FR')'"
