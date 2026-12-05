using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITransitionPopupArtTextTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupArtTextTypeBase Instance;

	public virtual ETransitionPopupArtTextType Type => (ETransitionPopupArtTextType)Instance.Type;

	public static ITransitionPopupArtTextTypeBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITransitionPopupArtTextTypeBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITransitionPopupArtTextTypeBase
		{
			Instance = instance.Value
		};
	}
}
