using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayGuestCartethyia : IPlayGuestUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestCartethyia Instance;

	public override EGuestUiAnimationType Type => (EGuestUiAnimationType)Instance.Type;

	public static IPlayGuestCartethyia Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayGuestCartethyia? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayGuestCartethyia
		{
			Instance = instance.Value
		};
	}
}
