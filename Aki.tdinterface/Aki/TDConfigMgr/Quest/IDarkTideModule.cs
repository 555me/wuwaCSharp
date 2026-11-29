using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideModule
{
	protected Aki.TDConfigMgr.Quest.Fb.IDarkTideModule? FbInstance;

	protected IDarkTideModule_SetValue? PocoInterface;

	public virtual EDarkTideModuleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideModuleType.BossEvent;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideModule_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideModule 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideModule_SetValue());
	}

	public static IDarkTideModule Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideModule? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideModule
		{
			FbInstance = instance
		};
	}

	public static IDarkTideModule CreateFromSetValue(IDarkTideModule_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideModule
		{
			PocoInterface = value
		};
	}

	public IDarkTideModule_SetValue ToSetValue()
	{
		return new IDarkTideModule_SetValue
		{
			Type = Type
		};
	}
}
