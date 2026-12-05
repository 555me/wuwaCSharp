using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISetRangeActorCollisionResponseToChannels
{
	protected Aki.TDConfigMgr.Component.Fb.ISetRangeActorCollisionResponseToChannels? FbInstance;

	protected ISetRangeActorCollisionResponseToChannels_SetValue? PocoInterface;

	public virtual ECollisionChannelType CollisionChannelType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollisionChannelType;
			}
			if (PocoInterface == null)
			{
				return ECollisionChannelType.WorldStatic;
			}
			return PocoInterface.CollisionChannelType;
		}
		set
		{
			GetOrCreatePoco().CollisionChannelType = value;
		}
	}

	public virtual ECollisionResponseType CollisionResponseType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollisionResponseType;
			}
			if (PocoInterface == null)
			{
				return ECollisionResponseType.Ignore;
			}
			return PocoInterface.CollisionResponseType;
		}
		set
		{
			GetOrCreatePoco().CollisionResponseType = value;
		}
	}

	private ISetRangeActorCollisionResponseToChannels_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetRangeActorCollisionResponseToChannels 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetRangeActorCollisionResponseToChannels_SetValue());
	}

	public static ISetRangeActorCollisionResponseToChannels Create(Aki.TDConfigMgr.Component.Fb.ISetRangeActorCollisionResponseToChannels? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetRangeActorCollisionResponseToChannels
		{
			FbInstance = instance
		};
	}

	public static ISetRangeActorCollisionResponseToChannels CreateFromSetValue(ISetRangeActorCollisionResponseToChannels_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetRangeActorCollisionResponseToChannels
		{
			PocoInterface = value
		};
	}

	public ISetRangeActorCollisionResponseToChannels_SetValue ToSetValue()
	{
		return new ISetRangeActorCollisionResponseToChannels_SetValue
		{
			CollisionChannelType = CollisionChannelType,
			CollisionResponseType = CollisionResponseType
		};
	}
}
