using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayDissolveEffectT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public IVector2T ScreenPos { get; set; }

	public IPlayDissolveEffectInActorPosConfigT PlayInActorPos { get; set; }

	public float Scale { get; set; }

	public float DissolveParam { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public bool IsFullScreenMask { get; set; }

	public byte NullMask { get; set; }

	public IPlayDissolveEffectT()
	{
		Type = EEffectType.Effect;
		Path = null;
		ScreenPos = null;
		PlayInActorPos = new IPlayDissolveEffectInActorPosConfigT();
		Scale = 0f;
		DissolveParam = 0f;
		FadeInTime = 0f;
		FadeOutTime = 0f;
		IsFullScreenMask = false;
		NullMask = 0;
	}
}
