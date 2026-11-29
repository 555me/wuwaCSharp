using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlyingFeatherScanEffect : ISpecificScanEffect
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlyingFeatherScanEffect? FbInstance;

	protected new IFlyingFeatherScanEffect_SetValue? PocoInterface;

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

	private IFlyingFeatherScanEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlyingFeatherScanEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlyingFeatherScanEffect_SetValue());
	}

	public static IFlyingFeatherScanEffect Create(Aki.TDConfigMgr.Action.Fb.IFlyingFeatherScanEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlyingFeatherScanEffect
		{
			FbInstance = instance
		};
	}

	public static IFlyingFeatherScanEffect CreateFromSetValue(IFlyingFeatherScanEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlyingFeatherScanEffect
		{
			PocoInterface = value
		};
	}

	public new IFlyingFeatherScanEffect_SetValue ToSetValue()
	{
		return new IFlyingFeatherScanEffect_SetValue
		{
			Type = Type,
			TriggerPosEntityId = TriggerPosEntityId
		};
	}
}
