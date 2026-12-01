. "$PSScriptRoot/env.ps1"
& "$PSScriptRoot/../.tools/mgfxc.exe" "$PSScriptRoot/../content/shaders/PostProcess.fx" "$PSScriptRoot/../content/shaders/PostProcess.mgfxo" /Profile:OpenGL
if ($LASTEXITCODE -ne 0) { throw 'Shader compilation failed' }
