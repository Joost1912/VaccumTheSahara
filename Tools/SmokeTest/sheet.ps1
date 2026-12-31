param([string]$out,[int]$cols,[int]$w,[int]$h,[string]$names)
Add-Type -AssemblyName System.Drawing
$n=$names.Split(',');$rows=[math]::Ceiling($n.Count/$cols)
$b=[Drawing.Bitmap]::new([int]($cols*$w),[int]($rows*$h));$g=[Drawing.Graphics]::FromImage($b);$g.InterpolationMode='HighQualityBicubic'
for($i=0;$i -lt $n.Count;$i++){$m=[Drawing.Image]::FromFile("$PWD\$($n[$i]).jpg");$cw=[int]($m.Height*$w/$h);$g.DrawImage($m,(New-Object Drawing.Rectangle (($i%$cols)*$w),([math]::Floor($i/$cols)*$h),$w,$h),(New-Object Drawing.Rectangle ([int](($m.Width-$cw)/2)),0,$cw,$m.Height),'Pixel');$m.Dispose()}
$b.Save("$PWD\$out.png")
