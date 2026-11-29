namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitDungeonT
{
	public bool IsNeedSecondaryConfirmation { get; set; }

	public byte NullMask { get; set; }

	public IExitDungeonT()
	{
		IsNeedSecondaryConfirmation = false;
		NullMask = 0;
	}
}
