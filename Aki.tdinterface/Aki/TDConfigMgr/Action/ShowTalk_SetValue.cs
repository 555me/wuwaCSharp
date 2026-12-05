using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ShowTalk_SetValue
{
	public bool? ResetCamera;

	public List<ITalkItem> TalkItems;

	public IShowTalkOutline? TalkOutline;

	public string? SequenceDataAsset;

	public List<IShowTalkFrameEvent>? TalkFrameEvents;

	public List<List<int>>? TalkSequence;

	public List<string>? SequenceNames;

	public Dictionary<int, List<ITalkSequenceTransition>>? SequenceTransitions;

	public bool? SaveFinalPos;

	public SetBlendAnim? SeqBlendAnim;

	public string? EdSequencePath;

	public IPlotConfig? EdPlotConfig;

	public string? EdPreSeqSavePath;
}
