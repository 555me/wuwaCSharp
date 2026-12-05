using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBoxAkEvent : IAkEventTypeConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IBoxAkEvent? FbInstance;

	protected new IBoxAkEvent_SetValue? PocoInterface;

	public override EAkEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventType.Point;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EAudioType AudioType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioType;
			}
			if (PocoInterface == null)
			{
				return EAudioType.AudioAMB;
			}
			return PocoInterface.AudioType;
		}
		set
		{
			GetOrCreatePoco().AudioType = value;
		}
	}

	public virtual int Priority
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Priority;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Priority;
		}
		set
		{
			GetOrCreatePoco().Priority = value;
		}
	}

	private IBoxAkEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBoxAkEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBoxAkEvent_SetValue());
	}

	public static IBoxAkEvent Create(Aki.TDConfigMgr.Component.Fb.IBoxAkEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBoxAkEvent
		{
			FbInstance = instance
		};
	}

	public static IBoxAkEvent CreateFromSetValue(IBoxAkEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBoxAkEvent
		{
			PocoInterface = value
		};
	}

	public new IBoxAkEvent_SetValue ToSetValue()
	{
		return new IBoxAkEvent_SetValue
		{
			Type = Type,
			AudioType = AudioType,
			Priority = Priority
		};
	}
}
