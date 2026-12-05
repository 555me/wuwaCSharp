using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAstrologyTextUiConfigT
{
	public ETextUiType Type { get; set; }

	public string InitTipText { get; set; }

	public string ProgressTipText { get; set; }

	public string SkipText { get; set; }

	public string FinishText { get; set; }

	public List<string> InitDialogues { get; set; }

	public int SkipConfirmBoxId { get; set; }

	public string LoopAudioEvent { get; set; }

	public byte NullMask { get; set; }

	public IAstrologyTextUiConfigT()
	{
		Type = ETextUiType.Astrology;
		InitTipText = null;
		ProgressTipText = null;
		SkipText = null;
		FinishText = null;
		InitDialogues = null;
		SkipConfirmBoxId = 0;
		LoopAudioEvent = null;
		NullMask = 0;
	}
}
