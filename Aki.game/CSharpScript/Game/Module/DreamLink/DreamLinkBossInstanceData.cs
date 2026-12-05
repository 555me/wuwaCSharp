using Aki.Config;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkBossInstanceData
{
	public int TypeId;

	public int InstId;

	public int ConditionGroupId;

	public int Score;

	public bool IsUnlock;

	public long UnlockTime;

	public bool IsFinished;

	private int[] EnterBossRoleIdList = new int[3];

	public DreamLinkBossInstanceData(int typeId, int instId, int conditionGroupId)
	{
		TypeId = typeId;
		InstId = instId;
		ConditionGroupId = conditionGroupId;
	}

	public string GetUnlockText()
	{
		string result = "";
		if ((double)UnlockTime <= TimeUtil.Instance.GetServerTime())
		{
			if (ConditionGroupId != 0)
			{
				result = ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(ConditionGroupId) ?? "", (string)null) ?? "";
			}
		}
		else
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("DaMaoUnLockTime", (string)null);
			result = ActivityModel.Instance.GetRemainTimeText(UnlockTime, localTextNew ?? "");
		}
		return result;
	}

	public bool GetTickState()
	{
		if (IsUnlock)
		{
			return false;
		}
		if ((double)UnlockTime <= TimeUtil.Instance.GetServerTime())
		{
			return false;
		}
		return true;
	}

	public void SetBossRoleIdByIndex(int index, int roleId)
	{
		EnterBossRoleIdList[index] = roleId;
	}

	public int GetBossRoleIdByIndex(int index)
	{
		return EnterBossRoleIdList[index];
	}

	public int[] GetBossRoleIdList()
	{
		return EnterBossRoleIdList;
	}
}
