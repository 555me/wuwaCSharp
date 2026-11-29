using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcStandbyShowFinitelyInfo_SetValue
{
	public string? Montage;

	public IMontageId? RegisteredMontageId;

	public int? FaceExpressionId;

	public int Time;

	public IIgnoreEntityIdsCollision? IgnoreEntityCollision;
}
