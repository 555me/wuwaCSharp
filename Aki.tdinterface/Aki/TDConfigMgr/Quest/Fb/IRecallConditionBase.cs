using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionBase Instance;

	public virtual ERecallConditionType Type => (ERecallConditionType)Instance.Type;

	public virtual ERecallOperation Operation => (ERecallOperation)Instance.Operation;

	public static IRecallConditionBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallConditionBase
		{
			Instance = instance.Value
		};
	}
}
