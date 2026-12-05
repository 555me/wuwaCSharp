using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class MotorSoarInWindField : ActionParams
{
	private IMotorSoarInWindField Instance;

	private Aki.TDConfigMgr.Action.IMotorSoarInWindFieldControlType _ControlTypeCache;

	private bool _ControlTypeInited;

	public virtual Aki.TDConfigMgr.Action.IMotorSoarInWindFieldControlType ControlType
	{
		get
		{
			if (_ControlTypeInited)
			{
				return _ControlTypeCache;
			}
			_ControlTypeInited = true;
			_ControlTypeCache = ActionReadHelper.ReadMotorSoarInWindField_ControlType(Instance);
			return _ControlTypeCache;
		}
	}

	public static MotorSoarInWindField Create(IMotorSoarInWindField? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new MotorSoarInWindField
		{
			Instance = instance.Value
		};
	}
}
