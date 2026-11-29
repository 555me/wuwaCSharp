using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICheckGearHit
{
	protected Aki.TDConfigMgr.Component.Fb.ICheckGearHit? FbInstance;

	protected ICheckGearHit_SetValue? PocoInterface;

	public virtual int HitIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HitIndex;
		}
		set
		{
			GetOrCreatePoco().HitIndex = value;
		}
	}

	public virtual List<int> AffectIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AffectIndex;
			}
			return PocoInterface?.AffectIndex;
		}
		set
		{
			GetOrCreatePoco().AffectIndex = value;
		}
	}

	public virtual EGearHitAffectType AffectType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AffectType;
			}
			if (PocoInterface == null)
			{
				return EGearHitAffectType.ChangeNextState;
			}
			return PocoInterface.AffectType;
		}
		set
		{
			GetOrCreatePoco().AffectType = value;
		}
	}

	private ICheckGearHit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckGearHit 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckGearHit_SetValue());
	}

	public static ICheckGearHit Create(Aki.TDConfigMgr.Component.Fb.ICheckGearHit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckGearHit
		{
			FbInstance = instance
		};
	}

	public static ICheckGearHit CreateFromSetValue(ICheckGearHit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckGearHit
		{
			PocoInterface = value
		};
	}

	public ICheckGearHit_SetValue ToSetValue()
	{
		return new ICheckGearHit_SetValue
		{
			HitIndex = HitIndex,
			AffectIndex = AffectIndex,
			AffectType = AffectType
		};
	}
}
