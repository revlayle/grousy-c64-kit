<#
.SYNOPSIS
Makes one download of the kit: dist/grousy-c64-kit-<version>-<rid>.zip.

.DESCRIPTION
The zip has one folder with c64kit, which runs without .NET, and modules/, starter/, examples/, docs/guide.md,
README.md and LICENSE. These files come from the last commit, so that nothing a build left behind is in the zip.
The release workflow (.github/workflows/release.yml) runs this script on each system. To try it by hand:

  pwsh tools/package.ps1 win-x64

Make a Linux or macOS zip on that system: Windows does not keep the mark that says a file is a program.

.PARAMETER Rid
.NET's name for the system: win-x64, linux-x64, osx-x64 or osx-arm64.

.PARAMETER Version
The kit's version. By default, the one in C64Kit.csproj.

.PARAMETER Ref
The tag or commit for links to files that are not in the zip. By default, the last commit.
#>
param([Parameter(Mandatory)][string] $Rid, [string] $Version, [string] $Ref)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true        # a program that fails stops the script
$GitHub = 'https://github.com/revlayle/grousy-c64-kit'

Set-Location "$PSScriptRoot/.."
if (-not $Version) { $Version = ([xml](Get-Content -Raw tools/C64Kit/C64Kit.csproj)).SelectSingleNode('//Version').InnerText }
if (-not $Ref) { $Ref = git rev-parse HEAD }
$name = "grousy-c64-kit-$Version-$Rid"
$folder = "dist/$name"
if (Test-Path $folder) { Remove-Item -Recurse -Force $folder }
if (Test-Path "$folder.zip") { Remove-Item "$folder.zip" }

dotnet publish tools/C64Kit -c Release -r $Rid "-p:Version=$Version" -p:DebugType=none -o $folder
git archive --output "$folder.tar" HEAD modules starter examples docs/guide.md README.md LICENSE
tar -xf "$folder.tar" -C $folder
Remove-Item "$folder.tar"

# A relative link to a file that is not in the zip becomes its address on GitHub.
$root = (Resolve-Path $folder).Path
foreach ($page in Get-ChildItem $folder -Recurse -Filter *.md) {
    $text = [IO.File]::ReadAllText($page.FullName)
    $new = [regex]::Replace($text, '\]\((?!#|[a-z]+:)([^)#\s]+)(#[^)\s]*)?\)', {
        param($link)
        $file = [IO.Path]::GetFullPath($link.Groups[1].Value, $page.DirectoryName)
        if (Test-Path -LiteralPath $file) { return $link.Value }
        $path = [IO.Path]::GetRelativePath($root, $file).Replace('\', '/')
        try { $kind = git cat-file -t "HEAD:$path" 2>$null }        # blob or tree, as in GitHub's addresses
        catch { throw "$($page.FullName): the link '$($link.Groups[1].Value)' names nothing in the repository" }
        "]($GitHub/$kind/$Ref/$path$($link.Groups[2].Value))"
    })
    if ($new -cne $text) { [IO.File]::WriteAllText($page.FullName, $new) }
}

# Compress-Archive does not keep the mark that says a file is a program. zip does.
if ($IsWindows) { Compress-Archive -Path $folder -DestinationPath "$folder.zip" }
else { Push-Location dist; zip -qr "$name.zip" $name; Pop-Location }
Write-Host "$folder.zip"
