using System;
using System.Diagnostics;
using GHIElectronics.TinyCLR.Pins;
using GHIElectronics.TinyCLR.Devices.I2c;
using ImplicateX.TinyCLR.Drivers.Memory;

internal class Program
{
	private static void Main()
	{
		I2cController i2cController = I2cController.FromName( FEZFeather.I2cBus.I2c1 );

		using var fram56 = new Mb85Rc256v( i2cController, 0x56 );
		VerifyDevice( fram56 );

		using var fram57 = new Mb85Rc256v( i2cController, 0x57 );
		VerifyDevice( fram57 );

		byte[] buffer = new byte[ 4 ];

		fram56.Write( 0x1000, new byte[] { 0xDE, 0xAD, 0xBE, 0xEF } );
		fram56.Read( 0x1000, buffer );

		Debug.WriteLine( $"Read back from MB85RC256V at 0x{fram56.Address:X2}: {BitConverter.ToString( buffer )}" );
	}

	private static void VerifyDevice( Mb85Rc256v fram )
	{
		const int testLength = 4;
		int testAddress = Mb85Rc256v.CapacityBytes - testLength;
		var originalData = new byte[ testLength ];
		var testData = new byte[] { 0x55, 0xAA, (byte)fram.Address, 0xA5 };
		var readData = new byte[ testLength ];

		fram.Read( testAddress, originalData );

		try
		{
			fram.Write( testAddress, testData );
			fram.Read( testAddress, readData );

			for( int index = 0; index < testLength; index++ )
			{
				if( readData[ index ] != testData[ index ] )
				{
					throw new InvalidOperationException( $"FRAM read-back failed at address 0x{fram.Address:X2}, offset {index}." );
				}
			}

			Debug.WriteLine( $"MB85RC256V at 0x{fram.Address:X2} passed the read/write test." );
		}
		finally
		{
			fram.Write( testAddress, originalData );
		}
	}
}
