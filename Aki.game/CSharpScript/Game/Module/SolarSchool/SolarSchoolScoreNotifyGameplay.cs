using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScoreNotifyGameplay : SolarSchoolLetterGameplay
{
	private const string ParamKeyLetterId = "LetterId";

	private const string ParamKeyExamId = "ExamId";

	protected int ExamId { get; private set; }

	protected override int OnExParse(IReadOnlyDictionary<string, string> parameters)
	{
		int paramInt = ActivityActionBase.GetParamInt(parameters, "LetterId");
		ExamId = ActivityActionBase.GetParamInt(parameters, "ExamId");
		if (ExamId <= 0 || paramInt <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("letterId", paramInt);
			buffer[1] = ("examId", ExamId);
			instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][ScoreNotify] 缺少书信Id或考试Id，成绩无法公示", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		if (!playerData.TryGetExamResult(ExamId, out SolarSchoolExamResult result))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("letterId", paramInt);
			buffer2[1] = ("examId", ExamId);
			instance2.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][ScoreNotify] 考试结果不存在，检查流程是否先跑过考试", (ReadOnlySpan<(string, object)>)buffer2);
			return -1;
		}
		playerData.SetExamPublish(ExamId, isPublished: true);
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
		buffer3[0] = ("letterId", paramInt);
		buffer3[1] = ("examId", ExamId);
		buffer3[2] = ("score", result.Score);
		buffer3[3] = ("rank", result.Rank);
		instance3.Info((ELogModule)352, (ELogAuthor)38, "[SolarSchool][ScoreNotify] 成绩已公示", (ReadOnlySpan<(string, object)>)buffer3);
		return paramInt;
	}
}
