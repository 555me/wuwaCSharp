using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolExamInProgressState : SolarSchoolInstanceInProgressState
{
	private int ExamId;

	protected override void OnEnterState(ESolarSchoolStageStateType? prev)
	{
		InitExam();
		if (ExamId != 0)
		{
			base.OnEnterState(prev);
		}
	}

	protected override void OnTaskFinish(int taskId)
	{
		if (ExamId != 0)
		{
			SettleExam();
		}
		base.OnTaskFinish(taskId);
	}

	private void InitExam()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		ExamId = 0;
		int instanceId = SolarSchoolGamePlayModel.Instance.InstanceId;
		Nullable examByInstanceId = SolarSchoolConfig.Instance.GetExamByInstanceId(instanceId);
		if (!examByInstanceId.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试副本没有对应考试id，检查配置", new ReadOnlySpan<(string, object)>(("instanceId", (object)instanceId)));
			FinishDay();
			return;
		}
		SolarSchoolExam value = examByInstanceId.Value;
		ExamId = value.Id;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		playerData.InitExamResult(ExamId);
		int[] attrList = playerData.GetAttrList();
		int num = SolarSchoolUtils.CalcExamBaseScore(ExamId, attrList);
		AddScore(num);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray8<(string, object)> buffer = default;
		buffer[0] = ("instanceId", instanceId);
		buffer[1] = ("examId", ExamId);
		ref(string, object) reference = ref buffer[2];
		value = examByInstanceId.Value;
		reference = ("examType", value.ExamType);
		buffer[3] = ("attrValues", string.Join(",", attrList));
		ref(string, object) reference2 = ref buffer[4];
		value = examByInstanceId.Value;
		reference2 = ("attrMax", string.Join(",", value.GetAttrMaxArray()));
		ref(string, object) reference3 = ref buffer[5];
		value = examByInstanceId.Value;
		reference3 = ("attrWeight", string.Join(",", value.GetAttrWeightArray()));
		ref(string, object) reference4 = ref buffer[6];
		value = examByInstanceId.Value;
		reference4 = ("scoreMax", value.ScoreMax);
		buffer[7] = ("baseScore", num);
		instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试初始化", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void AddScore(int value)
	{
		if (ExamId == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试未初始化", new ReadOnlySpan<(string, object)>(("value", (object)value)));
			return;
		}
		int num = SolarSchoolGamePlayModel.Instance.PlayerData.AddExamScore(ExamId, value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("examId", ExamId);
		buffer[1] = ("value", value);
		buffer[2] = ("total", num);
		instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试加分", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void SettleExam()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable exam = SolarSchoolConfig.Instance.GetExam(ExamId);
		if (exam.HasValue)
		{
			SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
			SolarSchoolExam value = exam.Value;
			ESolarSchoolExamType examType = (ESolarSchoolExamType)value.ExamType;
			int examScore = playerData.GetExamScore(ExamId);
			value = exam.Value;
			int num = RollRank(value.ScoreRankGroupId, examScore);
			playerData.SetExamResult(new SolarSchoolExamResult(ExamId, examScore, num), examType);
			SolarSchoolGamePlayModel.Instance.LogReporter.ReportStageSettle(ESolarSchoolStageSettleType.Exam);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("examId", ExamId);
			buffer[1] = ("examType", examType);
			buffer[2] = ("score", examScore);
			buffer[3] = ("rank", num);
			instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试结算", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private int RollRank(int rankGroupId, int score)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolExamScoreRank> examScoreRankListByGroupId = SolarSchoolConfig.Instance.GetExamScoreRankListByGroupId(rankGroupId);
		if (examScoreRankListByGroupId == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 名次组缺行，名次记 0", new ReadOnlySpan<(string, object)>(("rankGroupId", (object)rankGroupId)));
			return 0;
		}
		foreach (SolarSchoolExamScoreRank item in examScoreRankListByGroupId)
		{
			SolarSchoolExamScoreRank current = item;
			if (score >= current.ScoreMin && score <= current.ScoreMax)
			{
				int num = Math.Min(current.RankRandMin, current.RankRandMax);
				int num2 = Math.Max(current.RankRandMin, current.RankRandMax) - num + 1;
				int num3 = ((num2 <= 1) ? num : (num + RandomSystem.GetRandomInteger() % num2));
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("ExamId", ExamId);
				buffer[1] = ("RankGroupId", rankGroupId);
				buffer[2] = ("Score", score);
				buffer[3] = ("Rank", num3);
				instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考试排名计算", (ReadOnlySpan<(string, object)>)buffer);
				return num3;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("rankGroupId", rankGroupId);
		buffer2[1] = ("score", score);
		instance2.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 分数不落在任何名次区间，名次记 0", (ReadOnlySpan<(string, object)>)buffer2);
		return 0;
	}
}
