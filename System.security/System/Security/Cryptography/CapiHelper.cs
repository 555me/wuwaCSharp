using System.IO;
using Internal.Cryptography;

namespace System.Security.Cryptography;

internal static class CapiHelper
{
	internal static byte[] ToKeyBlob(this DSAParameters dsaParameters)
	{
		if (dsaParameters.P == null || dsaParameters.P.Length == 0 || dsaParameters.Q == null || dsaParameters.Q.Length != 20)
		{
			throw GetBadDataException();
		}
		if (dsaParameters.G == null || dsaParameters.G.Length != dsaParameters.P.Length)
		{
			throw GetBadDataException();
		}
		if (dsaParameters.J != null && dsaParameters.J.Length >= dsaParameters.P.Length)
		{
			throw GetBadDataException();
		}
		if (dsaParameters.Y != null && dsaParameters.Y.Length != dsaParameters.P.Length)
		{
			throw GetBadDataException();
		}
		if (dsaParameters.Seed != null && dsaParameters.Seed.Length != 20)
		{
			throw GetBadDataException();
		}
		bool flag = dsaParameters.X != null && dsaParameters.X.Length != 0;
		if (flag && dsaParameters.X.Length != 20)
		{
			throw GetBadDataException();
		}
		uint value = (uint)(dsaParameters.P.Length * 8);
		uint num = ((dsaParameters.J != null) ? ((uint)(dsaParameters.J.Length * 8)) : 0u);
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		WriteKeyBlobHeader(dsaParameters, binaryWriter, flag, out var isV);
		if (isV)
		{
			binaryWriter.Write(flag ? 877876036 : 861098820);
			binaryWriter.Write(value);
			binaryWriter.Write((uint)(dsaParameters.Q.Length * 8));
			binaryWriter.Write(num);
			if (flag)
			{
				binaryWriter.Write((uint)(dsaParameters.X.Length * 8));
			}
			WriteDSSSeed(dsaParameters, binaryWriter);
			binaryWriter.WriteReversed(dsaParameters.P);
			binaryWriter.WriteReversed(dsaParameters.Q);
			binaryWriter.WriteReversed(dsaParameters.G);
			if (num != 0)
			{
				binaryWriter.WriteReversed(dsaParameters.J);
			}
			binaryWriter.WriteReversed(dsaParameters.Y);
			if (flag)
			{
				binaryWriter.WriteReversed(dsaParameters.X);
			}
		}
		else
		{
			binaryWriter.Write(flag ? 844321604 : 827544388);
			binaryWriter.Write(value);
			binaryWriter.WriteReversed(dsaParameters.P);
			binaryWriter.WriteReversed(dsaParameters.Q);
			binaryWriter.WriteReversed(dsaParameters.G);
			if (flag)
			{
				binaryWriter.WriteReversed(dsaParameters.X);
			}
			else
			{
				binaryWriter.WriteReversed(dsaParameters.Y);
			}
			WriteDSSSeed(dsaParameters, binaryWriter);
		}
		binaryWriter.Flush();
		return memoryStream.ToArray();
	}

