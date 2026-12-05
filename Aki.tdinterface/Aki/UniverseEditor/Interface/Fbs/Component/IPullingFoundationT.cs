namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPullingFoundationT
{
	public bool Disabled { get; set; }

	public IPullingCategoryMatchingFoundationT Config { get; set; }

	public byte NullMask { get; set; }

	public IPullingFoundationT()
	{
		Disabled = false;
		Config = null;
		NullMask = 0;
	}
}
