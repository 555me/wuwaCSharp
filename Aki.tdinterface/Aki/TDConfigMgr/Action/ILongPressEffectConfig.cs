using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressEffectConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ILongPressEffectConfig? FbInstance;

	protected ILongPressEffectConfig_SetValue? PocoInterface;

	private IGamePadInteractVibration _GamePadVibrationCache;

	private bool _GamePadVibrationInited;

	public virtual string? CameraShakeBpPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CameraShakeBpPath;
			}
			return PocoInterface?.CameraShakeBpPath;
		}
		set
		{
			GetOrCreatePoco().CameraShakeBpPath = value;
		}
	}

	public virtual string? LongPressSound
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongPressSound;
			}
			return PocoInterface?.LongPressSound;
		}
		set
		{
			GetOrCreatePoco().LongPressSound = value;
		}
	}

	public virtual IGamePadInteractVibration? GamePadVibration
	{
		get
		{
			if (_GamePadVibrationInited)
			{
				return _GamePadVibrationCache;
			}
			_GamePadVibrationInited = true;
			if (FbInstance != null)
			{
				_GamePadVibrationCache = IGamePadInteractVibration.Create(FbInstance.GamePadVibration);
			}
			else
			{
				_GamePadVibrationCache = PocoInterface?.GamePadVibration;
			}
			return _GamePadVibrationCache;
		}
		set
		{
			GetOrCreatePoco().GamePadVibration = value;
			_GamePadVibrationInited = false;
		}
	}

	public virtual string? LongPressScreenEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongPressScreenEffect;
			}
			return PocoInterface?.LongPressScreenEffect;
		}
		set
		{
			GetOrCreatePoco().LongPressScreenEffect = value;
		}
	}

	public virtual List<string>? PlayEffects
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayEffects;
			}
			return PocoInterface?.PlayEffects;
		}
		set
		{
			GetOrCreatePoco().PlayEffects = value;
		}
	}

	private ILongPressEffectConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILongPressEffectConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressEffectConfig_SetValue());
	}

	public static ILongPressEffectConfig Create(Aki.TDConfigMgr.Action.Fb.ILongPressEffectConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressEffectConfig
		{
			FbInstance = instance
		};
	}

	public static ILongPressEffectConfig CreateFromSetValue(ILongPressEffectConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressEffectConfig
		{
			PocoInterface = value
		};
	}

	public ILongPressEffectConfig_SetValue ToSetValue()
	{
		return new ILongPressEffectConfig_SetValue
		{
			CameraShakeBpPath = CameraShakeBpPath,
			LongPressSound = LongPressSound,
			GamePadVibration = GamePadVibration,
			LongPressScreenEffect = LongPressScreenEffect,
			PlayEffects = PlayEffects
		};
	}
}