	internal static DSAParameters ToDSAParameters(this byte[] cspBlob, bool includePrivateParameters, byte[] cspPublicBlob)
	{
		try
		{
			using MemoryStream input = new MemoryStream(cspBlob);
			using BinaryReader binaryReader = new BinaryReader(input);
			ReadKeyBlobHeader(binaryReader, out var bVersion);
			DSAParameters dSAParameters = default;
			if (bVersion > 2)
			{
				binaryReader.ReadInt32();
				int count = (binaryReader.ReadInt32() + 7) / 8;
				int count2 = (binaryReader.ReadInt32() + 7) / 8;
				int num = (binaryReader.ReadInt32() + 7) / 8;
				int count3 = 0;
				if (includePrivateParameters)
				{
					count3 = (binaryReader.ReadInt32() + 7) / 8;
				}
				ReadDSSSeed(dSAParameters, binaryReader, isV3: true);
				dSAParameters.P = binaryReader.ReadReversed(count);
				dSAParameters.Q = binaryReader.ReadReversed(count2);
				dSAParameters.G = binaryReader.ReadReversed(count);
				if (num > 0)
				{
					dSAParameters.J = binaryReader.ReadReversed(num);
				}
				dSAParameters.Y = binaryReader.ReadReversed(count);
				if (includePrivateParameters)
				{
					dSAParameters.X = binaryReader.ReadReversed(count3);
				}
			}
			else
			{
				binaryReader.ReadInt32();
				int count4 = (binaryReader.ReadInt32() + 7) / 8;
				dSAParameters.P = binaryReader.ReadReversed(count4);
				dSAParameters.Q = binaryReader.ReadReversed(20);
				dSAParameters.G = binaryReader.ReadReversed(count4);
				long position = 0L;
				if (includePrivateParameters)
				{
					position = binaryReader.BaseStream.Position;
					dSAParameters.X = binaryReader.ReadReversed(20);
				}
				else
				{
					dSAParameters.Y = binaryReader.ReadReversed(count4);
				}
				ReadDSSSeed(dSAParameters, binaryReader, isV3: false);
				if (includePrivateParameters)
				{
					if (cspPublicBlob == null)
					{
						throw new CryptographicUnexpectedOperationException();
					}
					using MemoryStream input2 = new MemoryStream(cspPublicBlob);
					using BinaryReader binaryReader2 = new BinaryReader(input2);
					binaryReader2.BaseStream.Position = position;
					dSAParameters.Y = binaryReader2.ReadReversed(count4);
				}
			}
			return dSAParameters;
		}
		catch (EndOfStreamException)
		{
			throw GetEFailException();
		}
	}

	private static void ReadKeyBlobHeader(BinaryReader br, out byte bVersion)
	{
		br.ReadByte();
		bVersion = br.ReadByte();
		br.BaseStream.Position += 2L;
		if (br.ReadInt32() != 8704)
		{
			throw new PlatformNotSupportedException();
		}
	}

	private static void WriteKeyBlobHeader(DSAParameters dsaParameters, BinaryWriter bw, bool isPrivate, out bool isV3)
	{
		isV3 = false;
		byte value = 2;
		if (((dsaParameters.Y != null) & isPrivate) || (dsaParameters.Y != null && dsaParameters.J != null))
		{
			isV3 = true;
			value = 3;
		}
		bw.Write((byte)(isPrivate ? 7u : 6u));
		bw.Write(value);
		bw.Write((ushort)0);
		bw.Write(8704);
	}

	private static void ReadDSSSeed(DSAParameters dsaParameters, BinaryReader br, bool isV3)
	{
		int num = br.ReadInt32();
		if ((!isV3) ? (num > 0) : (num != -1))
		{
			dsaParameters.Counter = num;
			dsaParameters.Seed = br.ReadReversed(20);
		}
		else
		{
			dsaParameters.Counter = 0;
			dsaParameters.Seed = null;
			br.BaseStream.Position += 20L;
		}
	}

	private static void WriteDSSSeed(DSAParameters dsaParameters, BinaryWriter bw)
	{
		if (dsaParameters.Seed == null || dsaParameters.Seed.Length == 0)
		{
			bw.Write(uint.MaxValue);
			for (int i = 0; i < 20; i += 4)
			{
				bw.Write(uint.MaxValue);
			}
		}
		else
		{
			bw.Write(dsaParameters.Counter);
			bw.WriteReversed(dsaParameters.Seed);
		}
	}

