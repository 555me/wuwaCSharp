using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientExecEntityPrefabOption
{
	protected Aki.TDConfigMgr.Action.Fb.IClientExecEntityPrefabOption? FbInstance;

	protected IClientExecEntityPrefabOption_SetValue? PocoInterface;

	public virtual EClientExecEntityPrefabOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientExecEntityPrefabOption.ModifyPrefabParams;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientExecEntityPrefabOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientExecEntityPrefabOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientExecEntityPrefabOption_SetValue());
	}

	public static IClientExecEntityPrefabOption Create(Aki.TDConfigMgr.Action.Fb.IClientExecEntityPrefabOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientExecEntityPrefabOption
		{
			FbInstance = instance
		};
	}

	public static IClientExecEntityPrefabOption CreateFromSetValue(IClientExecEntityPrefabOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientExecEntityPrefabOption
		{
			PocoInterface = value
		};
	}

	public IClientExecEntityPrefabOption_SetValue ToSetValue()
	{
		return new IClientExecEntityPrefabOption_SetValue
		{
			Type = Type
		};
	}
}
