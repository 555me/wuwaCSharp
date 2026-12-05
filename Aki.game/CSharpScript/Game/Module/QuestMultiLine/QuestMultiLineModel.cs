using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.QuestMultiLine;

[Model(0)]
public class QuestMultiLineModel : ModelBase
{
	private List<QuestMultiLineTimePointData> TimePointDataArray = new List<QuestMultiLineTimePointData>();

	private readonly Dictionary<int, OneQuestBranchPageInfo> BranchInfoMap = new Dictionary<int, OneQuestBranchPageInfo>();

	private readonly Dictionary<int, bool> UnlockTimePointMap = new Dictionary<int, bool>();

	private readonly Dictionary<int, bool> UnlockComponentsGroupMap = new Dictionary<int, bool>();

	private readonly int CurSelectLineId;

	private static QuestMultiLineModel? _Instance;

	public static QuestMultiLineModel Instance => _Instance;

	public bool IsBranchTimePoint()
	{
		return CurSelectLineId != 0;
	}

	public void SetData(QuestBranchInfo branchInfo)
	{
		BranchInfoMap.Clear();
		UnlockTimePointMap.Clear();
		UnlockComponentsGroupMap.Clear();
		if (branchInfo.QuestBranchInfos != null)
		{
			foreach (OneQuestBranchPageInfo questBranchInfo in branchInfo.QuestBranchInfos)
			{
				BranchInfoMap[questBranchInfo.Id] = questBranchInfo;
			}
		}
		if (branchInfo.UnlockTimePoints != null)
		{
			foreach (int unlockTimePoint in branchInfo.UnlockTimePoints)
			{
				UnlockTimePointMap[unlockTimePoint] = true;
			}
		}
		if (branchInfo.UnlockBranchComponentsGroup != null)
		{
			foreach (int item in branchInfo.UnlockBranchComponentsGroup)
			{
				UnlockComponentsGroupMap[item] = true;
			}
		}
		RefreshTimePoints();
		foreach (QuestMultiLineTimePointData item2 in TimePointDataArray)
		{
			item2.RefreshBranchInfo(BranchInfoMap);
		}
	}

	public void AddData(QuestBranchInfo branchInfo)
	{
		if (branchInfo.QuestBranchInfos != null)
		{
			foreach (OneQuestBranchPageInfo questBranchInfo in branchInfo.QuestBranchInfos)
			{
				BranchInfoMap[questBranchInfo.Id] = questBranchInfo;
			}
		}
		if (branchInfo.UnlockTimePoints != null)
		{
			foreach (int unlockTimePoint in branchInfo.UnlockTimePoints)
			{
				UnlockTimePointMap[unlockTimePoint] = true;
			}
		}
		if (branchInfo.UnlockBranchComponentsGroup != null)
		{
			foreach (int item in branchInfo.UnlockBranchComponentsGroup)
			{
				UnlockComponentsGroupMap[item] = true;
			}
		}
		RefreshTimePoints();
		foreach (QuestMultiLineTimePointData item2 in TimePointDataArray)
		{
			item2.RefreshBranchInfo(BranchInfoMap);
		}
	}

	private void RefreshTimePoints()
	{
		foreach (QuestMultiLineTimePointData item in TimePointDataArray)
		{
			item.IsUnLock = UnlockTimePointMap.GetValueOrDefault(item.Id, defaultValue: false);
			item.RefreshUnComponentGroups(UnlockComponentsGroupMap);
		}
	}

	public List<QuestMultiLineTimePointData> GetQuestTimePoints()
	{
		return TimePointDataArray;
	}

	public QuestMultiLineTimePointData? GetLastUnlockTimePoint()
	{
		for (int num = TimePointDataArray.Count - 1; num >= 0; num--)
		{
			QuestMultiLineTimePointData questMultiLineTimePointData = TimePointDataArray[num];
			if (questMultiLineTimePointData.IsUnLock)
			{
				return questMultiLineTimePointData;
			}
		}
		return null;
	}

	public void RefreshOneBranchPage(OneQuestBranchPageInfo branchPageInfo)
	{
		BranchInfoMap[branchPageInfo.Id] = branchPageInfo;
		FindTimePointByBranchPageId(branchPageInfo.Id)?.RefreshBranchInfo(BranchInfoMap);
		EventSystem.Instance.Emit(EEventName.QuestMultiLineTimePointChange, TimePointDataArray);
	}

	private QuestMultiLineTimePointData? FindTimePointByBranchPageId(int branchPageId)
	{
		foreach (QuestMultiLineTimePointData item in TimePointDataArray)
		{
			if (item.BranchPage == branchPageId)
			{
				return item;
			}
		}
		return null;
	}

	private void InitData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TimePointDataArray = new List<QuestMultiLineTimePointData>();
		IReadOnlyList<QuestTimePointConfig> allTimePointConfigs = QuestMultiLineConfig.GetAllTimePointConfigs();
		if (allTimePointConfigs == null)
		{
			return;
		}
		foreach (QuestTimePointConfig item2 in allTimePointConfigs)
		{
			QuestMultiLineTimePointData item = new QuestMultiLineTimePointData(item2);
			TimePointDataArray.Add(item);
		}
		TimePointDataArray.Sort((QuestMultiLineTimePointData a, QuestMultiLineTimePointData b) => a.Sort - b.Sort);
	}

	protected override bool OnInit()
	{
		InitData();
		return true;
	}

	public bool GetTimePointRedDot(int configId)
	{
		ServerStorageMap serverStorageMap = (ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)43);
		if (!serverStorageMap.Has(configId))
		{
			serverStorageMap.Set(configId, 1);
			return true;
		}
		return serverStorageMap.Get(configId) == 1;
	}

	public void ClearTimePointRedDot(int configId)
	{
		((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)43)).Set(configId, 0);
	}

	public bool GetComponentRedDot(int componentId, EQuestMultiLineRoleType type)
	{
		if (type != EQuestMultiLineRoleType.MainRole)
		{
			return false;
		}
		ServerStorageMap serverStorageMap = (ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)43);
		if (!serverStorageMap.Has(componentId))
		{
			serverStorageMap.Set(componentId, 1);
			return true;
		}
		return serverStorageMap.Get(componentId) == 1;
	}

	public void ClearComponentRedDot(int componentId)
	{
		((ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)43)).Set(componentId, 0);
	}

	public static QuestMultiLineModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new QuestMultiLineModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestMultiLineModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
