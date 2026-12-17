$ErrorActionPreference = "Stop"

$username = Read-Host "Enter a local demo username"
if ([string]::IsNullOrWhiteSpace($username)) { throw "A username is required." }
$passwordSecure = Read-Host "Enter a local demo password" -AsSecureString
$pointer = [IntPtr]::Zero
try {
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($passwordSecure)
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
    [Environment]::SetEnvironmentVariable("AERION_DEMO_USERNAME", $username, "User")
    [Environment]::SetEnvironmentVariable("AERION_DEMO_PASSWORD", $password, "User")
}
finally {
    if ($pointer -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
    $password = $null
}
Write-Host "Local AERION login saved for your Windows user. Restart Visual Studio before running the app."
