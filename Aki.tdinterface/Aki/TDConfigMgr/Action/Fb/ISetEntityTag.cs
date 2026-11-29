using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetEntityTag
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetEntityTag Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string GameplayTag => Instance.GameplayTag;

	public virtual ESetEntityTagType SetType => (ESetEntityTagType)Instance.SetType;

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

	public virtual bool? BeforeHide
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BeforeHide;
		}
	}

	public static ISetEntityTag Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetEntityTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetEntityTag
		{
			Instance = instance.Value
		};
	}
}
