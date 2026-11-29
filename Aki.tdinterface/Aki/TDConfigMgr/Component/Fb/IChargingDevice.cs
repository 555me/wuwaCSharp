using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChargingDevice : IProgressBarControl
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChargingDevice Instance;

	public override EProgressBarControlType Type => (EProgressBarControlType)Instance.Type;

	public override int MaxValue => Instance.MaxValue;

	public override int InitValue => Instance.InitValue;

	public override int? ProgressPerformanceAttribute
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ProgressPerformanceAttribute;
		}
	}

	public virtual int IncreaseSpeed => Instance.IncreaseSpeed;

	public virtual int HitExtraValue => Instance.HitExtraValue;

	public static IChargingDevice Create(Aki.UniverseEditor.Interface.Fbs.Component.IChargingDevice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChargingDevice
		{
			Instance = instance.Value
		};
	}
}
