namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayCommonEffectT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public TEffectPos2Union Pos2 { get; set; }

	public float DestroyTime { get; set; }

	public bool PlayEffectEnd { get; set; }

	public byte NullMask { get; set; }

	public IPlayCommonEffectT()
	{
		Type = EEffectType.Effect;
		Path = null;
		Pos2 = null;
		DestroyTime = 0f;
		PlayEffectEnd = false;
		NullMask = 0;
	}
}
