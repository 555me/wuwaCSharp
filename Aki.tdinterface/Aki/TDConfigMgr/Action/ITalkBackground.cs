using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkBackground
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkBackground? FbInstance;

	protected ITalkBackground_SetValue? PocoInterface;

	public virtual ETalkBackgroundType Type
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

	private ITalkBackground_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkBackground 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkBackground_SetValue());
	}

	public static ITalkBackground Create(Aki.TDConfigMgr.Action.Fb.ITalkBackground? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkBackground
		{
			FbInstance = instance
		};
	}

	public static ITalkBackground CreateFromSetValue(ITalkBackground_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkBackground
		{
			PocoInterface = value
		};
	}

	public ITalkBackground_SetValue ToSetValue()
	{
		return new ITalkBackground_SetValue
		{
			Type = Type
		};
	}
}
