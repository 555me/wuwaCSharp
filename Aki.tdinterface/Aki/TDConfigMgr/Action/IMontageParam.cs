using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMontageParam
{
	protected Aki.TDConfigMgr.Action.Fb.IMontageParam? FbInstance;

	protected IMontageParam_SetValue? PocoInterface;

	private IMontageId _MontageIdCache;

	private bool _MontageIdInited;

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

	public virtual bool? IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			return PocoInterface?.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual bool? KeepPose
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepPose;
			}
			return PocoInterface?.KeepPose;
		}
		set
		{
			GetOrCreatePoco().KeepPose = value;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	private IMontageParam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMontageParam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMontageParam_SetValue());
	}

	public static IMontageParam Create(Aki.TDConfigMgr.Action.Fb.IMontageParam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMontageParam
		{
			FbInstance = instance
		};
	}

	public static IMontageParam CreateFromSetValue(IMontageParam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMontageParam
		{
			PocoInterface = value
		};
	}

	public IMontageParam_SetValue ToSetValue()
	{
		return new IMontageParam_SetValue
		{
			MontageId = MontageId,
			IsLoop = IsLoop,
			KeepPose = KeepPose,
			DelayTime = DelayTime
		};
	}
}
