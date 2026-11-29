using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRangeConstraint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRangeConstraint Instance;

	public virtual ERangeConstraint Type => (ERangeConstraint)Instance.Type;

	public static IRangeConstraint Create(Aki.UniverseEditor.Interface.Fbs.Component.IRangeConstraint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRangeConstraint
		{
			Instance = instance.Value
		};
	}
}
