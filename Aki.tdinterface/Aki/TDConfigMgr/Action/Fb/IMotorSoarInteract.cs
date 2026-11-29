using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorSoarInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IMotorSoarInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorSoarInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorSoarInteract
		{
			Instance = instance.Value
		};
	}
}
