using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IQiuyuanQinggongExploration4 : ILeisureInteractType
{
	protected new Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration4? FbInstance;

	protected new IQiuyuanQinggongExploration4_SetValue? PocoInterface;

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

	private IQiuyuanQinggongExploration4_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQiuyuanQinggongExploration4 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQiuyuanQinggongExploration4_SetValue());
	}

	public static IQiuyuanQinggongExploration4 Create(Aki.TDConfigMgr.Action.Fb.IQiuyuanQinggongExploration4? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration4
		{
			FbInstance = instance
		};
	}

	public static IQiuyuanQinggongExploration4 CreateFromSetValue(IQiuyuanQinggongExploration4_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQiuyuanQinggongExploration4
		{
			PocoInterface = value
		};
	}

	public new IQiuyuanQinggongExploration4_SetValue ToSetValue()
	{
		return new IQiuyuanQinggongExploration4_SetValue
		{
			Type = Type
		};
	}
}
