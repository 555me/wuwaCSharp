using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRideFlyingCar : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRideFlyingCar Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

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

	public static IRideFlyingCar Create(Aki.UniverseEditor.Interface.Fbs.Action.IRideFlyingCar? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRideFlyingCar
		{
			Instance = instance.Value
		};
	}
}
