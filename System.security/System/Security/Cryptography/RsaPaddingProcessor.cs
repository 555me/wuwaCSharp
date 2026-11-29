using System.Buffers.Binary;

namespace System.Security.Cryptography;

internal static class RsaPaddingProcessor
{
	private static ReadOnlySpan<byte> DigestInfoMD5 => new byte[18]
	{
		48, 32, 48, 12, 6, 8, 42, 134, 72, 134,
		247, 13, 2, 5, 5, 0, 4, 16
	};

	private static ReadOnlySpan<byte> DigestInfoSha1 => new byte[15]
	{
		48, 33, 48, 9, 6, 5, 43, 14, 3, 2,
		26, 5, 0, 4, 20
	};

	private static ReadOnlySpan<byte> DigestInfoSha256 => new byte[19]
	{
		48, 49, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 1, 5, 0, 4, 32
	};

	private static ReadOnlySpan<byte> DigestInfoSha384 => new byte[19]
	{
		48, 65, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 2, 5, 0, 4, 48
	};

	private static ReadOnlySpan<byte> DigestInfoSha512 => new byte[19]
	{
		48, 81, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 3, 5, 0, 4, 64
	};

	private static ReadOnlySpan<byte> DigestInfoSha3_256 => new byte[19]
	{
		48, 49, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 8, 5, 0, 4, 32
	};

	private static ReadOnlySpan<byte> DigestInfoSha3_384 => new byte[19]
	{
		48, 65, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 9, 5, 0, 4, 48
	};

	private static ReadOnlySpan<byte> DigestInfoSha3_512 => new byte[19]
	{
		48, 81, 48, 13, 6, 9, 96, 134, 72, 1,
		101, 3, 4, 2, 10, 5, 0, 4, 64
	};

