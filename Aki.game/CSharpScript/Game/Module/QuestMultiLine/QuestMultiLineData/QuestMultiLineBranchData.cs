using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;

public class QuestMultiLineBranchData
{
	private EBranchState BranchState;

	private readonly Nullable Config;

	private readonly List<QuestMultiLineComponentData> QuestMultiLineComponentDataList = new List<QuestMultiLineComponentData>();

	public int BranchId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.Id;
		}
	}

	public string Name
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.Name;
		}
	}

	public string Icon
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.Icon;
		}
	}

	public string[] Icons
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.Icons();
		}
	}

	public string Desc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.Desc;
		}
	}

	public int[] FightingAreas
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestBranchConfig value = Config.Value;
			return value.ShownAreaRoute();
		}
	}

	public List<QuestMultiLineComponentData> Components => QuestMultiLineComponentDataList;

	public EBranchState State
	{
		get
		{
			return BranchState;
		}
		set
		{
			BranchState = value;
		}
	}

	public QuestMultiLineBranchData(int configId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Config = QuestMultiLineConfig.GetQuestBranchConfig(configId);
		QuestBranchConfig value = Config.Value;
		int[] array = value.Component();
		for (int i = 0; i < array.Length; i++)
		{
			QuestMultiLineComponentData item = new QuestMultiLineComponentData(array[i]);
			QuestMultiLineComponentDataList.Add(item);
		}
	}
}
