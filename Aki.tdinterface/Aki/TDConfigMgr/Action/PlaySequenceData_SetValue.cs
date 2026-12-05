using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class PlaySequenceData_SetValue
{
	public string Path;

	public bool? ResetCamera;

	public bool? KeepCamera;

	public bool? PreLoadRenderAssets;

	public List<ISequenceFrameEvent>? FrameEvents;

	public bool? SaveFinalPos;

	public SetBlendAnim? SeqBlendAnim;
}
