using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractAdditionalInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractAdditionalInfo Instance;

	public virtual EInteractAdditionalInfoType Type => (EInteractAdditionalInfoType)Instance.Type;

	public static IInteractAdditionalInfo Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractAdditionalInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractAdditionalInfo
		{
			Instance = instance.Value
		};
	}
}
