using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChargeSlashScanEffect : ISpecificScanEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IChargeSlashScanEffect? FbInstance;

	protected new IChargeSlashScanEffect_SetValue? PocoInterface;

	public override ESpecificScanType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (ESpecificScanType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TriggerPosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerPosEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TriggerPosEntityId;
		}
		set
		{
			GetOrCreatePoco().TriggerPosEntityId = value;
		}
	}

	private IChargeSlashScanEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChargeSlashScanEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChargeSlashScanEffect_SetValue());
	}

	public static IChargeSlashScanEffect Create(Aki.TDConfigMgr.Action.Fb.IChargeSlashScanEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChargeSlashScanEffect
		{
			FbInstance = instance
		};
	}

	public static IChargeSlashScanEffect CreateFromSetValue(IChargeSlashScanEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChargeSlashScanEffect
		{
			PocoInterface = value
		};
	}

	public new IChargeSlashScanEffect_SetValue ToSetValue()
	{
		return new IChargeSlashScanEffect_SetValue
		{
			Type = Type,
			TriggerPosEntityId = TriggerPosEntityId
		};
	}
}
