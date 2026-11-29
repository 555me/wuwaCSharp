using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWaterElementalMatchT
{
	public EElementalType Type { get; set; }

	public bool CanStagnate { get; set; }

	public IWaterStagnationActorConfigT StagnationActorConfig { get; set; }

	public float StagnationImmuneDurationAfterHit { get; set; }

	public byte NullMask { get; set; }

	public IWaterElementalMatchT()
	{
		Type = EElementalType.Fire;
		CanStagnate = false;
		StagnationActorConfig = null;
		StagnationImmuneDurationAfterHit = 0f;
		NullMask = 0;
	}
}
