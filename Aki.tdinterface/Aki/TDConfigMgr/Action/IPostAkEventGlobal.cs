using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPostAkEventGlobal : IPostAkEventType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPostAkEventGlobal? FbInstance;

	protected new IPostAkEventGlobal_SetValue? PocoInterface;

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

	private IPostAkEventGlobal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPostAkEventGlobal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPostAkEventGlobal_SetValue());
	}

	public static IPostAkEventGlobal Create(Aki.TDConfigMgr.Action.Fb.IPostAkEventGlobal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPostAkEventGlobal
		{
			FbInstance = instance
		};
	}

	public static IPostAkEventGlobal CreateFromSetValue(IPostAkEventGlobal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPostAkEventGlobal
		{
			PocoInterface = value
		};
	}

	public new IPostAkEventGlobal_SetValue ToSetValue()
	{
		return new IPostAkEventGlobal_SetValue
		{
			Type = Type,
			AkEvent = AkEvent
		};
	}
}
