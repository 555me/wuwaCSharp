using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IKiteHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public string HookDataAssetOverride { get; set; }

	public bool SupportSwitchHookMidway { get; set; }

	public byte NullMask { get; set; }

	public IKiteHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		HookDataAssetOverride = null;
		SupportSwitchHookMidway = false;
		NullMask = 0;
	}
}
