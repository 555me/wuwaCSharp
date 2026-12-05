namespace System.Security.Cryptography.X509Certificates;

internal struct CERT_BASIC_CONSTRAINTS_INFO
{
	public Interop.Crypt32.CRYPT_BIT_BLOB SubjectType;

	public int fPathLenConstraint;

	public int dwPathLenConstraint;

	public int cSubtreesConstraint;

	public unsafe Interop.Crypt32.DATA_BLOB* rgSubtreesConstraint;
}
