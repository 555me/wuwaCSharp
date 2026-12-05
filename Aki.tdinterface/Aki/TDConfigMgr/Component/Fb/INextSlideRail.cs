using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INextSlideRail
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INextSlideRail Instance;

	public virtual ETriggerKey TriggerKey => (ETriggerKey)Instance.TriggerKey;

	public virtual int TargetRailEntityId => Instance.TargetRailEntityId;

	public virtual bool? IsFallbackRail
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsFallbackRail;
		}
	}

	public static INextSlideRail Create(Aki.UniverseEditor.Interface.Fbs.Component.INextSlideRail? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INextSlideRail
		{
			Instance = instance.Value
		};
	}
}
