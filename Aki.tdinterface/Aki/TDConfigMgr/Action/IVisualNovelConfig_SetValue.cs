using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelConfig_SetValue
{
	public EVisualNovelSubType? VisualNovelSubType;

	public bool? EnableReadRecord;

	public bool? EnableFastForward;

	public bool? HideControlUi;

	public int? InitialBackgroundId;

	public List<string>? InitialAudioEvents;

	public ISolarSchoolTime? InitialTime;

	public float? EndFadeOutTime;
}
