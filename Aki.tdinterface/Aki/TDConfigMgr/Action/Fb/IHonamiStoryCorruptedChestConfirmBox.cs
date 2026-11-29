using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHonamiStoryCorruptedChestConfirmBox : IInteractionConfirmBoxType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryCorruptedChestConfirmBox Instance;

	public override EInteractionConfirmBoxType Type => (EInteractionConfirmBoxType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IHonamiStoryCorruptedChestConfirmBox Create(Aki.UniverseEditor.Interface.Fbs.Action.IHonamiStoryCorruptedChestConfirmBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHonamiStoryCorruptedChestConfirmBox
		{
			Instance = instance.Value
		};
	}
}
