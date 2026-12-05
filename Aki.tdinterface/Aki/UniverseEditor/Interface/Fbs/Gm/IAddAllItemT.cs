namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAddAllItemT
{
	public EGmCommand Type { get; set; }

	public IAddAllItemT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