	private static ReadOnlySpan<byte> EightZeros => new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };

	private static ReadOnlySpan<byte> GetDigestInfoForAlgorithm(HashAlgorithmName hashAlgorithmName, out int digestLengthInBytes)
	{
		switch (hashAlgorithmName.Name)
		{
		case "MD5":
			digestLengthInBytes = 16;
			return DigestInfoMD5;
		case "SHA1":
			digestLengthInBytes = 20;
			return DigestInfoSha1;
		case "SHA256":
			digestLengthInBytes = 32;
			return DigestInfoSha256;
		case "SHA384":
			digestLengthInBytes = 48;
			return DigestInfoSha384;
		case "SHA512":
			digestLengthInBytes = 64;
			return DigestInfoSha512;
		case "SHA3-256":
			digestLengthInBytes = 32;
			return DigestInfoSha3_256;
		case "SHA3-384":
			digestLengthInBytes = 48;
			return DigestInfoSha3_384;
		case "SHA3-512":
			digestLengthInBytes = 64;
			return DigestInfoSha3_512;
		default:
			throw new CryptographicException();
		}
	}

	internal static int BytesRequiredForBitCount(int keySizeInBits)
	{
		return (int)((uint)(keySizeInBits + 7) / 8u);
	}

	internal static int HashLength(HashAlgorithmName hashAlgorithmName)
	{
		GetDigestInfoForAlgorithm(hashAlgorithmName, out var digestLengthInBytes);
		return digestLengthInBytes;
	}

	internal static void PadPkcs1Signature(HashAlgorithmName hashAlgorithmName, ReadOnlySpan<byte> source, Span<byte> destination)
	{
		ReadOnlySpan<byte> digestInfoForAlgorithm = GetDigestInfoForAlgorithm(hashAlgorithmName, out var _);
		int num = digestInfoForAlgorithm[digestInfoForAlgorithm.Length - 1];
		if (source.Length != num)
		{
			throw new CryptographicException(SR.Cryptography_SignHash_WrongSize);
		}
		int num2 = digestInfoForAlgorithm.Length + num;
		if (destination.Length - 11 < num2)
		{
			throw new CryptographicException(SR.Cryptography_KeyTooSmall);
		}
		int num3 = destination.Length - num2 - 3;
		destination[0] = 0;
		destination[1] = 1;
		destination.Slice(2, num3).Fill(byte.MaxValue);
		destination[num3 + 2] = 0;
		digestInfoForAlgorithm.CopyTo(destination.Slice(num3 + 3));
		source.CopyTo(destination.Slice(num3 + 3 + digestInfoForAlgorithm.Length));
	}

	internal static void EncodePss(HashAlgorithmName hashAlgorithmName, ReadOnlySpan<byte> mHash, Span<byte> destination, int keySize)
	{
		int num = HashLength(hashAlgorithmName);
		int num2 = keySize - 1;
		int num3 = BytesRequiredForBitCount(num2);
		if (mHash.Length != num)
		{
			throw new CryptographicException(SR.Cryptography_SignHash_WrongSize);
		}
		int num4 = num;
		if (num3 < 2 + num + num4)
		{
			throw new CryptographicException(SR.Cryptography_KeyTooSmall);
		}
		destination.Slice(0, destination.Length - num3).Clear();
		Span<byte> span = destination.Slice(destination.Length - num3, num3);
		int num5 = num3 - num - 1;
		Span<byte> a = span.Slice(0, num5);
		Span<byte> span2 = span.Slice(num5, num);
		span[num3 - 1] = 188;
		byte[] array = CryptoPool.Rent(num5);
		Span<byte> span3 = new Span<byte>(array, 0, num5);
		using (IncrementalHash incrementalHash = IncrementalHash.CreateHash(hashAlgorithmName))
		{
			Span<byte> span4 = stackalloc byte[num4];
			RandomNumberGenerator.Fill(span4);
			incrementalHash.AppendData(EightZeros);
			incrementalHash.AppendData(mHash);
			incrementalHash.AppendData(span4);
			if (!incrementalHash.TryGetHashAndReset(span2, out var bytesWritten) || bytesWritten != num)
			{
				throw new CryptographicException();
			}
			int num6 = num3 - num4 - num - 2;
			a.Slice(0, num6).Clear();
			a[num6] = 1;
			span4.CopyTo(a.Slice(num6 + 1));
			Mgf1(incrementalHash, span2, span3);
			Xor(a, span3);
			int num7 = 8 * num3 - num2;
			if (num7 != 0)
			{
				byte b = (byte)(255 >> num7);
				a[0] &= b;
			}
		}
		CryptographicOperations.ZeroMemory(span3);
		CryptoPool.Return(array, 0);
	}

	internal static bool VerifyPss(HashAlgorithmName hashAlgorithmName, ReadOnlySpan<byte> mHash, ReadOnlySpan<byte> em, int keySize)
	{
		int num = HashLength(hashAlgorithmName);
		int num2 = keySize - 1;
		int num3 = BytesRequiredForBitCount(num2);
		if (mHash.Length != num)
		{
			return false;
		}
		int num4 = num;
		if (num3 < num + num4 + 2)
		{
			return false;
		}
		if (em[em.Length - 1] != 188)
		{
			return false;
		}
		int num5 = num3 - num - 1;
		ReadOnlySpan<byte> b = em.Slice(0, num5);
		ReadOnlySpan<byte> readOnlySpan = em.Slice(num5, num);
		int num6 = 8 * num3 - num2;
		byte b2 = (byte)(255 >> num6);
		if ((b[0] & b2) != b[0])
		{
			return false;
		}
		byte[] array = CryptoPool.Rent(b.Length);
		Span<byte> span = new Span<byte>(array, 0, b.Length);
		try
		{
			using IncrementalHash incrementalHash = IncrementalHash.CreateHash(hashAlgorithmName);
			Mgf1(incrementalHash, readOnlySpan, span);
			Xor(span, b);
			span[0] &= b2;
			for (int num7 = num3 - num - num4 - 2 - 1; num7 >= 0; num7--)
			{
				if (span[num7] != 0)
				{
					return false;
				}
			}
			if (span[num3 - num - num4 - 2] != 1)
			{
				return false;
			}
			ReadOnlySpan<byte> data = span.Slice(span.Length - num4);
			incrementalHash.AppendData(EightZeros);
			incrementalHash.AppendData(mHash);
			incrementalHash.AppendData(data);
			Span<byte> span2 = stackalloc byte[num];
			if (!incrementalHash.TryGetHashAndReset(span2, out var bytesWritten) || bytesWritten != num)
			{
				throw new CryptographicException();
			}
			return readOnlySpan.SequenceEqual(span2);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(span);
			CryptoPool.Return(array, 0);
		}
	}

	private static void Mgf1(IncrementalHash hasher, ReadOnlySpan<byte> mgfSeed, Span<byte> mask)
	{
		int hashLengthInBytes = hasher.HashLengthInBytes;
		Span<byte> destination = mask;
		int num = 0;
		Span<byte> span = stackalloc byte[4];
		while (destination.Length > 0)
		{
			hasher.AppendData(mgfSeed);
			BinaryPrimitives.WriteInt32BigEndian(span, num);
			hasher.AppendData(span);
			if (destination.Length >= hashLengthInBytes)
			{
				if (!hasher.TryGetHashAndReset(destination, out var bytesWritten))
				{
					throw new CryptographicException();
				}
				destination = destination.Slice(bytesWritten);
				num++;
				continue;
			}
			Span<byte> destination2 = stackalloc byte[hashLengthInBytes];
			if (!hasher.TryGetHashAndReset(destination2, out var _))
			{
				throw new CryptographicException();
			}
			destination2.Slice(0, destination.Length).CopyTo(destination);
			break;
		}
	}

	private static void Xor(Span<byte> a, ReadOnlySpan<byte> b)
	{
		if (a.Length != b.Length)
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < b.Length; i++)
		{
			a[i] ^= b[i];
		}
	}
}
