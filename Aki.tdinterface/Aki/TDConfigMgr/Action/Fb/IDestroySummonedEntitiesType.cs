using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDestroySummonedEntitiesType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDestroySummonedEntitiesType Instance;

	public virtual ESummonEntityType Type => (ESummonEntityType)Instance.Type;

	public virtual string TemplateId => Instance.TemplateId;

	public static IDestroySummonedEntitiesType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDestroySummonedEntitiesType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroySummonedEntitiesType
		{
			Instance = instance.Value
		};
	}
}
