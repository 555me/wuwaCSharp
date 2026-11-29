using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwing : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwing Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual string SwingDa => Instance.SwingDa;

	public virtual int EntityId => Instance.EntityId;

	public static ISwing Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwing? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwing
		{
			Instance = instance.Value
		};
	}
}
