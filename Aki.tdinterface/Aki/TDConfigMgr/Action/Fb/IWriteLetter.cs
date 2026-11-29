using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWriteLetter : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWriteLetter Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IWriteLetter Create(Aki.UniverseEditor.Interface.Fbs.Action.IWriteLetter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWriteLetter
		{
			Instance = instance.Value
		};
	}
}
