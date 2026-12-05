using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGamePadInteractVibration
{
	protected Aki.TDConfigMgr.Action.Fb.IGamePadInteractVibration? FbInstance;

	protected IGamePadInteractVibration_SetValue? PocoInterface;

	public virtual string? LongPressingEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongPressingEffect;
			}
			return PocoInterface?.LongPressingEffect;
		}
		set
		{
			GetOrCreatePoco().LongPressingEffect = value;
		}
	}

	public virtual string? LongPressFinishedEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongPressFinishedEffect;
			}
			return PocoInterface?.LongPressFinishedEffect;
		}
		set
		{
			GetOrCreatePoco().LongPressFinishedEffect = value;
		}
	}

	private IGamePadInteractVibration_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGamePadInteractVibration 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGamePadInteractVibration_SetValue());
	}

	public static IGamePadInteractVibration Create(Aki.TDConfigMgr.Action.Fb.IGamePadInteractVibration? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGamePadInteractVibration
		{
			FbInstance = instance
		};
	}

	public static IGamePadInteractVibration CreateFromSetValue(IGamePadInteractVibration_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGamePadInteractVibration
		{
			PocoInterface = value
		};
	}

	public IGamePadInteractVibration_SetValue ToSetValue()
	{
		return new IGamePadInteractVibration_SetValue
		{
			LongPressingEffect = LongPressingEffect,
			LongPressFinishedEffect = LongPressFinishedEffect
		};
	}
}
