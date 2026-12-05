namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientPlayEffectBaseT
{
	public ELoopTeleportClientEffectType Type { get; set; }

	public string Path { get; set; }

	public ILoopTeleportClientPlayEffectBaseT()
	{
		Type = ELoopTeleportClientEffectType.ScreenEffect;
		Path = null;
	}
}
