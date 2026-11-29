using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorConstraintConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorConstraintConfig Instance;

	private List<EPlayerInputConstraintType>? _DisableInputCache;

	private bool _DisableInputInited;

	public virtual List<EPlayerInputConstraintType>? DisableInput
	{
		get
		{
			if (_DisableInputInited)
			{
				return _DisableInputCache;
			}
			_DisableInputInited = true;
			if ((Instance.NullMask & 1) == 0)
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

	public static IMotorConstraintConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorConstraintConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorConstraintConfig
		{
			Instance = instance.Value
		};
	}
}
