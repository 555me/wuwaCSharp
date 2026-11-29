namespace System.Security.Cryptography;

internal sealed class UniversalCryptoEncryptor : UniversalCryptoTransform
{
	public UniversalCryptoEncryptor(PaddingMode paddingMode, BasicSymmetricCipher basicSymmetricCipher)
		: base(paddingMode, basicSymmetricCipher)
	{
	}

	protected override int UncheckedTransformBlock(ReadOnlySpan<byte> inputBuffer, Span<byte> outputBuffer)
	{
		return BasicSymmetricCipher.Transform(inputBuffer, outputBuffer);
	}

	protected override int UncheckedTransformFinalBlock(ReadOnlySpan<byte> inputBuffer, Span<byte> outputBuffer)
	{
		int length = SymmetricPadding.PadBlock(inputBuffer, outputBuffer, PaddingSizeBytes, PaddingMode);
		return BasicSymmetricCipher.TransformFinal(outputBuffer.Slice(0, length), outputBuffer);
	}

	protected override byte[] UncheckedTransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		byte[] array = GC.AllocateUninitializedArray<byte>(SymmetricPadding.GetCiphertextLength(inputCount, PaddingSizeBytes, PaddingMode));
		UncheckedTransformFinalBlock(inputBuffer.AsSpan(inputOffset, inputCount), array);
		return array;
	}
}
