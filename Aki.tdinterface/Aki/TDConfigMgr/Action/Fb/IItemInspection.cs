using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IItemInspection : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IItemInspection Instance;

	private ISequenceUnlockPoints? _InteractPointsConfigCache;

	private bool _InteractPointsConfigInited;

	private IConeRangeCheck? _RangeCheckConfigCache;

	private bool _RangeCheckConfigInited;

	private IAstrologyTextUiConfig? _TextUiConfigCache;

	private bool _TextUiConfigInited;

	private IItemInspectFinishEffect? _ItemInteractFinishEffectCache;

	private bool _ItemInteractFinishEffectInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual string PrefabPath => Instance.PrefabPath;

	public virtual float RotateSpeed => Instance.RotateSpeed;

	public virtual ISequenceUnlockPoints InteractPointsConfig
	{
		get
		{
			if (_InteractPointsConfigInited)
			{
				return _InteractPointsConfigCache;
			}
			_InteractPointsConfigInited = true;
			_InteractPointsConfigCache = ISequenceUnlockPoints.Create(Instance.InteractPointsConfig);
			return _InteractPointsConfigCache;
		}
	}

	public virtual IConeRangeCheck RangeCheckConfig
	{
		get
		{
			if (_RangeCheckConfigInited)
			{
				return _RangeCheckConfigCache;
			}
			_RangeCheckConfigInited = true;
			_RangeCheckConfigCache = IConeRangeCheck.Create(Instance.RangeCheckConfig);
			return _RangeCheckConfigCache;
		}
	}

	public virtual IAstrologyTextUiConfig TextUiConfig
	{
		get
		{
			if (_TextUiConfigInited)
			{
				return _TextUiConfigCache;
			}
			_TextUiConfigInited = true;
			_TextUiConfigCache = IAstrologyTextUiConfig.Create(Instance.TextUiConfig);
			return _TextUiConfigCache;
		}
	}

	public virtual bool? CanExit
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CanExit;
		}
	}

	public virtual float? ItemOffsetDistance
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ItemOffsetDistance;
		}
	}

	public virtual IItemInspectFinishEffect? ItemInteractFinishEffect
	{
		get
		{
			if (_ItemInteractFinishEffectInited)
			{
				return _ItemInteractFinishEffectCache;
			}
			_ItemInteractFinishEffectInited = true;
			_ItemInteractFinishEffectCache = IItemInspectFinishEffect.Create(Instance.ItemInteractFinishEffect);
			return _ItemInteractFinishEffectCache;
		}
	}

	public static IItemInspection Create(Aki.UniverseEditor.Interface.Fbs.Action.IItemInspection? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemInspection
		{
			Instance = instance.Value
		};
	}
}
