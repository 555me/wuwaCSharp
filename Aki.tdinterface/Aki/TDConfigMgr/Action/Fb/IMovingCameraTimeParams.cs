using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMovingCameraTimeParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMovingCameraTimeParams Instance;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float AfterFadeInStayTime => Instance.AfterFadeInStayTime;

	public virtual float FadeOutTime => Instance.FadeOutTime;

	public virtual float BeforeFadeOutStayTime => Instance.BeforeFadeOutStayTime;

	public static IMovingCameraTimeParams Create(Aki.UniverseEditor.Interface.Fbs.Action.IMovingCameraTimeParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovingCameraTimeParams
		{
			Instance = instance.Value
		};
	}
}
