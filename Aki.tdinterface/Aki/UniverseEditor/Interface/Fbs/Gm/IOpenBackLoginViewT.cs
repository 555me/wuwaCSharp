namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IOpenBackLoginViewT
{
	public EGmCommand Type { get; set; }

	public string Account { get; set; }

	public IOpenBackLoginViewT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Account = null;
	}
}
