using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDragActorPlayKeyPointConfigT
{
	public IVectorInfoT Position { get; set; }

	public float Radius { get; set; }

	public bool IsSnapping { get; set; }

	public float SnapTime { get; set; }

	public string EnterSendSelfEvent { get; set; }

	public string ExitSendSelfEvent { get; set; }

	public string ReleaseSendSelfEvent { get; set; }

	public List<IActionInfoT> ReleaseClientActions { get; set; }

	public IConditionGroupT Condition { get; set; }

	public byte NullMask { get; set; }

	public IDragActorPlayKeyPointConfigT()
	{
		Position = null;
		Radius = 0f;
		IsSnapping = false;
		SnapTime = 0f;
		EnterSendSelfEvent = null;
		ExitSendSelfEvent = null;
		ReleaseSendSelfEvent = null;
		ReleaseClientActions = null;
		Condition = null;
		NullMask = 0;
	}
}
