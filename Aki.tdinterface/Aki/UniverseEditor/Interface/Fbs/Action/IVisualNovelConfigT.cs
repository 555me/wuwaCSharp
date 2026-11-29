using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelConfigT
{
	public EVisualNovelSubType VisualNovelSubType { get; set; }

	public bool EnableReadRecord { get; set; }

	public bool EnableFastForward { get; set; }

	public bool HideControlUi { get; set; }

	public int InitialBackgroundId { get; set; }

	public List<string> InitialAudioEvents { get; set; }

	public ISolarSchoolTimeT InitialTime { get; set; }

	public float EndFadeOutTime { get; set; }

	public byte NullMask { get; set; }

	public IVisualNovelConfigT()
	{
		VisualNovelSubType = EVisualNovelSubType.SolarSchool;
		EnableReadRecord = false;
		EnableFastForward = false;
		HideControlUi = false;
		InitialBackgroundId = 0;
		InitialAudioEvents = null;
		InitialTime = null;
		EndFadeOutTime = 0f;
		NullMask = 0;
	}
}
