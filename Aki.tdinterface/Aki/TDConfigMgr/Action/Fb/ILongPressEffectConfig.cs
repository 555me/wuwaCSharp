using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILongPressEffectConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILongPressEffectConfig Instance;

	private IGamePadInteractVibration? _GamePadVibrationCache;

	private bool _GamePadVibrationInited;

	private List<string>? _PlayEffectsCache;

	private bool _PlayEffectsInited;

	public virtual string? CameraShakeBpPath => Instance.CameraShakeBpPath;

	public virtual string? LongPressSound => Instance.LongPressSound;

	public virtual IGamePadInteractVibration? GamePadVibration
	{
		get
		{
			if (_GamePadVibrationInited)
			{
				return _GamePadVibrationCache;
			}
			_GamePadVibrationInited = true;
			_GamePadVibrationCache = IGamePadInteractVibration.Create(Instance.GamePadVibration);
			return _GamePadVibrationCache;
		}
	}

	public virtual string? LongPressScreenEffect => Instance.LongPressScreenEffect;

	public virtual List<string>? PlayEffects
	{
		get
		{
			if (_PlayEffectsInited)
			{
				return _PlayEffectsCache;
			}
			_PlayEffectsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int playEffectsLength = Instance.PlayEffectsLength;
			_PlayEffectsCache = new List<string>(playEffectsLength);
			for (int i = 0; i < playEffectsLength; i++)
			{
				_PlayEffectsCache.Add(Instance.PlayEffects(i));
			}
			return _PlayEffectsCache;
		}
	}

	public static ILongPressEffectConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ILongPressEffectConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILongPressEffectConfig
		{
			Instance = instance.Value
		};
	}
}
