namespace Aki.TDConfigMgr.Action;

public class IPlayerRoleMontagePlay_SetValue
{
	public EPlayerRoleMontageControlType Type;

	public EMainCharacterSkin? MainCharacterSkin;

	public string? RoleAbp;

	public int MontageId;

	public bool? IsAbpMontage;

	public int? FaceExpressionId;

	public float? LoopDuration;

	public int? RepeatTimes;

	public bool? CanBeInterruptedByInput;
}
