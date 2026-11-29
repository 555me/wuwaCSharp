using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBaseCurve
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBaseCurve Instance;

	public virtual EBaseCurveType Type => (EBaseCurveType)Instance.Type;

	public virtual float N => Instance.N;

	public virtual string? CurveAsset => Instance.CurveAsset;

	public static IBaseCurve Create(Aki.UniverseEditor.Interface.Fbs.Action.IBaseCurve? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBaseCurve
		{
			Instance = instance.Value
		};
	}
}
