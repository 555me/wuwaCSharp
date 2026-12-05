using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography;

internal static class CngCommon
{
	public unsafe static byte[] SignHash(this SafeNCryptKeyHandle keyHandle, ReadOnlySpan<byte> hash, Interop.NCrypt.AsymmetricPaddingMode paddingMode, void* pPaddingInfo, int estimatedSize)
	{
		byte[] array = new byte[estimatedSize];
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptSignHash(keyHandle, pPaddingInfo, hash, array, out var pcbResult, paddingMode);
		if (errorCode == Interop.NCrypt.ErrorCode.STATUS_UNSUCCESSFUL)
		{
			errorCode = Interop.NCrypt.NCryptSignHash(keyHandle, pPaddingInfo, hash, array, out pcbResult, paddingMode);
		}
		if (errorCode.IsBufferTooSmall())
		{
			array = new byte[pcbResult];
			errorCode = Interop.NCrypt.NCryptSignHash(keyHandle, pPaddingInfo, hash, array, out pcbResult, paddingMode);
		}
		if (errorCode == Interop.NCrypt.ErrorCode.STATUS_UNSUCCESSFUL)
		{
			errorCode = Interop.NCrypt.NCryptSignHash(keyHandle, pPaddingInfo, hash, array, out pcbResult, paddingMode);
		}
		if (errorCode != Interop.NCrypt.ErrorCode.ERROR_SUCCESS)
		{
			throw errorCode.ToCryptographicException();
		}
		Array.Resize(ref array, pcbResult);
		return array;
	}

	public unsafe static bool TrySignHash(this SafeNCryptKeyHandle keyHandle, ReadOnlySpan<byte> hash, Span<byte> signature, Interop.NCrypt.AsymmetricPaddingMode paddingMode, void* pPaddingInfo, out int bytesWritten)
	{
		for (int i = 0; i <= 1; i++)
		{
			Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptSignHash(keyHandle, pPaddingInfo, hash, signature, out var pcbResult, paddingMode);
			Interop.NCrypt.ErrorCode errorCode2 = errorCode;
			if (errorCode2 == Interop.NCrypt.ErrorCode.ERROR_SUCCESS)
			{
				bytesWritten = pcbResult;
				return true;
			}
			if (!errorCode2.IsBufferTooSmall())
			{
				if (errorCode2 != Interop.NCrypt.ErrorCode.STATUS_UNSUCCESSFUL)
				{
					throw errorCode.ToCryptographicException();
				}
				continue;
			}
			bytesWritten = 0;
			return false;
		}
		throw Interop.NCrypt.ErrorCode.STATUS_UNSUCCESSFUL.ToCryptographicException();
	}

	public unsafe static bool VerifyHash(this SafeNCryptKeyHandle keyHandle, ReadOnlySpan<byte> hash, ReadOnlySpan<byte> signature, Interop.NCrypt.AsymmetricPaddingMode paddingMode, void* pPaddingInfo)
	{
		Interop.NCrypt.ErrorCode errorCode = Interop.NCrypt.NCryptVerifySignature(keyHandle, pPaddingInfo, hash, hash.Length, signature, signature.Length, paddingMode);
		if (errorCode == Interop.NCrypt.ErrorCode.STATUS_UNSUCCESSFUL)
		{
			errorCode = Interop.NCrypt.NCryptVerifySignature(keyHandle, pPaddingInfo, hash, hash.Length, signature, signature.Length, paddingMode);
		}
		return errorCode == Interop.NCrypt.ErrorCode.ERROR_SUCCESS;
	}
}
