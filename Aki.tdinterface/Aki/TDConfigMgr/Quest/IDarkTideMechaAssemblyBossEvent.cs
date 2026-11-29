using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideMechaAssemblyBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideMechaAssemblyBossEvent? FbInstance;

	protected new IDarkTideMechaAssemblyBossEvent_SetValue? PocoInterface;

	public override EDarkTideBossEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideBossEventType.XinjilemuChase;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideMechaAssemblyBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideMechaAssemblyBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideMechaAssemblyBossEvent_SetValue());
	}

	public static IDarkTideMechaAssemblyBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideMechaAssemblyBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideMechaAssemblyBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideMechaAssemblyBossEvent CreateFromSetValue(IDarkTideMechaAssemblyBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideMechaAssemblyBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideMechaAssemblyBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideMechaAssemblyBossEvent_SetValue
		{
			Type = Type
		};
	}
}
