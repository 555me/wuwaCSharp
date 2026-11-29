using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableSplineMoveModel : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableSplineMoveModel? FbInstance;

	protected EnableSplineMoveModel_SetValue? PocoInterface;

	public virtual ISplineMoveConfig Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private EnableSplineMoveModel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableSplineMoveModel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableSplineMoveModel_SetValue());
	}

	public static EnableSplineMoveModel Create(Aki.TDConfigMgr.Action.Fb.EnableSplineMoveModel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableSplineMoveModel
		{
			FbInstance = instance
		};
	}

	public static EnableSplineMoveModel CreateFromSetValue(EnableSplineMoveModel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableSplineMoveModel
		{
			PocoInterface = value
		};
	}

	public EnableSplineMoveModel_SetValue ToSetValue()
	{
		return new EnableSplineMoveModel_SetValue
		{
			Config = Config
		};
	}
}
