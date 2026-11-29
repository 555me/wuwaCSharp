using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongExploration3 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration3? FbInstance;

	protected new IQiuyuanQinggongExploration3_SetValue? PocoInterface;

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

	private IQiuyuanQinggongExploration3_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongExploration3 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongExploration3_SetValue());
	}

	public static IQiuyuanQinggongExploration3 Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration3? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration3
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongExploration3 CreateFromSetValue(IQiuyuanQinggongExploration3_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration3
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongExploration3_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongExploration3_SetValue
		{
			Type = Type
		};
	}
}
