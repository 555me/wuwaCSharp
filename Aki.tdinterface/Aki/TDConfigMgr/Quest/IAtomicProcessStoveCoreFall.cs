using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAtomicProcessStoveCoreFall : IAtomicProcessBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IAtomicProcessStoveCoreFall? FbInstance;

	protected new IAtomicProcessStoveCoreFall_SetValue? PocoInterface;

	public override EAtomicProcess Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAtomicProcess.StoveCoreFall;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityIds;
			}
			return PocoInterface?.SplineEntityIds;
		}
		set
		{
			GetOrCreatePoco().SplineEntityIds = value;
		}
	}

	private IAtomicProcessStoveCoreFall_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAtomicProcessStoveCoreFall 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAtomicProcessStoveCoreFall_SetValue());
	}

	public static IAtomicProcessStoveCoreFall Create(Aki.TDConfigMgr.Quest.Fb.IAtomicProcessStoveCoreFall? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAtomicProcessStoveCoreFall
		{
			FbInstance = instance
		};
	}

	public static IAtomicProcessStoveCoreFall CreateFromSetValue(IAtomicProcessStoveCoreFall_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAtomicProcessStoveCoreFall
		{
			PocoInterface = value
		};
	}

	public new IAtomicProcessStoveCoreFall_SetValue ToSetValue()
	{
		return new IAtomicProcessStoveCoreFall_SetValue
		{
			Type = Type,
			SplineEntityIds = SplineEntityIds
		};
	}
}
