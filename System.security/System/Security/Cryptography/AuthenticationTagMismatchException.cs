namespace System.Security.Cryptography;

public sealed class AuthenticationTagMismatchException : CryptographicException
{
	public AuthenticationTagMismatchException()
		: base(SR.Cryptography_AuthTagMismatch)
	{
	}

	public AuthenticationTagMismatchException(string? message)
		: base(message ?? SR.Cryptography_AuthTagMismatch)
	{
	}

	public AuthenticationTagMismatchException(string? message, Exception? inner)
		: base(message ?? SR.Cryptography_AuthTagMismatch, inner)
	{
	}
}
