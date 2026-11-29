using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDaolingAuthentication : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDaolingAuthentication Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public static IDaolingAuthentication Create(Aki.UniverseEditor.Interface.Fbs.Action.IDaolingAuthentication? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDaolingAuthentication
		{
			Instance = instance.Value
		};
	}
}
