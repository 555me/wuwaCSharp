using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

[Model(0)]
public class ActivityDirectTrainModel : ModelBase
{
	private int ServerRemindActivityId;

	private readonly Dictionary<int, ActivityDirectTrainData> ActivityDataMap = new Dictionary<int, ActivityDirectTrainData>();

	public readonly List<ActivityDirectTrainData> ActivityDataList = new List<ActivityDirectTrainData>();

	public int? ForceRemindIndex;

	public bool HasValidDirectTrainProData;

	public bool AlreadyStartView;

	private bool HasInitDataInternal;

	private static ActivityDirectTrainModel? _Instance;

	public static ActivityDirectTrainModel Instance => _Instance;

	public bool HasInitData()
	{
		return HasInitDataInternal;
	}

	public void LoadDataFromInfoProto(DirectTrainInfoResponse? proto)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		HasInitDataInternal = true;
		ActivityDataMap.Clear();
		ActivityDataList.Clear();
		HasValidDirectTrainProData = false;
		if (proto == null)
		{
			return;
		}
		RepeatedField<ActivityData> activitys = proto.Activitys;
		if (activitys == null || activitys.Count <= 0)
		{
			return;
		}
		foreach (ActivityData item in activitys)
		{
			if (ActivityController.Instance.CreateActivityData(item) is ActivityDirectTrainData activityDirectTrainData)
			{
				activityDirectTrainData.Phrase(item);
				ActivityDataMap[activityDirectTrainData.Id] = activityDirectTrainData;
				ActivityDataList.Add(activityDirectTrainData);
			}
		}
		HasValidDirectTrainProData = ActivityDataList.Count > 0;
		ActivityModel.SortActivityList(ActivityDataList);
		if (!ForceRemindIndex.HasValue || ForceRemindIndex == 0)
		{
			for (int i = 0; i < ActivityDataList.Count; i++)
			{
				ActivityDirectTrainData activityDirectTrainData2 = ActivityDataList[i];
				Nullable directTrainActivityConfById = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(activityDirectTrainData2.Id);
				if (directTrainActivityConfById.HasValue)
				{
					DirectTrainActivity value = directTrainActivityConfById.Value;
					if (value.IsForceRemind)
					{
						ForceRemindIndex = i;
						break;
					}
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, 0);
	}

	public void UpdateDataFromNotify(DirectTrainInfoUpdateNotify? proto)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<ActivityData> val = ((proto != null) ? proto.Activitys : null);
		if (val == null || val.Count <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (ActivityData item in val)
		{
			int id = item.Id;
			if (ActivityDataMap.TryGetValue(id, out ActivityDirectTrainData value))
			{
				value.Phrase(item);
			}
			else
			{
				value = ActivityController.Instance.CreateActivityData(item) as ActivityDirectTrainData;
				if (value == null)
				{
					continue;
				}
				value.Phrase(item);
				ActivityDataMap[value.Id] = value;
				ActivityDataList.Add(value);
				flag = true;
			}
			DirectTrainModel.Instance?.RefreshProSubActivityCache(id);
		}
		if (flag)
		{
			HasValidDirectTrainProData = ActivityDataList.Count > 0;
			ActivityModel.SortActivityList(ActivityDataList);
			ForceRemindIndex = null;
			for (int i = 0; i < ActivityDataList.Count; i++)
			{
				ActivityDirectTrainData activityDirectTrainData = ActivityDataList[i];
				Nullable directTrainActivityConfById = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(activityDirectTrainData.Id);
				if (directTrainActivityConfById.HasValue)
				{
					DirectTrainActivity value2 = directTrainActivityConfById.Value;
					if (value2.IsForceRemind)
					{
						ForceRemindIndex = i;
						break;
					}
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, 0);
	}

	public void SetServerRemindActivityId(int actId)
	{
		ServerRemindActivityId = actId;
	}

	public ActivityDirectTrainData? GetActivityById(int id)
	{
		if (!ActivityDataMap.TryGetValue(id, out ActivityDirectTrainData value))
		{
			return null;
		}
		return value;
	}

	public int GetDirectTrainServerRemindId()
	{
		return ServerRemindActivityId;
	}

	public int GetRecommendQuestId(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.RecommendQuestId;
	}

	public string GetRecommendQuestTipsTextId(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.RecommendQuestLabel;
	}

	public string GetSkipTipTitleTextId(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.SkipTipTitle;
	}

	public string GetSkipTipContentTextId(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.SkipTipContent;
	}

	public string GetPrefabResource(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.PrefabResource;
	}

	public int GetSkipQuestId(int actId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainActivity value = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(actId).Value;
		return value.SkipQuestId;
	}

	public static ActivityDirectTrainModel GetOrCreateInstance()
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
		_Instance = new ActivityDirectTrainModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDirectTrainModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
