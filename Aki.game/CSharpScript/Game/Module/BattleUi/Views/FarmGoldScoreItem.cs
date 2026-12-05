using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FarmGoldScoreItem : BaseScoreItem
{
	private enum EComponent
	{
		ScoreText,
		BociText
	}

	private bool RunState;

	private int CounterValueIndex;

	private List<int> CurrentScoreIndexArray = new List<int>();

	private readonly List<int> TargetScoreIndexArray = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIArtText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ShowCurrentTextByIndexArray(CurrentScoreIndexArray);
		foreach (var (scoreId, num3) in BattleScoreModel.Instance.GetScoreMap())
		{
			if (num3 > 0 && IsValidScore(scoreId))
			{
				OnBattleScoreChanged(scoreId, num3);
			}
		}
	}

	public override bool IsValidScore(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfig = BattleScoreModel.Instance.GetScoreConfig(scoreId);
		if (scoreConfig.HasValue)
		{
			BattleScoreConf value = scoreConfig.Value;
			if (value.Type == 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnTick(float delta)
	{
		RefreshTreeBociText();
		if (RunState)
		{
			RefreshLowerIndexScoreText(CounterValueIndex, CurrentScoreIndexArray);
			RefreshHigherIndexScoreText(CounterValueIndex, CurrentScoreIndexArray);
			RunState = !CheckCounterValueIndexIfSame(CounterValueIndex, CurrentScoreIndexArray, TargetScoreIndexArray);
			if (!RunState)
			{
				CurrentScoreIndexArray = new List<int>(TargetScoreIndexArray);
			}
			ShowCurrentTextByIndexArray(CurrentScoreIndexArray);
		}
	}

	private void ShowCurrentTextByIndexArray(List<int> indexArray)
	{
		string text = string.Empty;
		foreach (int item in indexArray)
		{
			text += item;
		}
		text = ((text == string.Empty) ? "0" : text);
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(text);
		}
	}

	private void RefreshLowerIndexScoreText(int counterIndex, List<int> currentIndexArray)
	{
		int count = currentIndexArray.Count;
		for (int i = counterIndex + 1; i < count; i++)
		{
			currentIndexArray[i]++;
			if (currentIndexArray[i] > 9)
			{
				currentIndexArray[i] = 0;
			}
		}
	}

	private void RefreshHigherIndexScoreText(int counterIndex, List<int> currentIndexArray)
	{
		int num = counterIndex;
		while (num >= 0)
		{
			currentIndexArray[num]++;
			if (currentIndexArray[num] > 9)
			{
				currentIndexArray[num] = 0;
				num--;
				continue;
			}
			break;
		}
	}

	private bool CheckCounterValueIndexIfSame(int counterIndex, List<int> currentIndexArray, List<int> targetIndexArray)
	{
		for (int i = 0; i <= counterIndex; i++)
		{
			if (currentIndexArray[i] != targetIndexArray[i])
			{
				return false;
			}
		}
		return true;
	}

	private int GetNumValueByIndexArray(List<int> indexArray)
	{
		int count = indexArray.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			num += indexArray[i] * (int)Math.Pow(10.0, count - i - 1);
		}
		return num;
	}

	protected override void OnBattleScoreChanged(int scoreId, int score)
	{
		List<int> list = new List<int>(TargetScoreIndexArray);
		string text = score.ToString();
		int length = text.Length;
		TargetScoreIndexArray.Clear();
		for (int i = 0; i < length; i++)
		{
			TargetScoreIndexArray.Add(int.Parse(text[i].ToString()));
		}
		int numValueByIndexArray = GetNumValueByIndexArray(CurrentScoreIndexArray);
		CurrentScoreIndexArray.Clear();
		if (score < numValueByIndexArray)
		{
			CurrentScoreIndexArray = new List<int>(TargetScoreIndexArray);
			RunState = false;
			ShowCurrentTextByIndexArray(CurrentScoreIndexArray);
			return;
		}
		CurrentScoreIndexArray = new List<int>(list);
		for (int j = 0; j < length - list.Count; j++)
		{
			CurrentScoreIndexArray.Insert(0, 0);
		}
		CounterValueIndex = ((length - 2 >= 0) ? (length - 2) : 0);
		RunState = !CheckCounterValueIndexIfSame(CounterValueIndex, CurrentScoreIndexArray, TargetScoreIndexArray);
		ShowCurrentTextByIndexArray(CurrentScoreIndexArray);
	}

	public void RefreshTreeBociText()
	{
		string text = "";
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo?.Tree != null)
		{
			BehaviorTreeViewShowData behaviorTreeViewShowData = instanceDungeonInfo.Tree?.GetBlackBoard()?.CreateShowData();
			if (behaviorTreeViewShowData?.SubStepInfos != null)
			{
				text = MissionViewStepTextUtil.GetStepTextByConfig(behaviorTreeViewShowData.Id, behaviorTreeViewShowData.SubStepInfos[0]);
			}
		}
		GetText(1).SetText(text, true);
	}
}
