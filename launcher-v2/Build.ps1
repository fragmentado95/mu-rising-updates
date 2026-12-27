$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if(-not (Test-Path -LiteralPath $compiler)){throw 'Instale o .NET Framework 4.x Developer Tools.'}
$ui=Join-Path $root 'ui'
$launcher=Join-Path $root 'launcher\Mu-Rising.exe'
$setup=Join-Path $root 'setup\Mu-Rising-Setup.exe'
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($launcher)) | Out-Null
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($setup)) | Out-Null
$refs=@('/reference:System.Web.Extensions.dll','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll','/reference:System.IO.Compression.dll','/reference:System.IO.Compression.FileSystem.dll')
$icon=Join-Path $root 'brand\mu-rising.ico'
$arguments=@('/nologo','/target:winexe','/platform:x64',('/out:'+$launcher),('/win32icon:'+$icon))+$refs
foreach($name in @('index.html','style.css','app.js','knight.jpg','mu-logo.png','crown-imperial.svg','news-scroll.svg')){
 $arguments+=('/resource:'+(Join-Path $ui $name)+','+$name)
}
$arguments+=(Join-Path $root 'src\Launcher.cs')
& $compiler @arguments
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar launcher.'}
$hash=(Get-FileHash -LiteralPath $launcher -Algorithm SHA256).Hash.ToLowerInvariant()
$manifest=@{version='1.3.1';url='launcher/Mu-Rising.exe';sha256=$hash;notes='Launcher leve com pacotes do GitHub.'} | ConvertTo-Json
[IO.File]::WriteAllText((Join-Path $root 'launcher-manifest.json'),$manifest,(New-Object Text.UTF8Encoding $false))
$template=[IO.File]::ReadAllText((Join-Path $root 'src\Setup.cs')).Replace('__LAUNCHER_SHA256__',$hash)
$temp=Join-Path ([IO.Path]::GetTempPath()) ('MuRisingSetup-'+[Guid]::NewGuid().ToString('N')+'.cs')
try{
 [IO.File]::WriteAllText($temp,$template,(New-Object Text.UTF8Encoding $false))
 & $compiler /nologo /target:winexe /platform:x64 ('/out:'+$setup) ('/win32icon:'+$icon) ('/resource:'+(Join-Path $root 'brand\brand.png')+',brand.png') /reference:System.Windows.Forms.dll /reference:System.Drawing.dll $temp
 if($LASTEXITCODE -ne 0){throw 'Falha ao compilar instalador.'}
}finally{if(Test-Path -LiteralPath $temp){[IO.File]::Delete($temp)}}
Get-Item $launcher,$setup | Select-Object Name,Length
