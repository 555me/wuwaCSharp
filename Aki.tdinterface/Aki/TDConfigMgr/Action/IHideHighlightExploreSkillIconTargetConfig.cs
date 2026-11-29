using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideHighlightExploreSkillIconTargetConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IHideHighlightExploreSkillIconTargetConfig? FbInstance;

	protected IHideHighlightExploreSkillIconTargetConfig_SetValue? PocoInterface;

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

	public virtual int? ItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemId;
			}
			return PocoInterface?.ItemId;
		}
		set
		{
			GetOrCreatePoco().ItemId = value;
		}
	}

	private IHideHighlightExploreSkillIconTargetConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideHighlightExploreSkillIconTargetConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideHighlightExploreSkillIconTargetConfig_SetValue());
	}

	public static IHideHighlightExploreSkillIconTargetConfig Create(Aki.TDConfigMgr.Action.Fb.IHideHighlightExploreSkillIconTargetConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIconTargetConfig
		{
			FbInstance = instance
		};
	}

	public static IHideHighlightExploreSkillIconTargetConfig CreateFromSetValue(IHideHighlightExploreSkillIconTargetConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIconTargetConfig
		{
			PocoInterface = value
		};
	}

	public IHideHighlightExploreSkillIconTargetConfig_SetValue ToSetValue()
	{
		return new IHideHighlightExploreSkillIconTargetConfig_SetValue
		{
			SkillType = SkillType,
			ItemId = ItemId
		};
	}
}
