using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AcceptFishingEntrust : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AcceptFishingEntrust? FbInstance;

	protected AcceptFishingEntrust_SetValue? PocoInterface;

	public virtual int EntrustId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntrustId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntrustId;
		}
		set
		{
			GetOrCreatePoco().EntrustId = value;
		}
	}

	public virtual bool? IsAutoTracking
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAutoTracking;
			}
			return PocoInterface?.IsAutoTracking;
		}
		set
		{
			GetOrCreatePoco().IsAutoTracking = value;
		}
	}

	private AcceptFishingEntrust_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AcceptFishingEntrust 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AcceptFishingEntrust_SetValue());
	}

	public static AcceptFishingEntrust Create(Aki.TDConfigMgr.Action.Fb.AcceptFishingEntrust? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AcceptFishingEntrust
		{
			FbInstance = instance
		};
	}

	public static AcceptFishingEntrust CreateFromSetValue(AcceptFishingEntrust_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AcceptFishingEntrust
		{
			PocoInterface = value
		};
	}

	public AcceptFishingEntrust_SetValue ToSetValue()
	{
		return new AcceptFishingEntrust_SetValue
		{
			EntrustId = EntrustId,
			IsAutoTracking = IsAutoTracking
		};
	}
}
