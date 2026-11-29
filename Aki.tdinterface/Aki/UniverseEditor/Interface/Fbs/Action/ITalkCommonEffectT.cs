namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkCommonEffectT
{
	public ETalkEffectType Type { get; set; }

	public string Path { get; set; }

	public IAbsolutePos2T Pos2 { get; set; }

	public bool StartFromLoop { get; set; }

	public byte NullMask { get; set; }

	public ITalkCommonEffectT()
	{
		Type = ETalkEffectType.Effect;
		Path = null;
		Pos2 = null;
		StartFromLoop = false;
		NullMask = 0;
	}
}
