using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPostAkEventTargeted : IPostAkEventType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPostAkEventTargeted? FbInstance;

	protected new IPostAkEventTargeted_SetValue? PocoInterface;

	public override EPostAkEvent Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPostAkEvent.Global;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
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

	public virtual string AkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEvent;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AkEvent;
		}
		set
		{
			GetOrCreatePoco().AkEvent = value;
		}
	}

	public virtual bool? PersistWhenEntityDestroyed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PersistWhenEntityDestroyed;
			}
			return PocoInterface?.PersistWhenEntityDestroyed;
		}
		set
		{
			GetOrCreatePoco().PersistWhenEntityDestroyed = value;
		}
	}

	private IPostAkEventTargeted_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPostAkEventTargeted_SetValue());
	}

	public static IPostAkEventTargeted Create(Aki.TDConfigMgr.Action.Fb.IPostAkEventTargeted? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPostAkEventTargeted
		{
			FbInstance = instance
		};
	}

	public static IPostAkEventTargeted CreateFromSetValue(IPostAkEventTargeted_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPostAkEventTargeted
		{
			PocoInterface = value
		};
	}

	public new IPostAkEventTargeted_SetValue ToSetValue()
	{
		return new IPostAkEventTargeted_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			AkEvent = AkEvent,
			PersistWhenEntityDestroyed = PersistWhenEntityDestroyed
		};
	}
}
