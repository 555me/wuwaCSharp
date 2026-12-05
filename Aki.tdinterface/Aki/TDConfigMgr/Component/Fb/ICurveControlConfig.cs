using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICurveControlConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICurveControlConfig Instance;

	public virtual ECurveControlType Type => (ECurveControlType)Instance.Type;

	public static ICurveControlConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICurveControlConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICurveControlConfig
		{
			Instance = instance.Value
		};
	}
}
