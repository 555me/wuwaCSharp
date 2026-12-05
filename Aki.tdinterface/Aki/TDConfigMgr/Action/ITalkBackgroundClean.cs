using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackgroundClean : ITalkBackground
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkBackgroundClean? FbInstance;

	protected new ITalkBackgroundClean_SetValue? PocoInterface;

	public override ETalkBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkBackgroundType.Clean;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkBackgroundClean_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackgroundClean 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackgroundClean_SetValue());
	}

	public static ITalkBackgroundClean Create(Aki.TDConfigMgr.Action.Fb.ITalkBackgroundClean? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackgroundClean
		{
			FbInstance = instance
		};
	}

	public static ITalkBackgroundClean CreateFromSetValue(ITalkBackgroundClean_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackgroundClean
		{
			PocoInterface = value
		};
	}

	public new ITalkBackgroundClean_SetValue ToSetValue()
	{
		return new ITalkBackgroundClean_SetValue
		{
			Type = Type
		};
	}
}
