using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableRideFlyingCarUiGameplay : IToggleRideFlyingCarUiGameplayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableRideFlyingCarUiGameplay Instance;

	public override EToggleRideFlyingCarUiGameplayType Type => (EToggleRideFlyingCarUiGameplayType)Instance.Type;

	public virtual int? FirstPersonCameraTag
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FirstPersonCameraTag;
		}
	}

	public virtual int? ThirdPersonCameraTag
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ThirdPersonCameraTag;
		}
	}

	public static IEnableRideFlyingCarUiGameplay Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableRideFlyingCarUiGameplay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableRideFlyingCarUiGameplay
		{
			Instance = instance.Value
		};
	}
}
