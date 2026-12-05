namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetReviveRegionT
{
	public ESetReviveType SetReviveType { get; set; }

	public int ReviveId { get; set; }

	public ISetReviveRegionT()
	{
		SetReviveType = ESetReviveType.Add;
		ReviveId = 0;
	}
}
