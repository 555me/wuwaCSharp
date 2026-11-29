using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHandInHandInitiatorType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHandInHandInitiatorType Instance;

	public virtual EHandInHandInitiatorType Type => (EHandInHandInitiatorType)Instance.Type;

	public static IHandInHandInitiatorType Create(Aki.UniverseEditor.Interface.Fbs.Action.IHandInHandInitiatorType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInHandInitiatorType
		{
			Instance = instance.Value
		};
	}
}
