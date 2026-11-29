namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISyncVarToActorStateT
{
	public string VarName { get; set; }

	public string StateKey { get; set; }

	public ISyncVarToActorStateT()
	{
		VarName = null;
		StateKey = null;
	}
}
