using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFanInteractByFKey : IFanInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractByFKey Instance;

	public override EFanInteractType Type => (EFanInteractType)Instance.Type;

	public virtual string TidInteractOptionText => Instance.TidInteractOptionText;

	public virtual string? EdTidInteractOptionText => null;

	public static IFanInteractByFKey Create(Aki.UniverseEditor.Interface.Fbs.Component.IFanInteractByFKey? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFanInteractByFKey
		{
			Instance = instance.Value
		};
	}
}
