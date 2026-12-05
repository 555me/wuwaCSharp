using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDollGrab : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDollGrab Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int TargetDollGrabMachineId => Instance.TargetDollGrabMachineId;

	public static IDollGrab Create(Aki.UniverseEditor.Interface.Fbs.Action.IDollGrab? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrab
		{
			Instance = instance.Value
		};
	}
}
