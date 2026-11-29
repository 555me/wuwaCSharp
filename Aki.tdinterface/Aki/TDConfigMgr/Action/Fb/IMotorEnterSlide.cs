using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorEnterSlide : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorEnterSlide Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual EMotorEnterSlideMode? EnterMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EMotorEnterSlideMode)Instance.EnterMode;
		}
	}

	public static IMotorEnterSlide Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorEnterSlide? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorEnterSlide
		{
			Instance = instance.Value
		};
	}
}
