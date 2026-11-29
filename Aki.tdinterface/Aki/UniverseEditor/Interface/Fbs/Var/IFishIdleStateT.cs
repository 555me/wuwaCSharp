namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishIdleStateT
{
	public EFishState Type { get; set; }

	public bool EnableFlee { get; set; }

	public float FleeRadius { get; set; }

	public bool UseRangeComponent { get; set; }

	public byte NullMask { get; set; }

	public IFishIdleStateT()
	{
		Type = EFishState.Idle;
		EnableFlee = false;
		FleeRadius = 0f;
		UseRangeComponent = false;
		NullMask = 0;
	}
}
