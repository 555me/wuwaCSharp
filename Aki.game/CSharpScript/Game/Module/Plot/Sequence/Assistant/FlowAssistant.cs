using System;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class FlowAssistant : SeqBaseAssistant
{
	public override void PreAllPlay(Action<bool>? callback = null)
	{
		Model.SubSeqLen = Model.SequenceData.剧情资源.Num();
		Model.LastIndex = 0;
		Model.SubSeqIndex = 0;
		Model.NextIndex = 0;
	}

	public override void PreEachPlay()
	{
		Model.NextIndex++;
		if (Model.NextIndex == Model.SubSeqLen)
		{
			Model.NextIndex = -1;
		}
	}

	public override void EachStop()
	{
		Model.LastIndex = Model.SubSeqIndex;
		Model.SubSeqIndex = Model.NextIndex;
	}

	public void SetNextSequenceIndex(int index)
	{
		Model.NextIndex = index;
	}
}
