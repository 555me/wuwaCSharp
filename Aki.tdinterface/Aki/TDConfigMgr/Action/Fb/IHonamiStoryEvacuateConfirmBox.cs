using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHonamiStoryEvacuateConfirmBox : IInteractionConfirmBoxType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryEvacuateConfirmBox Instance;

	public override EInteractionConfirmBoxType Type => (EInteractionConfirmBoxType)Instance.Type;

	public static IHonamiStoryEvacuateConfirmBox Create(Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryEvacuateConfirmBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHonamiStoryEvacuateConfirmBox
		{
			Instance = instance.Value
		};
	}
}
