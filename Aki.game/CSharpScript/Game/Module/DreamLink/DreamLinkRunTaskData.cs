using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRunTaskData
{
	public int Id;

	public EDreamLinkRunTaskState Status = EDreamLinkRunTaskState.Active;

	public int ConditionGroupId;

	public string TitleTextId = "";

	public List<TItem> RewardList = new List<TItem>();

	public long UnlockTime;

	public int MarkId;

	public int PlayTime = -1;

	public DreamLinkRunTaskData(int id)
	{
		Id = id;
	}

	public string GetLockTxt()
	{
		string result = "";
		if ((double)UnlockTime <= TimeUtil.Instance.GetServerTime())
		{
			if (ConditionGroupId != 0)
			{
				result = ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(ConditionGroupId) ?? "", (string)null);
			}
		}
		else
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("DreamLinkWorldRunLockText", (string)null);
			result = ActivityModel.Instance.GetRemainTimeText(UnlockTime, localTextNew ?? "");
		}
		return result;
	}

	public bool IsTimeLock()
	{
		return (double)UnlockTime > TimeUtil.Instance.GetServerTime();
	}

	public List<IItemGridData> GetRewardData()
	{
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem reward in RewardList)
		{
			ItemGridData item = new ItemGridData
			{
				Item = reward,
				HasClaimed = (Status == EDreamLinkRunTaskState.FinishedAndClaimed)
			};
			list.Add(item);
		}
		return list;
	}

	public void JumpDelegate()
	{
		WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, null, (bool success, int viewId) =>
		{
			if (success)
			{
				MapModel.Instance.CreateTempMapMark(MarkId);
				WorldMapController.Instance.FocalMarkItem(EMarkType.DreamLinkRun, MarkId);
			}
		});
	}

	public void ReceiveDelegate()
	{
		DreamLinkController.Instance.RunTaskRewardRequest(Id);
	}
}
