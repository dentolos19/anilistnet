# Publishing

Releases are published to [NuGet](https://nuget.org/packages/AniListNet) by hand.

1. Update `Version` in [`AniListNet.csproj`](../../src/AniListNet/AniListNet.csproj).
2. Run `just check` and `just test`.
3. Pack the library in Release mode, comparing its public API with the last published version. The package includes `docs/icon.png` as its icon.

   ```sh
   dotnet pack src/AniListNet -c Release -p:EnablePackageValidation=true -p:PackageValidationBaselineVersion=<last-version>
   ```

4. Push the package with a NuGet API key.

   ```sh
   dotnet nuget push src/AniListNet/bin/Release/AniListNet.<version>.nupkg --api-key <key> --source https://api.nuget.org/v3/index.json
   ```

5. Create a GitHub release for the version; the wiki sidebar links releases as the changelog.
