namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontagePlayRender_SetValue
{
	public ERenderPlayerRoleMontageControlType Type;

	public EMainCharacterSkin? MainCharacterSkin;

	public string? RoleAbp;

	public IMontageId MontageId;

	public int? FaceExpressionId;

	public float? LoopDuration;

	public int? RepeatTimes;

	public bool? CanBeInterruptedByInput;
}
