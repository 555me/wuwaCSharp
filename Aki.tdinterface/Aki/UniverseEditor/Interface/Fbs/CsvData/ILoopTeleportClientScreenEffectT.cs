namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ILoopTeleportClientScreenEffectT
{
	public ELoopTeleportClientEffectType Type { get; set; }

	public string Path { get; set; }

	public ILoopTeleportClientScreenEffectT()
	{
		Type = ELoopTeleportClientEffectType.ScreenEffect;
		Path = null;
	}
}
