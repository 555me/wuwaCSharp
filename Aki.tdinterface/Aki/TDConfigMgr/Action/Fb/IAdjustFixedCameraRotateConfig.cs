using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAdjustFixedCameraRotateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedCameraRotateConfig Instance;

	public virtual float YawLimitMin => Instance.YawLimitMin;

	public virtual float YawLimitMax => Instance.YawLimitMax;

	public virtual float PitchLimitMin => Instance.PitchLimitMin;

	public virtual float PitchLimitMax => Instance.PitchLimitMax;

	public virtual float YawRotateSpeed => Instance.YawRotateSpeed;

	public virtual float PitchRotateSpeed => Instance.PitchRotateSpeed;

	public static IAdjustFixedCameraRotateConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedCameraRotateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAdjustFixedCameraRotateConfig
		{
			Instance = instance.Value
		};
	}
}
