using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopGuestCartethyia : IStopGuestUiAnimationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestCartethyia Instance;

	public override EGuestUiAnimationType Type => (EGuestUiAnimationType)Instance.Type;

	public static IStopGuestCartethyia Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopGuestCartethyia? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopGuestCartethyia
		{
			Instance = instance.Value
		};
	}
}
