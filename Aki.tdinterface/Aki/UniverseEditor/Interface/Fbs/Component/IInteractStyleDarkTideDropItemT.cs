namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractStyleDarkTideDropItemT
{
	public EInteractStyleType Type { get; set; }

	public TDarkTideDropItemUnion DropItemType { get; set; }

	public IInteractStyleDarkTideDropItemT()
	{
		Type = EInteractStyleType.Panorama;
		DropItemType = null;
	}
}
