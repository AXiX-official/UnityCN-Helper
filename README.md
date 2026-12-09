# UnityCN-Helper

A tool helps decrypt/encrypt AssetBundle files for UnityCN.

## Command Line Arguments

**`-i`, `--infile`**
Required. Input file to be processed.

**`-o`, `--outfile`**
Required. Output processed file.

**`-e`, `--encrypt`**
(Default: false) Encrypt Input files.

**`-d`, `--decrypt`**
(Default: false) Decrypt Input files.

**`-k`, `--key`**
Required. UnityCN key for decryption/encryption.

**`-f`, `--folder`**
(Default: false) Operate on a folder instead of a file.

**`-c`, `--compression`**
(Default: None) Compression Type for Output files.

**`--fallback-versio`**

(Default: null) Fallback Unity version when bundle stripped it.

**`-s`, `--signature`**

(Default: `#$unity3dchina!@`) Custom UnityCN signature string.

**`--help`**
Display this help screen.

**`--version`**
Display version information.
### Example

```bash
./UnityCN-Helper -i test.bundle -o test.bundle.de -k 5265736F6E616E63655265626F726E52 -d
./UnityCN-Helper -i test.bundle.de -o test.bundle -k 5265736F6E616E63655265626F726E52 -e
```

for operating on a folder:

```bash
./UnityCN-Helper -i test -o output -k 5265736F6E616E63655265626F726E52 -d -f
./UnityCN-Helper -i output -o output_en -k 5265736F6E616E63655265626F726E52 -e -f
```

**For games, such as `AzurPromilia`, use a custom UnityCN signature (`#$manjuuunity*!@`) and strip the Unity version from their bundles.**

```bash
./UnityCN-Helper -i test.bundle -o test.bundle.de -k 7A346C32336268352333356826333231 -d -s '#$manjuuunity*!@' --fallback-version '2022.3.62f3'
# --fallback-version fills in the bundle-level version when it is missing.
```

> **Note:** `--fallback-version` only affects the **bundle-level** version. This tool only processes bundle-level data, so it will not restore the version stripped from the inner `SerializedFile`. To open such a bundle in AssetStudio or other tools, you still need to supply the version manually.

## You need to know

In fact, after modifying the asset file, encrypting is not necessary. 

For games I encountered, the game can load unencrypted asset files as well as encrypted asset files.

## Special Thanks

- [Perfare](https://github.com/Perfare) for creating and maintaining and every contributor of [AssetStudio](https://github.com/Perfare/AssetStudio)

- [Razmoth](https://github.com/Razmoth) for figuring out and sharing Unity CN's AssetBundle decryption ([src](https://github.com/RazTools/Studio)).
