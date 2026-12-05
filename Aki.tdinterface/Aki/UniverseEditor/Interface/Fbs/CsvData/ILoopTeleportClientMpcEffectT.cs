namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientMpcEffectT
{
	public ELoopTeleportClientEffectType Type { get; set; }

	public string Path { get; set; }

	public ILoopTeleportClientMpcEffectT()
	{
		Type = ELoopTeleportClientEffectType.ScreenEffect;
		Path = null;
	}
}
