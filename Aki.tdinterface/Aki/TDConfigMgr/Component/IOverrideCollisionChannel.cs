using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOverrideCollisionChannel
{
	protected Aki.TDConfigMgr.Component.Fb.IOverrideCollisionChannel? FbInstance;

	protected IOverrideCollisionChannel_SetValue? PocoInterface;

	public virtual ECollisionChannelPreset? CollisionChannelPreset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollisionChannelPreset;
			}
			return PocoInterface?.CollisionChannelPreset;
		}
		set
		{
			GetOrCreatePoco().CollisionChannelPreset = value;
		}
	}

	public virtual float? BlurResponseRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BlurResponseRadius;
			}
			return PocoInterface?.BlurResponseRadius;
		}
		set
		{
			GetOrCreatePoco().BlurResponseRadius = value;
		}
	}

	private IOverrideCollisionChannel_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOverrideCollisionChannel 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOverrideCollisionChannel_SetValue());
	}

	public static IOverrideCollisionChannel Create(Aki.TDConfigMgr.Component.Fb.IOverrideCollisionChannel? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOverrideCollisionChannel
		{
			FbInstance = instance
		};
	}

	public static IOverrideCollisionChannel CreateFromSetValue(IOverrideCollisionChannel_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOverrideCollisionChannel
		{
			PocoInterface = value
		};
	}

	public IOverrideCollisionChannel_SetValue ToSetValue()
	{
		return new IOverrideCollisionChannel_SetValue
		{
			CollisionChannelPreset = CollisionChannelPreset,
			BlurResponseRadius = BlurResponseRadius
		};
	}
}
