namespace System.Net.NetworkInformation;

internal static class HostInformationPal
{
	public static string GetDomainName()
	{
		return Interop.Sys.GetDomainName();
	}
}
