namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IOpenFuncT
{
	public EGmCommand Type { get; set; }

	public int FuncId { get; set; }

	public IOpenFuncT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		FuncId = 0;
	}
}
