using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandBookProgressOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandBookProgressOption Instance;

	public virtual EHandBookProgressType Type => (EHandBookProgressType)Instance.Type;

	public static IHandBookProgressOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandBookProgressOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandBookProgressOption
		{
			Instance = instance.Value
		};
	}
}
