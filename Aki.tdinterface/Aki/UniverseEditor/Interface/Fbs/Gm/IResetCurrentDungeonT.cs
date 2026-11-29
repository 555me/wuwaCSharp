namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IResetCurrentDungeonT
{
	public EGmCommand Type { get; set; }

	public IResetCurrentDungeonT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
	}
}
