#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
steam="$HOME/.local/share/Steam/steamapps/common"
m=${MANAGED:-"$steam/Lethal Company/Lethal Company_Data/Managed"}
b=${BEPINEX_CORE:-"$HOME/.config/r2modmanPlus-local/LethalCompany/profiles/1/BepInEx/core"}
if [[ -z ${CSC_DLL:-} ]]; then
    sdk=$(dotnet --list-sdks | tail -1)
    root=${sdk#*[}
    CSC_DLL="${root%]}/${sdk%% *}/Roslyn/bincore/csc.dll"
fi
mkdir -p bin
compile() {
    dotnet "$CSC_DLL" -nologo -noconfig -nostdlib -target:library -optimize+ -deterministic -unsafe \
        -r:"$m"/{mscorlib,System,System.Core,netstandard,UnityEngine,UnityEngine.CoreModule,UnityEngine.AudioModule,UnityEngine.AnimationModule,UnityEngine.ParticleSystemModule,UnityEngine.PhysicsModule,Assembly-CSharp,Unity.Netcode.Runtime,Unity.Collections}.dll \
        -r:"$b"/{BepInEx,0Harmony}.dll "$@"
}
compile -out:bin/HexiBetterShotgun.dll Plugin.cs Config.cs ShotgunPatch.cs
compile -out:bin/SellBodiesDropFix.dll HostFix/DropFix.cs
