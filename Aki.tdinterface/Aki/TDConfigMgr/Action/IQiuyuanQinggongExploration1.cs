using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongExploration1 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration1? FbInstance;

	protected new IQiuyuanQinggongExploration1_SetValue? PocoInterface;

	public override ELeisureInteract Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELeisureInteract.CustomSkill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IQiuyuanQinggongExploration1_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongExploration1_SetValue());
	}

	public static IQiuyuanQinggongExploration1 Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration1? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration1
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongExploration1 CreateFromSetValue(IQiuyuanQinggongExploration1_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration1
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongExploration1_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongExploration1_SetValue
		{
			Type = Type
		};
	}
}
