namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishStateT
{
	public EFishState Type { get; set; }

	public IFishStateT()
	{
		Type = EFishState.Idle;
	}
}
