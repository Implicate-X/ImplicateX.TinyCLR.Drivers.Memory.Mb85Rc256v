# ImplicateX.TinyCLR.Drivers.Memory.MB85RC256V

TinyCLR driver for the Fujitsu MB85RC256V 32-Kbit I2C FRAM.

## Requirements

- .NET and TinyCLR OS 3.0.3.1000

## Usage

Create one driver instance per device address. The MB85RC256V supports 7-bit addresses from `0x50` to `0x57`:

```csharp
using GHIElectronics.TinyCLR.Devices.I2c;
using ImplicateX.TinyCLR.Drivers.Memory;

I2cController controller = I2cController.GetDefault();
using var fram56 = new Mb85Rc256v( controller, 0x56 );
using var fram57 = new Mb85Rc256v( controller, 0x57 );

byte[] data = new byte[] { 0x12, 0x34, 0x56 };
fram56.Write( 0x0000, data );
var readBack = new byte[ data.Length ];
fram56.Read( 0x0000, readBack );
```

`Read` and `Write` also accept buffer offset/count arguments. Transfers are split into 64-byte chunks, and requests outside the 32-KiB address range are rejected. Disposing an instance releases its I2C device; the controller remains available for other FRAM instances.

The `App` project contains a hardware smoke test for addresses `0x56` and `0x57`. It saves and restores the four bytes at the end of each chip's memory while checking write/read-back behavior.

## TinyCLR OS

Designed for embedded development using .NET and TinyCLR OS 3.0.3.1000.