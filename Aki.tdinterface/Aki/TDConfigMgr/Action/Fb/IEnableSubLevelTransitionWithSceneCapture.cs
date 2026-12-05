using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableSubLevelTransitionWithSceneCapture : IEnableSubLevelTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableSubLevelTransitionWithSceneCapture Instance;

	public override EEnableSubLevelTransitionType Type => (EEnableSubLevelTransitionType)Instance.Type;

	public virtual string? SceneCaptureEffect => Instance.SceneCaptureEffect;

	public virtual string? ScreenEffect => Instance.ScreenEffect;

	public virtual string? ScreenEffectLoop => Instance.ScreenEffectLoop;

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual bool? IsAllowInput
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsAllowInput;
		}
	}

	public static IEnableSubLevelTransitionWithSceneCapture Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableSubLevelTransitionWithSceneCapture? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableSubLevelTransitionWithSceneCapture
		{
			Instance = instance.Value
		};
	}
}
