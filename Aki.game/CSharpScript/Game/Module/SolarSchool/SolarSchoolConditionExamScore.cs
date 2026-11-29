using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionExamScore : ActivityConditionBase
{
	private int ExamId;

	private int MinScore;

	private int MaxScore;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		ExamId = p.GetInt("ExamId");
		MinScore = p.GetInt("Min", int.MinValue);
		MaxScore = p.GetInt("Max", int.MaxValue);
		return true;
	}

	protected override bool OnCheck()
	{
		int conditionExamScore = SolarSchoolGamePlayModel.Instance.GetConditionExamScore(ExamId);
		if (conditionExamScore >= MinScore)
		{
			return conditionExamScore <= MaxScore;
		}
		return false;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolExamScoreChanged, OnExamScoreChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolExamScoreChanged, OnExamScoreChanged);
	}

	protected override void OnClear()
	{
		ExamId = 0;
		MinScore = 0;
		MaxScore = 0;
	}

	private void OnExamScoreChanged(int examId)
	{
		if (examId == ExamId)
		{
			FinishExecute();
		}
	}
}
