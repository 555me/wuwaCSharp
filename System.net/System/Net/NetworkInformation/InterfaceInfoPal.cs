namespace System.Net.NetworkInformation;

internal static class InterfaceInfoPal
{
	public static uint InterfaceNameToIndex(string interfaceName)
	{
		return Interop.Sys.InterfaceNameToIndex(interfaceName);
	}
}
