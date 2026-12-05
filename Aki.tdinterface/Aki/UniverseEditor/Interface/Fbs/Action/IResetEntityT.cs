namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetEntityT
{
	public TResetEntityConfigUnion ResetEntityConfig { get; set; }

	public IResetEntityT()
	{
		ResetEntityConfig = null;
	}
}
