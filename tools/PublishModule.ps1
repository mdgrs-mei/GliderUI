param (
    [String]$ApiKey
)

$privateScripts = @(Get-ChildItem $PSScriptRoot/../module/GliderUI/Private/*.ps1 -Exclude _*)
foreach ($private:script in $privateScripts) {
    . $script.FullName
}

Write-Host 'Publishing GliderUI...'
Publish-PSResource -Path './module/GliderUI' -ApiKey $ApiKey

foreach ($rid in $script:supportedServerRids) {
    Write-Host "Publishing server $rid..."
    Publish-PSResource -Path "./module/GliderUI.Server.$rid" -NuGetApiKey $ApiKey
}
