using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorInitialMontage
{
	protected Aki.TDConfigMgr.Action.Fb.IActorInitialMontage? FbInstance;

	protected IActorInitialMontage_SetValue? PocoInterface;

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

	private IActorInitialMontage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorInitialMontage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorInitialMontage_SetValue());
	}

	public static IActorInitialMontage Create(Aki.TDConfigMgr.Action.Fb.IActorInitialMontage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorInitialMontage
		{
			FbInstance = instance
		};
	}

	public static IActorInitialMontage CreateFromSetValue(IActorInitialMontage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorInitialMontage
		{
			PocoInterface = value
		};
	}

	public IActorInitialMontage_SetValue ToSetValue()
	{
		return new IActorInitialMontage_SetValue
		{
			MontageId = MontageId
		};
	}
}
