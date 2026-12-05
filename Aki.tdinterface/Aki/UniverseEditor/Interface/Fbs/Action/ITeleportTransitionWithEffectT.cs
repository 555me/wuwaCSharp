namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithEffectT
{
	public ETeleportTransitionType Type { get; set; }

	public string EffectDaPath { get; set; }

	public ITeleportTransitionWithEffectT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		EffectDaPath = null;
	}
}
