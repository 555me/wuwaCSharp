using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAdjustFixedLookAtTargetRangeEntity : IAdjustFixedLookAtTargetBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedLookAtTargetRangeEntity Instance;

	private IMovingCameraTimeParams? _MovingTimeParamsCache;

	private bool _MovingTimeParamsInited;

	private PlayFlow? _MovingFlowCache;

	private bool _MovingFlowInited;

	private ICutCameraConfig? _CutCameraConfigCache;

	private bool _CutCameraConfigInited;

	public override EFixedLookAtTargetType Type => (EFixedLookAtTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual IMovingCameraTimeParams? MovingTimeParams
	{
		get
		{
			if (_MovingTimeParamsInited)
			{
				return _MovingTimeParamsCache;
			}
			_MovingTimeParamsInited = true;
			_MovingTimeParamsCache = IMovingCameraTimeParams.Create(Instance.MovingTimeParams);
			return _MovingTimeParamsCache;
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
			_MovingFlowCache = PlayFlow.Create(Instance.MovingFlow);
			return _MovingFlowCache;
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
			_CutCameraConfigCache = ICutCameraConfig.Create(Instance.CutCameraConfig);
			return _CutCameraConfigCache;
		}
	}

	public static IAdjustFixedLookAtTargetRangeEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IAdjustFixedLookAtTargetRangeEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAdjustFixedLookAtTargetRangeEntity
		{
			Instance = instance.Value
		};
	}
}
