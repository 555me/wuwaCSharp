namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPullingFoundationTypeT
{
	public EPullingFoundation Type { get; set; }

	public IPullingFoundationTypeT()
	{
		Type = EPullingFoundation.CategoryMatching;
	}
}
