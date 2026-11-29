using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRangeCheck
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRangeCheck Instance;

	public virtual ERangeCheckType Type => (ERangeCheckType)Instance.Type;

	public static IRangeCheck Create(Aki.UniverseEditor.Interface.Fbs.Action.IRangeCheck? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRangeCheck
		{
			Instance = instance.Value
		};
	}
}
