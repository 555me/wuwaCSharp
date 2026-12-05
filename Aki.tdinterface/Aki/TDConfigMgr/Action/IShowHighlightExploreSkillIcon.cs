using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowHighlightExploreSkillIcon : ToggleHighlightExploreUi
{
	protected new Aki.TDConfigMgr.Action.Fb.IShowHighlightExploreSkillIcon? FbInstance;

	protected new IShowHighlightExploreSkillIcon_SetValue? PocoInterface;

	public override EHighlightExploreSkillIconType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHighlightExploreSkillIconType.Show;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override EHighlightType? HighlightType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HighlightType;
			}
			return PocoInterface?.HighlightType;
		}
		set
		{
			GetOrCreatePoco().HighlightType = value;
		}
	}

	public virtual int SkillType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillType;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SkillType;
		}
		set
		{
			GetOrCreatePoco().SkillType = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual bool? IsSwitchBack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSwitchBack;
			}
			return PocoInterface?.IsSwitchBack;
		}
		set
		{
			GetOrCreatePoco().IsSwitchBack = value;
		}
	}

	private IShowHighlightExploreSkillIcon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowHighlightExploreSkillIcon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowHighlightExploreSkillIcon_SetValue());
	}

	public static IShowHighlightExploreSkillIcon Create(Aki.TDConfigMgr.Action.Fb.IShowHighlightExploreSkillIcon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowHighlightExploreSkillIcon
		{
			FbInstance = instance
		};
	}

	public static IShowHighlightExploreSkillIcon CreateFromSetValue(IShowHighlightExploreSkillIcon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowHighlightExploreSkillIcon
		{
			PocoInterface = value
		};
	}

	public new IShowHighlightExploreSkillIcon_SetValue ToSetValue()
	{
		return new IShowHighlightExploreSkillIcon_SetValue
		{
			Type = Type,
			HighlightType = HighlightType,
			SkillType = SkillType,
			Duration = Duration,
			IsSwitchBack = IsSwitchBack
		};
	}
}
