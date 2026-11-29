using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPathLineMove : ISplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPathLineMove Instance;

	private Aki.TDConfigMgr.Action.IPathLineFacingType _FacingConfigCache;

	private bool _FacingConfigInited;

	public override ESplineMovePattern Type => (ESplineMovePattern)Instance.Type;

	public override float? MaxOffsetDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxOffsetDistance;
		}
	}

	public override bool? IsOneWay
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsOneWay;
		}
	}

	public override float? LayerVerticalLimit
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.LayerVerticalLimit;
		}
	}

	public override bool? DynamicGravity
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DynamicGravity;
		}
	}

	public override float? GravitySwitchAngularVelocity
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.GravitySwitchAngularVelocity;
		}
	}

	public override int? AutoExitDistance
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.AutoExitDistance;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IPathLineFacingType FacingConfig
	{
		get
		{
			if (_FacingConfigInited)
			{
				return _FacingConfigCache;
			}
			_FacingConfigInited = true;
			_FacingConfigCache = ActionReadHelper.ReadIPathLineMove_FacingConfig(Instance);
			return _FacingConfigCache;
		}
	}

	public virtual string? SplineMoveConfigDaPath => Instance.SplineMoveConfigDaPath;

	public virtual bool? IsAdaptiveClimbInput
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.IsAdaptiveClimbInput;
		}
	}

	public virtual bool? IsDisableStopAnim
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.IsDisableStopAnim;
		}
	}

	public virtual bool? IsAllowEarlyExitClimb
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.IsAllowEarlyExitClimb;
		}
	}

	public static IPathLineMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IPathLineMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathLineMove
		{
			Instance = instance.Value
		};
	}
}
