namespace System.Security.Cryptography;

internal static class ECDiffieHellmanDerivation
{
	internal delegate byte[] DeriveSecretAgreement(ECDiffieHellmanPublicKey otherPartyPublicKey, IncrementalHash hasher);

	internal static byte[] DeriveKeyFromHash(ECDiffieHellmanPublicKey otherPartyPublicKey, HashAlgorithmName hashAlgorithm, ReadOnlySpan<byte> secretPrepend, ReadOnlySpan<byte> secretAppend, DeriveSecretAgreement deriveSecretAgreement)
	{
		using IncrementalHash incrementalHash = IncrementalHash.CreateHash(hashAlgorithm);
		incrementalHash.AppendData(secretPrepend);
		deriveSecretAgreement(otherPartyPublicKey, incrementalHash);
		incrementalHash.AppendData(secretAppend);
		return incrementalHash.GetHashAndReset();
	}

	internal unsafe static byte[] DeriveKeyFromHmac(ECDiffieHellmanPublicKey otherPartyPublicKey, HashAlgorithmName hashAlgorithm, byte[] hmacKey, ReadOnlySpan<byte> secretPrepend, ReadOnlySpan<byte> secretAppend, DeriveSecretAgreement deriveSecretAgreement)
	{
		bool flag = hmacKey == null;
		if (flag)
		{
			hmacKey = deriveSecretAgreement(otherPartyPublicKey, null);
		}
		fixed (byte* ptr = hmacKey)
		{
			try
			{
				using IncrementalHash incrementalHash = IncrementalHash.CreateHMAC(hashAlgorithm, hmacKey);
				incrementalHash.AppendData(secretPrepend);
				if (flag)
				{
					incrementalHash.AppendData(hmacKey);
				}
				else
				{
					deriveSecretAgreement(otherPartyPublicKey, incrementalHash);
				}
				incrementalHash.AppendData(secretAppend);
				return incrementalHash.GetHashAndReset();
			}
			finally
			{
				if (flag)
				{
					Array.Clear(hmacKey);
				}
			}
		}
	}

	internal unsafe static byte[] DeriveKeyTls(ECDiffieHellmanPublicKey otherPartyPublicKey, ReadOnlySpan<byte> prfLabel, ReadOnlySpan<byte> prfSeed, DeriveSecretAgreement deriveSecretAgreement)
	{
		if (prfSeed.Length != 64)
		{
			throw new CryptographicException(SR.Cryptography_TlsRequires64ByteSeed);
		}
		byte[] array = new byte[48];
		byte[] array2 = deriveSecretAgreement(otherPartyPublicKey, null);
		fixed (byte* ptr = array2)
		{
			try
			{
				int num = array2.Length / 2;
				int num2 = array2.Length & 1;
				PHash(HashAlgorithmName.MD5, new ReadOnlySpan<byte>(array2, 0, num + num2), prfLabel, prfSeed, 16, array);
				Span<byte> ret = stackalloc byte[array.Length];
				PHash(HashAlgorithmName.SHA1, new ReadOnlySpan<byte>(array2, num, num + num2), prfLabel, prfSeed, 20, ret);
				for (int i = 0; i < array.Length; i++)
				{
					array[i] ^= ret[i];
				}
				return array;
			}
			finally
			{
				Array.Clear(array2);
			}
		}
	}

	private static void PHash(HashAlgorithmName algorithmName, ReadOnlySpan<byte> secret, ReadOnlySpan<byte> prfLabel, ReadOnlySpan<byte> prfSeed, int hashOutputSize, Span<byte> ret)
	{
		Span<byte> destination = ret;
		using IncrementalHash incrementalHash = IncrementalHash.CreateHMAC(algorithmName, secret);
		Span<byte> span = stackalloc byte[hashOutputSize];
		Span<byte> destination2 = stackalloc byte[hashOutputSize];
		incrementalHash.AppendData(prfLabel);
		incrementalHash.AppendData(prfSeed);
		if (!incrementalHash.TryGetHashAndReset(span, out var bytesWritten) || bytesWritten != hashOutputSize)
		{
			throw new CryptographicException();
		}
		do
		{
			incrementalHash.AppendData(span);
			incrementalHash.AppendData(prfLabel);
			incrementalHash.AppendData(prfSeed);
			if (!incrementalHash.TryGetHashAndReset(destination2, out bytesWritten) || bytesWritten != hashOutputSize)
			{
				throw new CryptographicException();
			}
			int num = Math.Min(destination2.Length, destination.Length);
			destination2.Slice(0, num).CopyTo(destination);
			destination = destination.Slice(num);
			if (destination.Length == 0)
			{
				return;
			}
			incrementalHash.AppendData(span);
		}
		while (incrementalHash.TryGetHashAndReset(span, out bytesWritten) && bytesWritten == hashOutputSize);
		throw new CryptographicException();
	}
}
