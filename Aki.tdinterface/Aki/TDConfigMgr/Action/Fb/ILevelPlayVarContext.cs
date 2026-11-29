using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILevelPlayVarContext : IVarContext
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILevelPlayVarContext Instance;

	public override EVarContext Type => (EVarContext)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ILevelPlayVarContext Create(Aki.UniverseEditor.Interface.Fbs.Action.ILevelPlayVarContext? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayVarContext
		{
			Instance = instance.Value
		};
	}
}
