namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientPlayEffectLogicT
{
	public ELoopTeleportClientLogicType Type { get; set; }

	public TLoopTeleportClientPlayEffectUnion EffectConfig { get; set; }

	public ILoopTeleportClientPlayEffectLogicT()
	{
		Type = ELoopTeleportClientLogicType.PlayEffect;
		EffectConfig = null;
	}
}
