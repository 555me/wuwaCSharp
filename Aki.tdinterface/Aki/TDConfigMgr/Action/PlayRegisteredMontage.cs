using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayRegisteredMontage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayRegisteredMontage? FbInstance;

	protected PlayRegisteredMontage_SetValue? PocoInterface;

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

	public virtual int MontageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MontageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MontageId;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
		}
	}

	public virtual bool? IsOverlayMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOverlayMontage;
			}
			return PocoInterface?.IsOverlayMontage;
		}
		set
		{
			GetOrCreatePoco().IsOverlayMontage = value;
		}
	}

	public virtual bool? IsAbpMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAbpMontage;
			}
			return PocoInterface?.IsAbpMontage;
		}
		set
		{
			GetOrCreatePoco().IsAbpMontage = value;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FaceExpressionId;
			}
			return PocoInterface?.FaceExpressionId;
		}
		set
		{
			GetOrCreatePoco().FaceExpressionId = value;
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

	public virtual bool? KeepMontageWhenEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepMontageWhenEnd;
			}
			return PocoInterface?.KeepMontageWhenEnd;
		}
		set
		{
			GetOrCreatePoco().KeepMontageWhenEnd = value;
		}
	}

	public virtual bool? KeepMontageAfterFlow
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepMontageAfterFlow;
			}
			return PocoInterface?.KeepMontageAfterFlow;
		}
		set
		{
			GetOrCreatePoco().KeepMontageAfterFlow = value;
		}
	}

	private PlayRegisteredMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayRegisteredMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayRegisteredMontage_SetValue());
	}

	public static PlayRegisteredMontage Create(Aki.TDConfigMgr.Action.Fb.PlayRegisteredMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayRegisteredMontage
		{
			FbInstance = instance
		};
	}

	public static PlayRegisteredMontage CreateFromSetValue(PlayRegisteredMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayRegisteredMontage
		{
			PocoInterface = value
		};
	}

	public PlayRegisteredMontage_SetValue ToSetValue()
	{
		return new PlayRegisteredMontage_SetValue
		{
			EntityId = EntityId,
			MontageId = MontageId,
			IsOverlayMontage = IsOverlayMontage,
			IsAbpMontage = IsAbpMontage,
			FaceExpressionId = FaceExpressionId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes,
			KeepMontageWhenEnd = KeepMontageWhenEnd,
			KeepMontageAfterFlow = KeepMontageAfterFlow
		};
	}
}
