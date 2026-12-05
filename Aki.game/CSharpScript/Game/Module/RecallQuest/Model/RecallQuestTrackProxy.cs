using System;
using CSharpScript.Game.Module.QuestNew.Model;

namespace CSharpScript.Game.Module.RecallQuest.Model;

public class RecallQuestTrackProxy : IQuestTrackSlot
{
	private Quest? RecallTrackQuest;

	public Quest? GetTrack()
	{
		return RecallTrackQuest;
	}

	public void SetTrack(Quest? quest)
	{
		RecallTrackQuest = quest;
	}

	public bool Accept(Quest quest)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if ((int)quest.Type != 15)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("任务Id", quest.Id);
			buffer[1] = ("Type", quest.Type);
			instance.Info((ELogModule)106, (ELogAuthor)28, "[Recall] 拒收非 Recall 任务的追踪请求", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}
}
