namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHeadStyleNormalT
{
	public EHeadStyle Type { get; set; }

	public int WhoId { get; set; }

	public IHeadStyleNormalT()
	{
		Type = EHeadStyle.Normal;
		WhoId = 0;
	}
}
