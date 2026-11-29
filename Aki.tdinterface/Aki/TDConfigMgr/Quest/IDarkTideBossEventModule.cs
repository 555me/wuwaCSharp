using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideBossEventModule : IDarkTideModule
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideBossEventModule? FbInstance;

	protected new IDarkTideBossEventModule_SetValue? PocoInterface;

	public override EDarkTideModuleType Type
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

	public virtual IDarkTideBossEvent EventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventType;
			}
			return PocoInterface?.EventType;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
		}
	}

	private IDarkTideBossEventModule_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideBossEventModule 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideBossEventModule_SetValue());
	}

	public static IDarkTideBossEventModule Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideBossEventModule? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideBossEventModule
		{
			FbInstance = instance
		};
	}

	public static IDarkTideBossEventModule CreateFromSetValue(IDarkTideBossEventModule_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideBossEventModule
		{
			PocoInterface = value
		};
	}

	public new IDarkTideBossEventModule_SetValue ToSetValue()
	{
		return new IDarkTideBossEventModule_SetValue
		{
			Type = Type,
			EventType = EventType
		};
	}
}