	internal static byte[] ToKeyBlob(this RSAParameters rsaParameters)
	{
		if (rsaParameters.Modulus == null)
		{
			throw GetBadDataException();
		}
		if (rsaParameters.Exponent == null || rsaParameters.Exponent.Length > 4)
		{
			throw GetBadDataException();
		}
		int num = rsaParameters.Modulus.Length;
		int num2 = (num + 1) / 2;
		if (rsaParameters.P != null)
		{
			if (rsaParameters.P.Length != num2)
			{
				throw GetBadDataException();
			}
			if (rsaParameters.Q == null || rsaParameters.Q.Length != num2)
			{
				throw GetBadDataException();
			}
			if (rsaParameters.DP == null || rsaParameters.DP.Length != num2)
			{
				throw GetBadDataException();
			}
			if (rsaParameters.DQ == null || rsaParameters.DQ.Length != num2)
			{
				throw GetBadDataException();
			}
			if (rsaParameters.InverseQ == null || rsaParameters.InverseQ.Length != num2)
			{
				throw GetBadDataException();
			}
			if (rsaParameters.D == null || rsaParameters.D.Length != num)
			{
				throw GetBadDataException();
			}
		}
		bool flag = rsaParameters.P != null && rsaParameters.P.Length != 0;
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write((byte)(flag ? 7u : 6u));
		binaryWriter.Write((byte)2);
		binaryWriter.Write((ushort)0);
		binaryWriter.Write(41984u);
		binaryWriter.Write(flag ? 843141970 : 826364754);
		binaryWriter.Write((uint)(num * 8));
		uint num3 = 0u;
		for (int i = 0; i < rsaParameters.Exponent.Length; i++)
		{
			num3 <<= 8;
			num3 |= rsaParameters.Exponent[i];
		}
		binaryWriter.Write(num3);
		binaryWriter.WriteReversed(rsaParameters.Modulus);
		if (flag)
		{
			binaryWriter.WriteReversed(rsaParameters.P);
			binaryWriter.WriteReversed(rsaParameters.Q);
			binaryWriter.WriteReversed(rsaParameters.DP);
			binaryWriter.WriteReversed(rsaParameters.DQ);
			binaryWriter.WriteReversed(rsaParameters.InverseQ);
			binaryWriter.WriteReversed(rsaParameters.D);
		}
		binaryWriter.Flush();
		return memoryStream.ToArray();
	}

	private static void WriteReversed(this BinaryWriter bw, byte[] bytes)
	{
		byte[] array = bytes.CloneByteArray();
		Array.Reverse(array);
		bw.Write(array);
	}

