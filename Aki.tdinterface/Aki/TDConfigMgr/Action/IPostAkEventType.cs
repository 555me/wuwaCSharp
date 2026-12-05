using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPostAkEventType
{
	protected Aki.TDConfigMgr.Action.Fb.IPostAkEventType? FbInstance;

	protected IPostAkEventType_SetValue? PocoInterface;

	public virtual EPostAkEvent Type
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

	private IPostAkEventType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPostAkEventType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPostAkEventType_SetValue());
	}

	public static IPostAkEventType Create(Aki.TDConfigMgr.Action.Fb.IPostAkEventType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPostAkEventType
		{
			FbInstance = instance
		};
	}

	public static IPostAkEventType CreateFromSetValue(IPostAkEventType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPostAkEventType
		{
			PocoInterface = value
		};
	}

	public IPostAkEventType_SetValue ToSetValue()
	{
		return new IPostAkEventType_SetValue
		{
			Type = Type
		};
	}
}
