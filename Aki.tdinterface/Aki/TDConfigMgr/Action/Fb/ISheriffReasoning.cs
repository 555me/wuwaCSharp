using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISheriffReasoning : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISheriffReasoning Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static ISheriffReasoning Create(Aki.UniverseEditor.Interface.Fbs.Action.ISheriffReasoning? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISheriffReasoning
		{
			Instance = instance.Value
		};
	}
}