	internal static RSAParameters ToRSAParameters(this byte[] cspBlob, bool includePrivateParameters)
	{
		try
		{
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(cspBlob));
			binaryReader.ReadByte();
			binaryReader.ReadByte();
			binaryReader.ReadUInt16();
			int num = binaryReader.ReadInt32();
			if (num != 41984 && num != 9216)
			{
				throw new PlatformNotSupportedException();
			}
			binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32() / 8;
			int count = (num2 + 1) / 2;
			uint exponent = binaryReader.ReadUInt32();
			RSAParameters result = new RSAParameters
			{
				Exponent = ExponentAsBytes(exponent),
				Modulus = binaryReader.ReadReversed(num2)
			};
			if (includePrivateParameters)
			{
				result.P = binaryReader.ReadReversed(count);
				result.Q = binaryReader.ReadReversed(count);
				result.DP = binaryReader.ReadReversed(count);
				result.DQ = binaryReader.ReadReversed(count);
				result.InverseQ = binaryReader.ReadReversed(count);
				result.D = binaryReader.ReadReversed(num2);
			}
			return result;
		}
		catch (EndOfStreamException)
		{
			throw GetEFailException();
		}
	}

	private static byte[] ExponentAsBytes(uint exponent)
	{
		if (exponent > 255)
		{
			if (exponent > 65535)
			{
				if (exponent > 16777215)
				{
					return new byte[4]
					{
						(byte)(exponent >> 24),
						(byte)(exponent >> 16),
						(byte)(exponent >> 8),
						(byte)exponent
					};
				}
				return new byte[3]
				{
					(byte)(exponent >> 16),
					(byte)(exponent >> 8),
					(byte)exponent
				};
			}
			return new byte[2]
			{
				(byte)(exponent >> 8),
				(byte)exponent
			};
		}
		return new byte[1] { (byte)exponent };
	}

	private static byte[] ReadReversed(this BinaryReader br, int count)
	{
		byte[] array = br.ReadBytes(count);
		Array.Reverse(array);
		return array;
	}

	internal static byte[] TrimLargeIV(byte[] currentIV, int blockSizeInBits)
	{
		int num = checked(blockSizeInBits + 7) / 8;
		if (currentIV != null && currentIV.Length > num)
		{
			byte[] array = new byte[num];
			Buffer.BlockCopy(currentIV, 0, array, 0, array.Length);
			return array;
		}
		return currentIV;
	}

	internal static HashAlgorithmName ObjToHashAlgorithmName(object hashAlg)
	{
		ArgumentNullException.ThrowIfNull(hashAlg, "hashAlg");
		if (!(hashAlg is string nameOrOid))
		{
			if (!(hashAlg is HashAlgorithm hashAlgorithm))
			{
				if (hashAlg is Type hashAlgType)
				{
					return HashAlgorithmTypeToHashAlgorithmName(hashAlgType);
				}
				throw new ArgumentException(SR.Argument_InvalidValue);
			}
			return AlgorithmToHashAlgorithmName(hashAlgorithm);
		}
		return NameOrOidToHashAlgorithmName(nameOrOid);
	}

	internal static HashAlgorithmName NameOrOidToHashAlgorithmName(string nameOrOid)
	{
		if (nameOrOid == null)
		{
			return HashAlgorithmName.SHA1;
		}
		return OidToHashAlgorithmName(CryptoConfig.MapNameToOID(nameOrOid) ?? nameOrOid);
	}

	private static HashAlgorithmName AlgorithmToHashAlgorithmName(HashAlgorithm hashAlgorithm)
	{
		if (!(hashAlgorithm is SHA256))
		{
			if (!(hashAlgorithm is SHA1))
			{
				if (!(hashAlgorithm is SHA384))
				{
					if (!(hashAlgorithm is SHA512))
					{
						if (hashAlgorithm is MD5)
						{
							return HashAlgorithmName.MD5;
						}
						throw new ArgumentException(SR.Argument_InvalidValue);
					}
					return HashAlgorithmName.SHA512;
				}
				return HashAlgorithmName.SHA384;
			}
			return HashAlgorithmName.SHA1;
		}
		return HashAlgorithmName.SHA256;
	}

	private static HashAlgorithmName OidToHashAlgorithmName(string oid)
	{
		return oid switch
		{
			"2.16.840.1.101.3.4.2.1" => HashAlgorithmName.SHA256, 
			"1.3.14.3.2.26" => HashAlgorithmName.SHA1, 
			"2.16.840.1.101.3.4.2.2" => HashAlgorithmName.SHA384, 
			"2.16.840.1.101.3.4.2.3" => HashAlgorithmName.SHA512, 
			"1.2.840.113549.2.5" => HashAlgorithmName.MD5, 
			_ => throw new CryptographicException(SR.Cryptography_InvalidOID), 
		};
	}

	private static HashAlgorithmName HashAlgorithmTypeToHashAlgorithmName(Type hashAlgType)
	{
		if (typeof(SHA1).IsAssignableFrom(hashAlgType))
		{
			return HashAlgorithmName.SHA1;
		}
		if (typeof(SHA256).IsAssignableFrom(hashAlgType))
		{
			return HashAlgorithmName.SHA256;
		}
		if (typeof(SHA384).IsAssignableFrom(hashAlgType))
		{
			return HashAlgorithmName.SHA384;
		}
		if (typeof(SHA512).IsAssignableFrom(hashAlgType))
		{
			return HashAlgorithmName.SHA512;
		}
		if (typeof(MD5).IsAssignableFrom(hashAlgType))
		{
			return HashAlgorithmName.MD5;
		}
		throw new ArgumentException(SR.Argument_InvalidValue);
	}

	internal static CryptographicException GetBadDataException()
	{
		return new CryptographicException(-2146893819);
	}

	internal static CryptographicException GetEFailException()
	{
		return new CryptographicException(-2147467259);
	}
}
