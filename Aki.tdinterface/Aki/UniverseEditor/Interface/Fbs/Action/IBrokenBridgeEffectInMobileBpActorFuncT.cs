using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBrokenBridgeEffectInMobileBpActorFuncT
{
	public EBpActorFuncType Type { get; set; }

	public IActorRefT BpActor { get; set; }

	public IBrokenBridgeEffectInMobileBpActorFuncT()
	{
		Type = EBpActorFuncType.CarPaintChange;
		BpActor = null;
	}
}
