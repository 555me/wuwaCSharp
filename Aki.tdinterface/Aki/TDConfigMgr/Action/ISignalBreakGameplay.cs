using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISignalBreakGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ISignalBreakGameplay? FbInstance;

	protected new ISignalBreakGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string SignalBreakId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SignalBreakId;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SignalBreakId;
		}
		set
		{
			GetOrCreatePoco().SignalBreakId = value;
		}
	}

	private ISignalBreakGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISignalBreakGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISignalBreakGameplay_SetValue());
	}

	public static ISignalBreakGameplay Create(Aki.TDConfigMgr.Action.Fb.ISignalBreakGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISignalBreakGameplay
		{
			FbInstance = instance
		};
	}

	public static ISignalBreakGameplay CreateFromSetValue(ISignalBreakGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISignalBreakGameplay
		{
			PocoInterface = value
		};
	}

	public new ISignalBreakGameplay_SetValue ToSetValue()
	{
		return new ISignalBreakGameplay_SetValue
		{
			Type = Type,
			SignalBreakId = SignalBreakId
		};
	}
}
