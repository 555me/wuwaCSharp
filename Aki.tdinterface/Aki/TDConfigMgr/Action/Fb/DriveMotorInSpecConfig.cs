using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DriveMotorInSpecConfig : ActionParams
{
	private IDriveMotorInSpecConfig Instance;

	private Aki.TDConfigMgr.Action.IMotorParamsChangeConfig _MotorParamsChangeConfigCache;

	private bool _MotorParamsChangeConfigInited;

	private List<EPlayerInputConstraintType>? _DisableInputCache;

	private bool _DisableInputInited;

	public virtual Aki.TDConfigMgr.Action.IMotorParamsChangeConfig MotorParamsChangeConfig
	{
		get
		{
			if (_MotorParamsChangeConfigInited)
			{
				return _MotorParamsChangeConfigCache;
			}
			_MotorParamsChangeConfigInited = true;
			_MotorParamsChangeConfigCache = ActionReadHelper.ReadDriveMotorInSpecConfig_MotorParamsChangeConfig(Instance);
			return _MotorParamsChangeConfigCache;
		}
	}

	public virtual bool? IsEnableNitrogen
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsEnableNitrogen;
		}
	}

	public virtual List<EPlayerInputConstraintType>? DisableInput
	{
		get
		{
			if (_DisableInputInited)
			{
				return _DisableInputCache;
			}
			_DisableInputInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int disableInputLength = Instance.DisableInputLength;
			_DisableInputCache = new List<EPlayerInputConstraintType>(disableInputLength);
			for (int i = 0; i < disableInputLength; i++)
			{
				_DisableInputCache.Add((EPlayerInputConstraintType)Instance.DisableInput(i));
			}
			return _DisableInputCache;
		}
	}

	public virtual float Duration => Instance.Duration;

	public virtual bool? IsAffectedByTimeStop
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsAffectedByTimeStop;
		}
	}

	public virtual bool? CanBeInterrupted
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.CanBeInterrupted;
		}
	}

	public static DriveMotorInSpecConfig Create(IDriveMotorInSpecConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DriveMotorInSpecConfig
		{
			Instance = instance.Value
		};
	}
}
