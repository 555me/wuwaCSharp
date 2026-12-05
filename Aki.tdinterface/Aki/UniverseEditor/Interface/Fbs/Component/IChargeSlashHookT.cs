using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChargeSlashHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public List<int> TargetEntityIds { get; set; }

	public float MaxRandomDelayTime { get; set; }

	public IVectorInfoT CharacterLookAt { get; set; }

	public int CharacterLookAtPointId { get; set; }

	public int SlashBackSafePointId { get; set; }

	public bool IsAdjustCameraConfig { get; set; }

	public byte NullMask { get; set; }

	public IChargeSlashHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		TargetEntityIds = null;
		MaxRandomDelayTime = 0f;
		CharacterLookAt = null;
		CharacterLookAtPointId = 0;
		SlashBackSafePointId = 0;
		IsAdjustCameraConfig = false;
		NullMask = 0;
	}
}
