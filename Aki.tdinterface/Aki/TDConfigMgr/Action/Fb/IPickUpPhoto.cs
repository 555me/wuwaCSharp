using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPickUpPhoto : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPickUpPhoto Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int PhotoEntityId => Instance.PhotoEntityId;

	public static IPickUpPhoto Create(Aki.UniverseEditor.Interface.Fbs.Action.IPickUpPhoto? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPickUpPhoto
		{
			Instance = instance.Value
		};
	}
}
