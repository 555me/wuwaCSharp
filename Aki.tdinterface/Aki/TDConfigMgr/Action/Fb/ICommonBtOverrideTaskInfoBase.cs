using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtOverrideTaskInfoBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverrideTaskInfoBase Instance;

	public virtual ECommonBtPlaceholderTargetType Type => (ECommonBtPlaceholderTargetType)Instance.Type;

	public static ICommonBtOverrideTaskInfoBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtOverrideTaskInfoBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtOverrideTaskInfoBase
		{
			Instance = instance.Value
		};
	}
}
