# MOBILYX Windows Standalone Device Scanner (HJ - by Himanshu Sharma)
# Works on Windows 10/11 with ZERO Python installation required!
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

function Get-MobilyxDevices {
    $rows = Get-CimInstance Win32_PnPEntity | Where-Object { $_.PNPDeviceID -match 'USB|BTHENUM|WPD|MODEM|SD' }
    $list = @()
    foreach ($r in $rows) {
        $name = [string]$r.Name
        $cls  = [string]$r.PNPClass
        $mfg  = [string]$r.Manufacturer
        $id   = [string]$r.PNPDeviceID
        $low  = "$name $cls $mfg $id".ToLower()
        $vid  = if ($id -match 'VID_([0-9A-F]{4})') { $matches[1] } else { "-" }
        $pidv = if ($id -match 'PID_([0-9A-F]{4})') { $matches[1] } else { "-" }

        $isMob = "NO (Micro / Peripheral)"
        if ($low -match 'iphone|ipad|05ac') { $isMob = "YES (Mobile - Apple iOS)" }
        elseif ($low -match 'android|adb|mtp|wpd|samsung|pixel|xiaomi|redmi|oneplus|oppo|realme|vivo|huawei|qualcomm|mediatek') { $isMob = "YES (Mobile - Android/Phone)" }
        elseif ($low -match 'bluetooth|bthenum|airpods|watch|headset') { $isMob = "NO (Bluetooth / Wearable)" }
        elseif ($low -match 'usbstor|disk|card reader') { $isMob = "NO (USB / SD Storage)" }

        $list += [PSCustomObject]@{
            MobilePhone  = $isMob
            DeviceName   = $name
            Class        = $cls
            Manufacturer = $mfg
            VID_PID      = "VID:$vid PID:$pidv"
            Status       = [string]$r.Status
            InstanceID   = $id
        }
    }
    return $list
}

$form = New-Object System.Windows.Forms.Form
$form.Text = "HJ MOBILYX — Windows Mobile & Micro-Device Scanner (by Himanshu Sharma)"
$form.Size = New-Object System.Drawing.Size(1020, 620)
$form.BackColor = [System.Drawing.Color]::FromArgb(10, 17, 34)
$form.ForeColor = [System.Drawing.Color]::White

$lbl = New-Object System.Windows.Forms.Label
$lbl.Text = "HJ MOBILYX Windows Device Scanner — Detects Mobile Phones (iOS / Android) & Micro-Devices"
$lbl.Location = New-Object System.Drawing.Point(16, 14)
$lbl.Size = New-Object System.Drawing.Size(760, 26)
$lbl.Font = New-Object System.Drawing.Font("Segoe UI", 11, [System.Drawing.FontStyle]::Bold)
$form.Controls.Add($lbl)

$btn = New-Object System.Windows.Forms.Button
$btn.Text = "Scan Devices Now"
$btn.Location = New-Object System.Drawing.Point(820, 10)
$btn.Size = New-Object System.Drawing.Size(165, 32)
$btn.BackColor = [System.Drawing.Color]::FromArgb(6, 182, 212)
$btn.FlatStyle = "Flat"
$form.Controls.Add($btn)

$grid = New-Object System.Windows.Forms.DataGridView
$grid.Location = New-Object System.Drawing.Point(16, 54)
$grid.Size = New-Object System.Drawing.Size(970, 510)
$grid.AutoSizeColumnsMode = "Fill"
$grid.ReadOnly = $true
$grid.BackgroundColor = [System.Drawing.Color]::FromArgb(16, 27, 51)
$form.Controls.Add($grid)

$doScan = {
    $data = Get-MobilyxDevices
    $grid.DataSource = [System.Collections.ArrayList]$data
}
$btn.Add_Click($doScan)
& $doScan
[void]$form.ShowDialog()
