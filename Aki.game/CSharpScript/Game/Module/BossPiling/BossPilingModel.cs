using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BossPiling;

[Model(0)]
public class BossPilingModel : ModelBase
{
	protected BossPilingActivityData? ActivityData;

	protected Dictionary<int, (int, bool)> InstLevelInfo = new Dictionary<int, (int, bool)>();

	public List<int> InstKeyBuffList = new List<int>();

	public int InstBuffAcquireCount;

	private static BossPilingModel? _Instance;

	public static BossPilingModel Instance => _Instance;

	public BossPilingActivityData GetActivityData()
	{
		if (ActivityData == null)
		{
			ActivityData = BossPilingController.Instance.GetActivityData();
		}
		return ActivityData;
	}

	public Dictionary<int, List<BossPilingBuffCountInfo>> GetBuffList(int levelId, bool inGame)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<BossPilingBuffCountInfo>> dictionary = new Dictionary<int, List<BossPilingBuffCountInfo>>();
		if (!inGame)
		{
			Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(levelId);
			BossPilingLevels value = levelInfo.Value;
			if (value.RareBuffGroup().Length != 0)
			{
				List<BossPilingBuffCountInfo> list = new List<BossPilingBuffCountInfo>();
				value = levelInfo.Value;
				foreach (int item4 in value.RareBuffGroupIter())
				{
					BossPilingBuffCountInfo item = new BossPilingBuffCountInfo
					{
						BuffId = item4,
						Count = 1
					};
					list.Add(item);
				}
				dictionary[5] = list;
			}
			value = levelInfo.Value;
			if (value.BuffGroup().Length != 0)
			{
				List<BossPilingBuffCountInfo> list2 = new List<BossPilingBuffCountInfo>();
				value = levelInfo.Value;
				foreach (int item5 in value.BuffGroupIter())
				{
					BossPilingBuffCountInfo item2 = new BossPilingBuffCountInfo
					{
						BuffId = item5,
						Count = 1
					};
					list2.Add(item2);
				}
				dictionary[4] = list2;
			}
		}
		else
		{
			Dictionary<int, int> dungeonBuff = GetActivityData().GetDungeonBuff();
			List<BossPilingBuffCountInfo> list3 = new List<BossPilingBuffCountInfo>();
			List<BossPilingBuffCountInfo> list4 = new List<BossPilingBuffCountInfo>();
			foreach (var (num3, count) in dungeonBuff)
			{
				BossPilingBuff value2 = BossPilingConfig.Instance.GetBuffInfo(num3).Value;
				int quality = value2.Quality;
				BossPilingBuffCountInfo item3 = new BossPilingBuffCountInfo
				{
					BuffId = num3,
					Count = count
				};
				if (quality < 5)
				{
					list4.Add(item3);
				}
				else
				{
					list3.Add(item3);
				}
			}
			if (list3.Count > 0)
			{
				dictionary[5] = list3;
			}
			if (list4.Count > 0)
			{
				dictionary[4] = list4;
			}
		}
		return dictionary;
	}

	public bool CheckIsBossPiling()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num;
		if (!instanceDungeon.HasValue)
		{
			num = -1;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.InstSubType;
		}
		return num == 55;
	}

	public (int, bool) GetLevelIdAndHalfByInstId(int instId)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (InstLevelInfo.Count == 0)
		{
			foreach (BossPilingLevelInfo item in ActivityData.GetAllLevelInfo())
			{
				Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(item.Id);
				int num = 0;
				while (true)
				{
					int num2 = num;
					BossPilingLevels value = levelInfo.Value;
					if (num2 >= value.InstIds().Length)
					{
						break;
					}
					Dictionary<int, (int, bool)> instLevelInfo = InstLevelInfo;
					value = levelInfo.Value;
					instLevelInfo[value.InstIds()[num]] = (item.Id, num == 0);
					num++;
				}
			}
		}
		return InstLevelInfo[instId];
	}

	public void CloseActivityView(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(BossPilingController.Instance.ActivityId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = ConfirmCallback;
			confirmBoxDataNew.FunctionMap[0] = ConfirmCallback;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void ConfirmCallback()
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (CheckIsBossPiling())
			{
				InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
			}
			else
			{
				UiManager.Instance.ResetToBattleView();
			}
		}
	}

	public static BossPilingModel GetOrCreateInstance()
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
		_Instance = new BossPilingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossPilingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
