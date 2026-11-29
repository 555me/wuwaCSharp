using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IQuestVarContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IQuestVarContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IQuestVarContext Create(Aki.UniverseEditor.Interface.Fbs.Action.IQuestVarContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestVarContext
		{
			Instance = instance.Value
		};
	}
}
