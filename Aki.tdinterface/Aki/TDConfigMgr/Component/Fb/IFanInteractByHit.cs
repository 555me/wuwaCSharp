using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFanInteractByHit : IFanInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractByHit Instance;

	public override EFanInteractType Type => (EFanInteractType)Instance.Type;

	public static IFanInteractByHit Create(Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractByHit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFanInteractByHit
		{
			Instance = instance.Value
		};
	}
}
