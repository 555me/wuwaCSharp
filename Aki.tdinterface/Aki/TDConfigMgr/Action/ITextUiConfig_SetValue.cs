using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITextUiConfig_SetValue
{
	public ETextUiType Type;

	public string? InitTipText;

	public string? ProgressTipText;

	public string? SkipText;

	public string? FinishText;

	public List<string>? InitDialogues;

	public int? SkipConfirmBoxId;

	public string? LoopAudioEvent;
}
