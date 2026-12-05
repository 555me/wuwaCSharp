namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGetAllGraduatedPhantomT
{
	public EGmCommand Type { get; set; }

	public IGetAllGraduatedPhantomT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
