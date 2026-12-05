using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGamePadInteractVibration
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGamePadInteractVibration Instance;

	public virtual string? LongPressingEffect => Instance.LongPressingEffect;

	public virtual string? LongPressFinishedEffect => Instance.LongPressFinishedEffect;

	public static IGamePadInteractVibration Create(Aki.UniverseEditor.Interface.Fbs.Action.IGamePadInteractVibration? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGamePadInteractVibration
		{
			Instance = instance.Value
		};
	}
}
