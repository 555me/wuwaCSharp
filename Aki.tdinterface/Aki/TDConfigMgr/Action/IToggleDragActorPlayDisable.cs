using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleDragActorPlayDisable : IToggleDragActorPlayType
{
	protected new Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayDisable? FbInstance;

	protected new IToggleDragActorPlayDisable_SetValue? PocoInterface;

	public override EToggleDragActorPlayType Type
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

	private IToggleDragActorPlayDisable_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleDragActorPlayDisable 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleDragActorPlayDisable_SetValue());
	}

	public static IToggleDragActorPlayDisable Create(Aki.TDConfigMgr.Action.Fb.IToggleDragActorPlayDisable? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleDragActorPlayDisable
		{
			FbInstance = instance
		};
	}

	public static IToggleDragActorPlayDisable CreateFromSetValue(IToggleDragActorPlayDisable_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleDragActorPlayDisable
		{
			PocoInterface = value
		};
	}

	public new IToggleDragActorPlayDisable_SetValue ToSetValue()
	{
		return new IToggleDragActorPlayDisable_SetValue
		{
			Type = Type
		};
	}
}
