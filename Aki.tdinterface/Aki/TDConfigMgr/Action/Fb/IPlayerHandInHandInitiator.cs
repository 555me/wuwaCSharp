using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerHandInHandInitiator : IHandInHandInitiatorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerHandInHandInitiator Instance;

	public override EHandInHandInitiatorType Type => (EHandInHandInitiatorType)Instance.Type;

	public static IPlayerHandInHandInitiator Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerHandInHandInitiator? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerHandInHandInitiator
		{
			Instance = instance.Value
		};
	}
}
