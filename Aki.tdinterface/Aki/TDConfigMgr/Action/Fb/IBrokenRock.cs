using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBrokenRock : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBrokenRock Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IBrokenRock Create(Aki.UniverseEditor.Interface.Fbs.Action.IBrokenRock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBrokenRock
		{
			Instance = instance.Value
		};
	}
}
