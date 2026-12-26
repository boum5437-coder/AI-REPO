#!/bin/sh
# Builds AndroidBooster.exe on Linux (needs dotnet-sdk-8.0 and mono-devel for the .NET 2.0 reference assemblies).
set -e
cd "$(dirname "$0")"
REF=/usr/lib/mono/2.0-api
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | tail -1)
mkdir -p out
dotnet "$CSC" -nologo -noconfig -nostdlib -langversion:11 -target:winexe -platform:anycpu -optimize+ -utf8output \
  -r:$REF/mscorlib.dll -r:$REF/System.dll -r:$REF/System.Drawing.dll -r:$REF/System.Windows.Forms.dll \
  -win32icon:src/app.ico -out:out/AndroidBooster.exe src/*.cs
cp src/app.config out/AndroidBooster.exe.config
