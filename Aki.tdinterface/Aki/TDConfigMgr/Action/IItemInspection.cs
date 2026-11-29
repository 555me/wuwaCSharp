using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IItemInspection : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.IItemInspection? FbInstance;

	protected new IItemInspection_SetValue? PocoInterface;

	private ISequenceUnlockPoints _InteractPointsConfigCache;

	private bool _InteractPointsConfigInited;

	private IConeRangeCheck _RangeCheckConfigCache;

	private bool _RangeCheckConfigInited;

	private IAstrologyTextUiConfig _TextUiConfigCache;

	private bool _TextUiConfigInited;

	private IItemInspectFinishEffect _ItemInteractFinishEffectCache;

	private bool _ItemInteractFinishEffectInited;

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

	public virtual string PrefabPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.PrefabPath;
		}
		set
		{
			GetOrCreatePoco().PrefabPath = value;
		}
	}

	public virtual float RotateSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotateSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.RotateSpeed;
		}
		set
		{
			GetOrCreatePoco().RotateSpeed = value;
		}
	}

	public virtual ISequenceUnlockPoints InteractPointsConfig
	{
		get
		{
			if (_InteractPointsConfigInited)
			{
				return _InteractPointsConfigCache;
			}
			_InteractPointsConfigInited = true;
			if (FbInstance != null)
			{
				_InteractPointsConfigCache = ISequenceUnlockPoints.Create(FbInstance.InteractPointsConfig);
			}
			else
			{
				_InteractPointsConfigCache = PocoInterface?.InteractPointsConfig;
			}
			return _InteractPointsConfigCache;
		}
		set
		{
			GetOrCreatePoco().InteractPointsConfig = value;
			_InteractPointsConfigInited = false;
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
			if (FbInstance != null)
			{
				_RangeCheckConfigCache = IConeRangeCheck.Create(FbInstance.RangeCheckConfig);
			}
			else
			{
				_RangeCheckConfigCache = PocoInterface?.RangeCheckConfig;
			}
			return _RangeCheckConfigCache;
		}
		set
		{
			GetOrCreatePoco().RangeCheckConfig = value;
			_RangeCheckConfigInited = false;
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
			if (FbInstance != null)
			{
				_TextUiConfigCache = IAstrologyTextUiConfig.Create(FbInstance.TextUiConfig);
			}
			else
			{
				_TextUiConfigCache = PocoInterface?.TextUiConfig;
			}
			return _TextUiConfigCache;
		}
		set
		{
			GetOrCreatePoco().TextUiConfig = value;
			_TextUiConfigInited = false;
		}
	}

	public virtual bool? CanExit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanExit;
			}
			return PocoInterface?.CanExit;
		}
		set
		{
			GetOrCreatePoco().CanExit = value;
		}
	}

	public virtual float? ItemOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ItemOffsetDistance;
			}
			return PocoInterface?.ItemOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().ItemOffsetDistance = value;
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
			if (FbInstance != null)
			{
				_ItemInteractFinishEffectCache = IItemInspectFinishEffect.Create(FbInstance.ItemInteractFinishEffect);
			}
			else
			{
				_ItemInteractFinishEffectCache = PocoInterface?.ItemInteractFinishEffect;
			}
			return _ItemInteractFinishEffectCache;
		}
		set
		{
			GetOrCreatePoco().ItemInteractFinishEffect = value;
			_ItemInteractFinishEffectInited = false;
		}
	}

	private IItemInspection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemInspection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemInspection_SetValue());
	}

	public static IItemInspection Create(Aki.TDConfigMgr.Action.Fb.IItemInspection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemInspection
		{
			FbInstance = instance
		};
	}

	public static IItemInspection CreateFromSetValue(IItemInspection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemInspection
		{
			PocoInterface = value
		};
	}

	public new IItemInspection_SetValue ToSetValue()
	{
		return new IItemInspection_SetValue
		{
			Type = Type,
			PrefabPath = PrefabPath,
			RotateSpeed = RotateSpeed,
			InteractPointsConfig = InteractPointsConfig,
			RangeCheckConfig = RangeCheckConfig,
			TextUiConfig = TextUiConfig,
			CanExit = CanExit,
			ItemOffsetDistance = ItemOffsetDistance,
			ItemInteractFinishEffect = ItemInteractFinishEffect
		};
	}
}
