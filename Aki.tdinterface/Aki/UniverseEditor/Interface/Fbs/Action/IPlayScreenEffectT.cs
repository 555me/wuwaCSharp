namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayScreenEffectT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public float DestroyTime { get; set; }

	public string BindSubScreenKey { get; set; }

	public byte NullMask { get; set; }

	public IPlayScreenEffectT()
	{
		Type = EEffectType.Effect;
		Path = null;
		DestroyTime = 0f;
		BindSubScreenKey = null;
		NullMask = 0;
	}
}
