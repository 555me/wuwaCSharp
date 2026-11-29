using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LongShan;

public class LongShanStageInfo
{
	public LongShanStageInfo? ProtoStageInfo;

	public Dictionary<int, LongShanTaskInfo> TaskInfoMap = new Dictionary<int, LongShanTaskInfo>();

	public LongShanStageInfo(LongShanStageInfo stateInfo)
	{
		ProtoStageInfo = stateInfo;
		RepeatedField<LongShanTaskInfo> tasks = ProtoStageInfo.Tasks;
		if (tasks == null)
		{
			return;
		}
		foreach (LongShanTaskInfo item in tasks)
		{
			TaskInfoMap[item.Id] = item;
		}
	}
}
