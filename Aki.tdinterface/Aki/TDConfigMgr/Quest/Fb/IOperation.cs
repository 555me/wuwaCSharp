using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IOperation
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IOperation Instance;

	public virtual EOperation Type => (EOperation)Instance.Type;

	public static IOperation Create(Aki.UniverseEditor.Interface.Fbs.Quest.IOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOperation
		{
			Instance = instance.Value
		};
	}
}
