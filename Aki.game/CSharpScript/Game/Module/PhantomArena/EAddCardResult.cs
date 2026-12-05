namespace CSharpScript.Game.Module.PhantomArena;

public enum EAddCardResult
{
	Success,
	CoreSlotLocked,
	TotalCoreCardCountLimit,
	TotalFieldCardCountLimit,
	TotalItemCardCountLimit,
	CoreCardSlotLimit,
	TotalNormalCardCountLimit,
	NormalCardSlotLimit,
	ElementLimit,
	CardMaxLimitByCost3,
	CardMaxLimitByCost1,
	AddCountZero
}
