using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IManipulate : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IManipulate Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int TargetEntityId => Instance.TargetEntityId;

	public static IManipulate Create(Aki.UniverseEditor.Interface.Fbs.Action.IManipulate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IManipulate
		{
			Instance = instance.Value
		};
	}
}
