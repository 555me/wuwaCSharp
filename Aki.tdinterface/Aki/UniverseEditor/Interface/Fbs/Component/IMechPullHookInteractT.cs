using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechPullHookInteractT
{
	public EMechHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public bool IsPlayPullProgress { get; set; }

	public float PullMoveSpeed { get; set; }

	public bool IsFixedWhenNotMech { get; set; }

	public bool DisableAreaEffect { get; set; }

	public bool DisableCollectEffect { get; set; }

	public byte NullMask { get; set; }

	public IMechPullHookInteractT()
	{
		Type = EMechHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		IsPlayPullProgress = false;
		PullMoveSpeed = 0f;
		IsFixedWhenNotMech = false;
		DisableAreaEffect = false;
		DisableCollectEffect = false;
		NullMask = 0;
	}
}
