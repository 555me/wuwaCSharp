using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayWalkingOverlayRenderMontage
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayWalkingOverlayRenderMontage? FbInstance;

	protected IPlayWalkingOverlayRenderMontage_SetValue? PocoInterface;

	private IMontageId _OverlapMontageIdCache;

	private bool _OverlapMontageIdInited;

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

	public virtual IMontageId OverlapMontageId
	{
		get
		{
			if (_OverlapMontageIdInited)
			{
				return _OverlapMontageIdCache;
			}
			_OverlapMontageIdInited = true;
			if (FbInstance != null)
			{
				_OverlapMontageIdCache = IMontageId.Create(FbInstance.OverlapMontageId);
			}
			else
			{
				_OverlapMontageIdCache = PocoInterface?.OverlapMontageId;
			}
			return _OverlapMontageIdCache;
		}
		set
		{
			GetOrCreatePoco().OverlapMontageId = value;
			_OverlapMontageIdInited = false;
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

	private IPlayWalkingOverlayRenderMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayWalkingOverlayRenderMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayWalkingOverlayRenderMontage_SetValue());
	}

	public static IPlayWalkingOverlayRenderMontage Create(Aki.TDConfigMgr.Action.Fb.IPlayWalkingOverlayRenderMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayWalkingOverlayRenderMontage
		{
			FbInstance = instance
		};
	}

	public static IPlayWalkingOverlayRenderMontage CreateFromSetValue(IPlayWalkingOverlayRenderMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayWalkingOverlayRenderMontage
		{
			PocoInterface = value
		};
	}

	public IPlayWalkingOverlayRenderMontage_SetValue ToSetValue()
	{
		return new IPlayWalkingOverlayRenderMontage_SetValue
		{
			EntityId = EntityId,
			OverlapMontageId = OverlapMontageId,
			LoopDuration = LoopDuration,
			RepeatTimes = RepeatTimes
		};
	}
}
