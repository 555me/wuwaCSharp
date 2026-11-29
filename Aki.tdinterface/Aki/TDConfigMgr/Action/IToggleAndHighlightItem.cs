using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleAndHighlightItem : ToggleHighlightExploreUi
{
	protected new Aki.TDConfigMgr.Action.Fb.IToggleAndHighlightItem? FbInstance;

	protected new IToggleAndHighlightItem_SetValue? PocoInterface;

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

	public virtual int ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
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

	public virtual bool? IsShowTips
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsShowTips;
			}
			return PocoInterface?.IsShowTips;
		}
		set
		{
			GetOrCreatePoco().IsShowTips = value;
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

	private IToggleAndHighlightItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleAndHighlightItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleAndHighlightItem_SetValue());
	}

	public static IToggleAndHighlightItem Create(Aki.TDConfigMgr.Action.Fb.IToggleAndHighlightItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleAndHighlightItem
		{
			FbInstance = instance
		};
	}

	public static IToggleAndHighlightItem CreateFromSetValue(IToggleAndHighlightItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleAndHighlightItem
		{
			PocoInterface = value
		};
	}

	public new IToggleAndHighlightItem_SetValue ToSetValue()
	{
		return new IToggleAndHighlightItem_SetValue
		{
			Type = Type,
			HighlightType = HighlightType,
			ItemId = ItemId,
			SkillType = SkillType,
			IsShowTips = IsShowTips,
			IsSwitchBack = IsSwitchBack
		};
	}
}
