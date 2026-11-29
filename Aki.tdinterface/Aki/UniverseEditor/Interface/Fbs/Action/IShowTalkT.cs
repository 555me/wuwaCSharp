using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkT
{
	public bool ResetCamera { get; set; }

	public List<ITalkItem_UnionUnion> TalkItems { get; set; }

	public IShowTalkOutlineT TalkOutline { get; set; }

	public string SequenceDataAsset { get; set; }

	public List<IShowTalkFrameEventT> TalkFrameEvents { get; set; }

	public List<IShowTalk_TalkSequenceRowT> TalkSequence { get; set; }

	public List<string> SequenceNames { get; set; }

	public List<Record_Int_ITalkSequenceTransitionsT> SequenceTransitions { get; set; }

	public bool SaveFinalPos { get; set; }

	public ISetBlendAnimT SeqBlendAnim { get; set; }

	public byte NullMask { get; set; }

	public IShowTalkT()
	{
		ResetCamera = false;
		TalkItems = null;
		TalkOutline = null;
		SequenceDataAsset = null;
		TalkFrameEvents = null;
		TalkSequence = null;
		SequenceNames = null;
		SequenceTransitions = null;
		SaveFinalPos = false;
		SeqBlendAnim = null;
		NullMask = 0;
	}
}
