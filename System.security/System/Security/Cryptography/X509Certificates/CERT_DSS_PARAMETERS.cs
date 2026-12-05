namespace System.Security.Cryptography.X509Certificates;

internal struct CERT_DSS_PARAMETERS
{
	public Interop.Crypt32.DATA_BLOB p;

	public Interop.Crypt32.DATA_BLOB q;

	public Interop.Crypt32.DATA_BLOB g;
}
