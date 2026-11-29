using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongExploration2 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration2? FbInstance;

	protected new IQiuyuanQinggongExploration2_SetValue? PocoInterface;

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

	private IQiuyuanQinggongExploration2_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongExploration2 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongExploration2_SetValue());
	}

	public static IQiuyuanQinggongExploration2 Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration2? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration2
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongExploration2 CreateFromSetValue(IQiuyuanQinggongExploration2_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration2
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongExploration2_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongExploration2_SetValue
		{
			Type = Type
		};
	}
}
