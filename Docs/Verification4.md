# SmartPackager 4.0 verification

## Package and examples

On 29 December 2026, the [local package](Using4.md#local-package) was installed in a fresh .NET 10 console project on Windows x64. Each complete [README example](../README.md#1-упаковать-значение) replaced `Program.cs` in turn. The vector used 12 bytes with both overloads. The player round trip produced `7 95 0`. The adapter wrote `0102` and restored `513`. The [inventory example](../Examples/Inventory/Program.cs) and the [3.1 migration self-test](Documents4.md#moving-a-trusted-31-save) also passed.

## Compare the contract before deployment

Build the consuming project with `-p:EmitCompilerGeneratedFiles=true`. The generator emits a comment-only `SmartPackager.schema.g.cs` next to its source. It contains ordinally sorted paths and type descriptions, enum member values, group positions, document field numbers, revisions, aliases, defaults and converters. Each root includes its reachable types. There is no per-message check or schema payload.

Example in a project directory with a single target framework, using PowerShell 7.

```powershell
dotnet build -c Release -p:EmitCompilerGeneratedFiles=true
$file = Get-ChildItem ./obj/Release -Recurse -Filter SmartPackager.schema.g.cs -File
Copy-Item -LiteralPath $file.FullName -Destination ./game.spbaseline
```

Review this file and keep it in version control. Add it as an input to subsequent builds.

```xml
<ItemGroup>
  <AdditionalFiles Include="game.spbaseline" />
</ItemGroup>
```

A missing, added or changed record causes `SP4002`. For example, swapping the numeric values for `Bow` and `Sword` changes the enum row even when the underlying integer width stays the same. Reordering the source declarations alone does not. The generator reports up to 32 differences and a remaining count. A change to a Compatible document can be a valid migration and still require an explicit baseline update.

Automatic requests have stable `local/<type>` paths. Adding a local pack call can add a row to the SmartPackager baseline. An equivalent explicit root already has its own entry. Local requests do not create exports or add RPC methods to an EMI baseline. Use the same adapter name, version and representation for a shared wire type.

Compare the previous and current files with [Compare-Schema.ps1](../tools/Compare-Schema.ps1). Use `-FailOnChange` to fail a CI step. To accept an intended change, review both files and replace the saved baseline in the same change as the protocol update. Use a single baseline per generator per compilation.

```powershell
./tools/Compare-Schema.ps1 -Baseline ./game.spbaseline -Current $file.FullName | Format-List
```

EMI uses the same mechanism for `EMI.schema.g.cs` and `.emibaseline`. The role of each repeated argument type is part of the RPC contract. An argument name supplies the default role. Use `[RpcArgument("x")]` to preserve a stable role across a local rename. Caller parameters and cancellation tokens are excluded. Compare only files from the same generator. The generated baselines stay local.

## Functional parity

[Parity.csv](Parity.csv) maps all 215 test names from [SP.Tests](../SP.Tests/Tests) to their equivalents in [SP.ParityTests](../SP.ParityTests). The latter compiles the original model sources against 4.0 and invokes generated codecs directly. Cases use the corresponding new API, wire offsets and failure categories. Two old checks of the reflection cache now verify stable generated widths and parallel access. The remaining 213 cases retain their names. The same scenario on two runtimes counts as one row.

| Scenarios | Rows |
| --- | ---: |
| Compatible saves | 16 |
| Maps, sets, queues and stacks | 28 |
| Streams, partial reads and large files | 13 |
| Additional scalars including decimal, Uri and Version | 13 |
| Multiple arguments | 7 |
| Other inputs, layout, selection, identity and validation | 138 |
| Total | 215 |

```powershell
./tools/Test-Parity.ps1
dotnet test SP.WireTests -c Release
dotnet run --project SP.Diagnostics -c Release
dotnet run --project SP.Migrate31 -c Release -- --self-test
./SP.Probe/Test-Wire.ps1
```

The parity script runs the two suites sequentially and checks the actual TRX results against each CSV row. It fails on missing, duplicate, skipped or unmapped cases. Each suite writes, rereads and removes a temporary file of about 2.2 GB. Ensure the temporary directory has enough space. Use `dotnet test SP.ParityTests -c Release --filter "TestCategory!=LargeData"` for a smaller development run.

[SP.WireTests](../SP.WireTests) separately covers new operations, invalid messages, mutable and immutable graphs, nonseekable pipes, array reuse and document evolution. [SP.Diagnostics](../SP.Diagnostics) compiles both valid and intentionally invalid consumers. [Test-Wire.ps1](../SP.Probe/Test-Wire.ps1) runs the JIT and NativeAOT programs in both directions across different process cultures. The original 18 Fast messages remain in [fixtures-v4.hex](fixtures-v4.hex). The [additional eight](fixtures-features-v4.hex) are defined by [Features.cs](../SP.Probe/Features.cs). Seven [automatic fixtures](fixtures-discovery-v4.hex) exercise a vector, scalar and string adapters, a cycle with constructor bypass, an inventory, a cycle through a custom body and two references to a factory-created object. [Body tests](../SP.WireTests/BodyTests.cs) check the corresponding tags, declared sizes, storage limits and failing inputs. Both hosts check a warmed-up vector write, a measured inventory and a fixed class body for managed allocations with caller-owned buffers. The [compiler checks](../SP.Diagnostics/Discovery.cs) also compare independent write-only and read-only builds and diagnose unresolved generic paths.

### Rebuilding an application

[Incremental.cs](../SP.Diagnostics/Incremental.cs) keeps one Roslyn generator driver across 25 snapshots of a project split across several files. It changes the caller, model, adapter, custom body, child representation, version and explicit roots. At each step generated source and diagnostics must match a clean build. Reversing the source files must preserve the manifest. The test removes and restores calls to detect stale codecs and stale errors.

### Checking incoming data

[Test-Wire.ps1](../SP.Probe/Test-Wire.ps1) runs [InputChecks](../SP.Probe/InputChecks.cs) once under each host. It checks concurrent first use, 4,096 vectors with exact float bits and nonzero buffer offsets, every one-byte input for a boolean adapter and a bounded integer, and 128 object graphs. Every truncated prefix and an extra trailing byte must fail for each graph. The cases include cycles, shared collections, zero-length dimensions, Unicode and omitted fields.

To run this part alone, use `dotnet SP.Probe/bin/Release/net10.0/SP.Probe.dll --check-inputs` after building. You may append paths to the 12-byte files produced by the [Unity check](#check-the-exchange). The script also accepts `-Coordinates` with an array of file paths. Each host reads those bytes as `System.Numerics.Vector3` and verifies that writing the same three values reproduces the file exactly.

## Unity 7

### Set up the sample

For the isolated Unity 7 project in this repository, build `SmartPackager/SmartPackager.csproj` in Release. Copy the runtime DLL from `SmartPackager/bin/Release/net10.0` into `Assets/Plugins`. Keep `SmartPackager.Generator.dll` outside `Assets`. In `Assets/csc.rsp` add an analyzer line with the absolute path to the generator from `SmartPackager.Generator/bin/Release/netstandard2.0`.

```text
-analyzer:"C:/Projects/SmartPackager/SmartPackager.Generator/bin/Release/netstandard2.0/SmartPackager.Generator.dll"
```

Import `SmartPackager` and `UnityEngine`. The sender can call `Packager.Pack(transform.position)`. The receiver can call `transform.position = Packager.Unpack<Vector3>(packet)`. The [test setup](../tools/Unity7/Test-UnityPlayer.ps1) performs these setup steps automatically in a fresh project with a single scene and no extra packages.

### Check the exchange

Run the paired test to verify an actual `UnityEngine.Vector3` exchange across separately compiled players.

```powershell
./tools/Unity7/Test-UnityExchange.ps1
```

[The script](../tools/Unity7/Test-UnityExchange.ps1) creates two empty Unity projects, builds SmartPackager from this tree and passes the generator to Unity's compiler. The [CoreCLR Player](../tools/Unity7/WirePlayerSmoke.cs) sets a GameObject's position to `(1f, -2f, 3f)`, calls the generic sender, checks both buffer overloads and writes `coords.bin`. The IL2CPP Dedicated Server reads that file via a generic receiver, applies the position to a second GameObject and rejects 11-byte and 13-byte messages. Both executables must log the same `0000803F000000C000004040` and their backend. The script also copies the [inventory codec](../Examples/Inventory/InventoryCodec.cs) into both projects. The client writes `inventory.bin` and the server checks the two items. Both must report `0103000000426167822A0003FFFF01`.

Both builds check the exact components and encoded sizes of `Quaternion`, `Rect`, `RectInt`, `Bounds` and `BoundsInt`. The cases include negative sizes and small widths at large coordinates. They also verify private field access, an adapter, explicit constructor bypass, shared dictionary references, document migration, a framed group and array reuse.

The verified setup is Unity `7000.0.0a22` on Windows x64, with a CoreCLR Windows Player and an IL2CPP Windows Dedicated Server. Pass `-Unity` for another installed editor. Client IL2CPP, other platforms, older editors, complex scenes and networking inside Unity require separate runs.

Use an explicit output directory to repeat the exchange and check the resulting files on .NET. Choose a directory that does not exist yet.

```powershell
$out = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString("N"))
./tools/Unity7/Test-UnityExchange.ps1 -Output $out
$files = @("$out/client/Project/Player/coords.bin", "$out/server/Project/Player/coords.bin")
./SP.Probe/Test-Wire.ps1 -Coordinates $files
```

For a single backend run [Test-UnityPlayer.ps1](../tools/Unity7/Test-UnityPlayer.ps1) with or without `-Il2CppServer`. The standalone server uses the golden file bytes unless given `-FromPlayer <coords.bin>` and `-InventoryFromPlayer <inventory.bin>` for the respective files. Each script retains the disposable projects and logs under its printed output directory.

[Usage](Using4.md) · [Documents](Documents4.md) · [Format](Format4.md)
