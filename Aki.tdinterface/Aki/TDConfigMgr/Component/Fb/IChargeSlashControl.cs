using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IChargeSlashControl : ICurveControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IChargeSlashControl Instance;

	public override ECurveControlType Type => (ECurveControlType)Instance.Type;

	public virtual int UpHeight => Instance.UpHeight;

	public virtual string? UpCurvePath => Instance.UpCurvePath;

	public static IChargeSlashControl Create(Aki.UniverseEditor.Interface.Fbs.Component.IChargeSlashControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChargeSlashControl
		{
			Instance = instance.Value
		};
	}
}
