using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleDragActorPlayType
{
	protected Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayType? FbInstance;

	protected IToggleDragActorPlayType_SetValue? PocoInterface;

	public virtual EToggleDragActorPlayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleDragActorPlayType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IToggleDragActorPlayType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleDragActorPlayType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleDragActorPlayType_SetValue());
	}

	public static IToggleDragActorPlayType Create(Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleDragActorPlayType
		{
			FbInstance = instance
		};
	}

	public static IToggleDragActorPlayType CreateFromSetValue(IToggleDragActorPlayType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleDragActorPlayType
		{
			PocoInterface = value
		};
	}

	public IToggleDragActorPlayType_SetValue ToSetValue()
	{
		return new IToggleDragActorPlayType_SetValue
		{
			Type = Type
		};
	}
}
