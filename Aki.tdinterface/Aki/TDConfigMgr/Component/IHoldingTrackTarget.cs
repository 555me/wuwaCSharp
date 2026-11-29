using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHoldingTrackTarget
{
	protected Aki.TDConfigMgr.Component.Fb.IHoldingTrackTarget? FbInstance;

	protected IHoldingTrackTarget_SetValue? PocoInterface;

	public virtual string EffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectPath;
		}
		set
		{
			GetOrCreatePoco().EffectPath = value;
		}
	}

	public virtual int EffectLength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectLength;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EffectLength;
		}
		set
		{
			GetOrCreatePoco().EffectLength = value;
		}
	}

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

	private IHoldingTrackTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHoldingTrackTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHoldingTrackTarget_SetValue());
	}

	public static IHoldingTrackTarget Create(Aki.TDConfigMgr.Component.Fb.IHoldingTrackTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHoldingTrackTarget
		{
			FbInstance = instance
		};
	}

	public static IHoldingTrackTarget CreateFromSetValue(IHoldingTrackTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHoldingTrackTarget
		{
			PocoInterface = value
		};
	}

	public IHoldingTrackTarget_SetValue ToSetValue()
	{
		return new IHoldingTrackTarget_SetValue
		{
			EffectPath = EffectPath,
			EffectLength = EffectLength,
			EntityId = EntityId
		};
	}
}
