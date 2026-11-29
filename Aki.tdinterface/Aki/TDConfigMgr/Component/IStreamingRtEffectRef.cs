using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStreamingRtEffectRef
{
	protected Aki.TDConfigMgr.Component.Fb.IStreamingRtEffectRef? FbInstance;

	protected IStreamingRtEffectRef_SetValue? PocoInterface;

	public virtual string ActorRefKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorRefKey;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ActorRefKey;
		}
		set
		{
			GetOrCreatePoco().ActorRefKey = value;
		}
	}

	private IStreamingRtEffectRef_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStreamingRtEffectRef 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStreamingRtEffectRef_SetValue());
	}

	public static IStreamingRtEffectRef Create(Aki.TDConfigMgr.Component.Fb.IStreamingRtEffectRef? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStreamingRtEffectRef
		{
			FbInstance = instance
		};
	}

	public static IStreamingRtEffectRef CreateFromSetValue(IStreamingRtEffectRef_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStreamingRtEffectRef
		{
			PocoInterface = value
		};
	}

	public IStreamingRtEffectRef_SetValue ToSetValue()
	{
		return new IStreamingRtEffectRef_SetValue
		{
			ActorRefKey = ActorRefKey
		};
	}
}
