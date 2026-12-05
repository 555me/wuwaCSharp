using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFishingPointAdditionalInfo : IInteractAdditionalInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFishingPointAdditionalInfo Instance;

	public override EInteractAdditionalInfoType Type => (EInteractAdditionalInfoType)Instance.Type;

	public static IFishingPointAdditionalInfo Create(Aki.UniverseEditor.Interface.Fbs.Component.IFishingPointAdditionalInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFishingPointAdditionalInfo
		{
			Instance = instance.Value
		};
	}
}
