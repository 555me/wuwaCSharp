namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHoldingTrackTargetT
{
	public string EffectPath { get; set; }

	public int EffectLength { get; set; }

	public int EntityId { get; set; }

	public IHoldingTrackTargetT()
	{
		EffectPath = null;
		EffectLength = 0;
		EntityId = 0;
	}
}
