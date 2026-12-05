using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAdjustFixedLookAtTargetRangeEntity : IAdjustFixedLookAtTargetBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IAdjustFixedLookAtTargetRangeEntity? FbInstance;

	protected new IAdjustFixedLookAtTargetRangeEntity_SetValue? PocoInterface;

	private IMovingCameraTimeParams _MovingTimeParamsCache;

	private bool _MovingTimeParamsInited;

	private PlayFlow _MovingFlowCache;

	private bool _MovingFlowInited;

	private ICutCameraConfig _CutCameraConfigCache;

	private bool _CutCameraConfigInited;

	public override EFixedLookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFixedLookAtTargetType.RangeEntity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual IMovingCameraTimeParams? MovingTimeParams
	{
		get
		{
			if (_MovingTimeParamsInited)
			{
				return _MovingTimeParamsCache;
			}
			_MovingTimeParamsInited = true;
			if (FbInstance != null)
			{
				_MovingTimeParamsCache = IMovingCameraTimeParams.Create(FbInstance.MovingTimeParams);
			}
			else
			{
				_MovingTimeParamsCache = PocoInterface?.MovingTimeParams;
			}
			return _MovingTimeParamsCache;
		}
		set
		{
			GetOrCreatePoco().MovingTimeParams = value;
			_MovingTimeParamsInited = false;
		}
	}

	public virtual PlayFlow? MovingFlow
	{
		get
		{
			if (_MovingFlowInited)
			{
				return _MovingFlowCache;
			}
			_MovingFlowInited = true;
			if (FbInstance != null)
			{
				_MovingFlowCache = PlayFlow.Create(FbInstance.MovingFlow);
			}
			else
			{
				_MovingFlowCache = PocoInterface?.MovingFlow;
			}
			return _MovingFlowCache;
		}
		set
		{
			GetOrCreatePoco().MovingFlow = value;
			_MovingFlowInited = false;
		}
	}

	public virtual ICutCameraConfig? CutCameraConfig
	{
		get
		{
			if (_CutCameraConfigInited)
			{
				return _CutCameraConfigCache;
			}
			_CutCameraConfigInited = true;
			if (FbInstance != null)
			{
				_CutCameraConfigCache = ICutCameraConfig.Create(FbInstance.CutCameraConfig);
			}
			else
			{
				_CutCameraConfigCache = PocoInterface?.CutCameraConfig;
			}
			return _CutCameraConfigCache;
		}
		set
		{
			GetOrCreatePoco().CutCameraConfig = value;
			_CutCameraConfigInited = false;
		}
	}

	private IAdjustFixedLookAtTargetRangeEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAdjustFixedLookAtTargetRangeEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAdjustFixedLookAtTargetRangeEntity_SetValue());
	}

	public static IAdjustFixedLookAtTargetRangeEntity Create(Aki.TDConfigMgr.Action.Fb.IAdjustFixedLookAtTargetRangeEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetRangeEntity
		{
			FbInstance = instance
		};
	}

	public static IAdjustFixedLookAtTargetRangeEntity CreateFromSetValue(IAdjustFixedLookAtTargetRangeEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetRangeEntity
		{
			PocoInterface = value
		};
	}

	public new IAdjustFixedLookAtTargetRangeEntity_SetValue ToSetValue()
	{
		return new IAdjustFixedLookAtTargetRangeEntity_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			MovingTimeParams = MovingTimeParams,
			MovingFlow = MovingFlow,
			CutCameraConfig = CutCameraConfig
		};
	}
}
