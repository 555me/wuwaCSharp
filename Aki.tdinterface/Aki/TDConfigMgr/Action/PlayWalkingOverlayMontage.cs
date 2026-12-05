using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayWalkingOverlayMontage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayWalkingOverlayMontage? FbInstance;

	protected PlayWalkingOverlayMontage_SetValue? PocoInterface;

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

	public virtual int OverlapMontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverlapMontageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.OverlapMontageId;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageId = value;
		}
	}

	public virtual float? LoopDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopDuration;
			}
			return PocoInterface?.LoopDuration;
		}
		set
		{
			GetOrCreatePoco().LoopDuration = value;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RepeatTimes;
			}
			return PocoInterface?.RepeatTimes;
		}
		set
		{
			GetOrCreatePoco().RepeatTimes = value;
		}
	}

	private PlayWalkingOverlayMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayWalkingOverlayMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayWalkingOverlayMontage_SetValue());
	}

	public static PlayWalkingOverlayMontage Create(Aki.TDConfigMgr.Action.Fb.PlayWalkingOverlayMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayWalkingOverlayMontage
		{
			FbInstance = instance
		};
	}

	public static PlayWalkingOverlayMontage CreateFromSetValue(PlayWalkingOverlayMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayWalkingOverlayMontage
		{
			PocoInterface = value
		};
	}

	public PlayWalkingOverlayMontage_SetValue ToSetValue()
	{
		return new PlayWalkingOverlayMontage_SetValue
		{
			EntityId = EntityId,
			OverlapMontageId = OverlapMontageId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes
		};
	}
}
