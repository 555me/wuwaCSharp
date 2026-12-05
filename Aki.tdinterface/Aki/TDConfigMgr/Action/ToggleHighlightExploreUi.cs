using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ToggleHighlightExploreUi : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ToggleHighlightExploreUi? FbInstance;

	protected ToggleHighlightExploreUi_SetValue? PocoInterface;

	public virtual EHighlightExploreSkillIconType Type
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

	public virtual EHighlightType? HighlightType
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

	private ToggleHighlightExploreUi_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ToggleHighlightExploreUi 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ToggleHighlightExploreUi_SetValue());
	}

	public static ToggleHighlightExploreUi Create(Aki.TDConfigMgr.Action.Fb.ToggleHighlightExploreUi? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ToggleHighlightExploreUi
		{
			FbInstance = instance
		};
	}

	public static ToggleHighlightExploreUi CreateFromSetValue(ToggleHighlightExploreUi_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ToggleHighlightExploreUi
		{
			PocoInterface = value
		};
	}

	public ToggleHighlightExploreUi_SetValue ToSetValue()
	{
		return new ToggleHighlightExploreUi_SetValue
		{
			Type = Type,
			HighlightType = HighlightType
		};
	}
}
