using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionInSeamlessType : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionInSeamlessType Instance;

	private IFloorSettings? _FloorSettingsCache;

	private bool _FloorSettingsInited;

	private List<EKeepMovementState>? _KeepMovementStatesCache;

	private bool _KeepMovementStatesInited;

	private ISeamlessTeleportFinishConfig? _SeamlessTeleportFinishConfigCache;

	private bool _SeamlessTeleportFinishConfigInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual string EffectDaPath => Instance.EffectDaPath;

	public virtual float LeastTime => Instance.LeastTime;

	public virtual float EffectExpandTime => Instance.EffectExpandTime;

	public virtual float EffectCollapseTime => Instance.EffectCollapseTime;

	public virtual string? SceneEffectDaPath => Instance.SceneEffectDaPath;

	public virtual string? TransitionWeatherDaPath => Instance.TransitionWeatherDaPath;

	public virtual IFloorSettings? FloorSettings
	{
		get
		{
			if (_FloorSettingsInited)
			{
				return _FloorSettingsCache;
			}
			_FloorSettingsInited = true;
			_FloorSettingsCache = IFloorSettings.Create(Instance.FloorSettings);
			return _FloorSettingsCache;
		}
	}

	public virtual bool? IsTeleportInPlace
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsTeleportInPlace;
		}
	}

	public virtual List<EKeepMovementState>? KeepMovementStates
	{
		get
		{
			if (_KeepMovementStatesInited)
			{
				return _KeepMovementStatesCache;
			}
			_KeepMovementStatesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int keepMovementStatesLength = Instance.KeepMovementStatesLength;
			_KeepMovementStatesCache = new List<EKeepMovementState>(keepMovementStatesLength);
			for (int i = 0; i < keepMovementStatesLength; i++)
			{
				_KeepMovementStatesCache.Add((EKeepMovementState)Instance.KeepMovementStates(i));
			}
			return _KeepMovementStatesCache;
		}
	}

	public virtual ISeamlessTeleportFinishConfig? SeamlessTeleportFinishConfig
	{
		get
		{
			if (_SeamlessTeleportFinishConfigInited)
			{
				return _SeamlessTeleportFinishConfigCache;
			}
			_SeamlessTeleportFinishConfigInited = true;
			_SeamlessTeleportFinishConfigCache = ISeamlessTeleportFinishConfig.Create(Instance.SeamlessTeleportFinishConfig);
			return _SeamlessTeleportFinishConfigCache;
		}
	}

	public virtual bool? IsNormalStreamingLoad
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsNormalStreamingLoad;
		}
	}

	public static ITeleportTransitionInSeamlessType Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionInSeamlessType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionInSeamlessType
		{
			Instance = instance.Value
		};
	}
}
