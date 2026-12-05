using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;

public class QuestMultiLineTimePointData
{
	private readonly int ConfigId;

	private bool UnLock;

	private List<int>? UnlockComponentGroups;

	private QuestMultiLineBranchPageData? QuestMultiLineBranchPageData;

	private OneQuestBranchPageInfo? BranchPageInfo;

	private readonly Dictionary<int, QuestMultiLineComponentData> UnlockComponentMap = new Dictionary<int, QuestMultiLineComponentData>();

	private readonly Dictionary<int, bool> FightAreaMap = new Dictionary<int, bool>();

	private readonly Nullable Config;

	public List<int> FightAreas
	{
		get
		{
			List<int> list = new List<int>();
			foreach (int key in FightAreaMap.Keys)
			{
				list.Add(key);
			}
			return list;
		}
	}

	public List<QuestMultiLineComponentData> UnlockComponentArray
	{
		get
		{
			List<QuestMultiLineComponentData> list = new List<QuestMultiLineComponentData>();
			foreach (QuestMultiLineComponentData value in UnlockComponentMap.Values)
			{
				list.Add(value);
			}
			return list;
		}
	}

	public Dictionary<int, QuestMultiLineComponentData> UnlockComponent => UnlockComponentMap;

	public List<QuestMultiLineComponentData> UnlockComponents => UnlockComponentArray;

	public Dictionary<int, bool> FightingAreaMap => FightAreaMap;

	public bool IsUnLock
	{
		get
		{
			return UnLock;
		}
		set
		{
			UnLock = value;
		}
	}

	public int Id => ConfigId;

	public string Name
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.Name;
		}
	}

	public int QuestId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.QuestId;
		}
	}

	public string ScreenEffect
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.ScreenEffect;
		}
	}

	public int BranchPage
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.BranchPage;
		}
	}

	public int Sort
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.Sort;
		}
	}

	public int[] ComponentGroup
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.ComponentGroup();
		}
	}

	public bool IsBranchNode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.IsBranchNode;
		}
	}

	public string Title
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.Title;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.Desc;
		}
	}

	public string NameBottom
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			QuestTimePointConfig value = Config.Value;
			return value.NameBottom;
		}
	}

	public QuestMultiLineBranchPageData? BranchPageData => QuestMultiLineBranchPageData;

	public bool IsBranchTimePoint => BranchPage != 0;

	public OneQuestBranchPageInfo? BranchPageInfoData => BranchPageInfo;

	public QuestMultiLineTimePointData(QuestTimePointConfig config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		ConfigId = config.Id;
	}

	public void RefreshUnComponentGroups(Dictionary<int, bool> groupIdMap)
	{
		UnlockComponentGroups = new List<int>();
		int[] componentGroup = ComponentGroup;
		foreach (int num in componentGroup)
		{
			if (groupIdMap.GetValueOrDefault(num, defaultValue: false))
			{
				UnlockComponentGroups.Add(num);
			}
		}
		RefreshUnlockComponentAndFightArea();
	}

	private void RefreshUnlockComponentAndFightArea()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		UnlockComponentMap.Clear();
		FightAreaMap.Clear();
		if (UnlockComponentGroups == null)
		{
			return;
		}
		foreach (int unlockComponentGroup in UnlockComponentGroups)
		{
			Nullable branchComponentGroupConfig = QuestMultiLineConfig.GetBranchComponentGroupConfig(unlockComponentGroup);
			if (!branchComponentGroupConfig.HasValue)
			{
				continue;
			}
			QuestBranchComponentGroup value = branchComponentGroupConfig.Value;
			int[] array = value.ShownArea();
			foreach (int key in array)
			{
				if (!FightAreaMap.GetValueOrDefault(key, defaultValue: false))
				{
					FightAreaMap[key] = true;
				}
			}
			value = branchComponentGroupConfig.Value;
			array = value.BranchComponents();
			foreach (int num in array)
			{
				if (!UnlockComponentMap.ContainsKey(num))
				{
					UnlockComponentMap[num] = new QuestMultiLineComponentData(num);
				}
			}
		}
	}

	public void RefreshBranchInfo(Dictionary<int, OneQuestBranchPageInfo> branchPageInfoMap)
	{
		if (BranchPage == 0)
		{
			BranchPageInfo = null;
			QuestMultiLineBranchPageData = null;
			return;
		}
		if (!branchPageInfoMap.TryGetValue(BranchPage, out OneQuestBranchPageInfo value))
		{
			value = OneQuestBranchPageInfo.Create();
			value.Id = BranchPage;
			value.CurBranch = 0;
		}
		BranchPageInfo = value;
		QuestMultiLineBranchPageData = new QuestMultiLineBranchPageData(BranchPageInfo);
	}
}
