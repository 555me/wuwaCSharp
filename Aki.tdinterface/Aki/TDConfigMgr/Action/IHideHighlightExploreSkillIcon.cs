using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideHighlightExploreSkillIcon : ToggleHighlightExploreUi
{
	protected new Aki.TDConfigMgr.Action.Fb.IHideHighlightExploreSkillIcon? FbInstance;

	protected new IHideHighlightExploreSkillIcon_SetValue? PocoInterface;

	private IHideHighlightExploreSkillIconTargetConfig _TargetConfigCache;

	private bool _TargetConfigInited;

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

	public virtual IHideHighlightExploreSkillIconTargetConfig? TargetConfig
	{
		get
		{
			if (_TargetConfigInited)
			{
				return _TargetConfigCache;
			}
			_TargetConfigInited = true;
			if (FbInstance != null)
			{
				_TargetConfigCache = IHideHighlightExploreSkillIconTargetConfig.Create(FbInstance.TargetConfig);
			}
			else
			{
				_TargetConfigCache = PocoInterface?.TargetConfig;
			}
			return _TargetConfigCache;
		}
		set
		{
			GetOrCreatePoco().TargetConfig = value;
			_TargetConfigInited = false;
		}
	}

	private IHideHighlightExploreSkillIcon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideHighlightExploreSkillIcon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideHighlightExploreSkillIcon_SetValue());
	}

	public static IHideHighlightExploreSkillIcon Create(Aki.TDConfigMgr.Action.Fb.IHideHighlightExploreSkillIcon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIcon
		{
			FbInstance = instance
		};
	}

	public static IHideHighlightExploreSkillIcon CreateFromSetValue(IHideHighlightExploreSkillIcon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideHighlightExploreSkillIcon
		{
			PocoInterface = value
		};
	}

	public new IHideHighlightExploreSkillIcon_SetValue ToSetValue()
	{
		return new IHideHighlightExploreSkillIcon_SetValue
		{
			Type = Type,
			HighlightType = HighlightType,
			TargetConfig = TargetConfig
		};
	}
}
