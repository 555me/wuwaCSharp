using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableInRangeMotorRadioOperation : IMotorRadioOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableInRangeMotorRadioOperation Instance;

	private Aki.TDConfigMgr.Action.IMotorRadioDisableRange _DisableRangeTypeCache;

	private bool _DisableRangeTypeInited;

	public override EMotorRadioOperationType Type => (EMotorRadioOperationType)Instance.Type;

	public virtual string RangeKey => Instance.RangeKey;

	public virtual Aki.TDConfigMgr.Action.IMotorRadioDisableRange DisableRangeType
	{
		get
		{
			if (_DisableRangeTypeInited)
			{
				return _DisableRangeTypeCache;
			}
			_DisableRangeTypeInited = true;
			_DisableRangeTypeCache = ActionReadHelper.ReadIDisableInRangeMotorRadioOperation_DisableRangeType(Instance);
			return _DisableRangeTypeCache;
		}
	}

	public static IDisableInRangeMotorRadioOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableInRangeMotorRadioOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableInRangeMotorRadioOperation
		{
			Instance = instance.Value
		};
	}
}
