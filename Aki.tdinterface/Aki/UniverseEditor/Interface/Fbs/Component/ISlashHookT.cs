using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlashHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public ESlashHitType SlashHitType { get; set; }

	public ESlashAngleType SlashAngleType { get; set; }

	public ESlashDirType DefaultSlashDir { get; set; }

	public IVectorInfoT CharacterLookAt { get; set; }

	public int CharacterLookAtPointId { get; set; }

	public int SlashBackSafePointId { get; set; }

	public bool IsAdjustCameraConfig { get; set; }

	public byte NullMask { get; set; }

	public ISlashHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		SlashHitType = ESlashHitType.HeavySlash;
		SlashAngleType = ESlashAngleType.Slash45;
		DefaultSlashDir = ESlashDirType.Horizontal;
		CharacterLookAt = null;
		CharacterLookAtPointId = 0;
		SlashBackSafePointId = 0;
		IsAdjustCameraConfig = false;
		NullMask = 0;
	}
}
