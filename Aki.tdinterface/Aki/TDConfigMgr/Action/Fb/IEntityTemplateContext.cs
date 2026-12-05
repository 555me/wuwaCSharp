using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEntityTemplateContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEntityTemplateContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual string Id => Instance.Id;

	public static IEntityTemplateContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IEntityTemplateContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityTemplateContext
		{
			Instance = instance.Value
		};
	}
}
