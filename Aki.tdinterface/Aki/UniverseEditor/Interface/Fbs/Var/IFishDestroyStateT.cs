namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishDestroyStateT
{
	public EFishState Type { get; set; }

	public float DissolveDuration { get; set; }

	public IFishDestroyStateT()
	{
		Type = EFishState.Idle;
		DissolveDuration = 0f;
	}
}
