using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CloseWalkingOverlayMontage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CloseWalkingOverlayMontage? FbInstance;

	protected CloseWalkingOverlayMontage_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private CloseWalkingOverlayMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CloseWalkingOverlayMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CloseWalkingOverlayMontage_SetValue());
	}

	public static CloseWalkingOverlayMontage Create(Aki.TDConfigMgr.Action.Fb.CloseWalkingOverlayMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CloseWalkingOverlayMontage
		{
			FbInstance = instance
		};
	}

	public static CloseWalkingOverlayMontage CreateFromSetValue(CloseWalkingOverlayMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CloseWalkingOverlayMontage
		{
			PocoInterface = value
		};
	}

	public CloseWalkingOverlayMontage_SetValue ToSetValue()
	{
		return new CloseWalkingOverlayMontage_SetValue
		{
			EntityId = EntityId
		};
	}
}
