using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEntityStateCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEntityStateCondition Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string State => Instance.State;

	public static IEntityStateCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEntityStateCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityStateCondition
		{
			Instance = instance.Value
		};
	}
}
