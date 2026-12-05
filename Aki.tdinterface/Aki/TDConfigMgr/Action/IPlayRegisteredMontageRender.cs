using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayRegisteredMontageRender
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayRegisteredMontageRender? FbInstance;

	protected IPlayRegisteredMontageRender_SetValue? PocoInterface;

	private IMontageId _MontageIdCache;

	private bool _MontageIdInited;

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

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			if (FbInstance != null)
			{
				_MontageIdCache = IMontageId.Create(FbInstance.MontageId);
			}
			else
			{
				_MontageIdCache = PocoInterface?.MontageId;
			}
			return _MontageIdCache;
		}
		set
		{
			GetOrCreatePoco().MontageId = value;
			_MontageIdInited = false;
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

	private IPlayRegisteredMontageRender_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayRegisteredMontageRender 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayRegisteredMontageRender_SetValue());
	}

	public static IPlayRegisteredMontageRender Create(Aki.TDConfigMgr.Action.Fb.IPlayRegisteredMontageRender? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayRegisteredMontageRender
		{
			FbInstance = instance
		};
	}

	public static IPlayRegisteredMontageRender CreateFromSetValue(IPlayRegisteredMontageRender_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayRegisteredMontageRender
		{
			PocoInterface = value
		};
	}

	public IPlayRegisteredMontageRender_SetValue ToSetValue()
	{
		return new IPlayRegisteredMontageRender_SetValue
		{
			EntityId = EntityId,
			IsOverlayMontage = IsOverlayMontage,
			MontageId = MontageId,
			FaceExpressionId = FaceExpressionId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes,
			KeepMontageWhenEnd = KeepMontageWhenEnd,
			KeepMontageAfterFlow = KeepMontageAfterFlow
		};
	}
}
