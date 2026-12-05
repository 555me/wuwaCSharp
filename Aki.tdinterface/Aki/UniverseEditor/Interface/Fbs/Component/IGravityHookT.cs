using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGravityHookT
{
	public EHookInteractType Type { get; set; }

	public List<IActionInfoT> HookActions { get; set; }

	public List<IActionInfoT> ExitHookActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public IClientHookActionConfigT ClientHookActionConfig { get; set; }

	public TGravityDirectionUnion GravityDirection { get; set; }

	public int SafePointId { get; set; }

	public int CameraLookAtPointId { get; set; }

	public byte NullMask { get; set; }

	public IGravityHookT()
	{
		Type = EHookInteractType.FixedPointHook;
		HookActions = null;
		ExitHookActions = null;
		FinishActions = null;
		ClientHookActionConfig = null;
		GravityDirection = null;
		SafePointId = 0;
		CameraLookAtPointId = 0;
		NullMask = 0;
	}
}
