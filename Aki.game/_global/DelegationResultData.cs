using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class DelegationResultData
{
	public bool IsTriggerEvent;

	public int TriggerEventRoleId;

	private int EvaluationLevelInternal;

	public int Gold;

	public int BaseGold;

	public int CostGold;

	public int OriginGold;

	public int Wish;

	public int BaseWish;

	public int Ratio;

	public bool IsInvestSuccess;

	public bool IsBest;

	private readonly Dictionary<int, IRoleResultData> RoleResultDataMap = new Dictionary<int, IRoleResultData>();

	private readonly List<int> RoleInvestDataList = new List<int>();

	private List<int> RoleIdList = new List<int>();

	private List<CharacterData> ResultCharacterList = new List<CharacterData>();

	public int LastPopularity;

	public readonly int EntrustId;

	public int EvaluationLevel => EvaluationLevelInternal;

	public DelegationResultData(int entrustId)
	{
		EntrustId = entrustId;
	}

	public void SetRoleResultData(IReadOnlyList<RoleGood> resultList, IReadOnlyList<RoleProperSettle> dataList)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dataList.Count; i++)
		{
			RoleProperSettle val = dataList[i];
			List<int> list = new List<int>();
			list.Add(val.PropertyA);
			list.Add(val.PropertyB);
			list.Add(val.PropertyC);
			RoleResultData value = new RoleResultData
			{
				SuccessResult = (RoleSettleResult)1,
				CharacterValueList = list
			};
			RoleResultDataMap[val.RoleId] = value;
		}
		for (int j = 0; j < resultList.Count; j++)
		{
			RoleGood val2 = resultList[j];
			RoleResultDataMap[val2.RoleId].SuccessResult = val2.Result;
		}
	}

	public void SaveInvestProperData(IReadOnlyList<RoleProperSettle> dataList)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			RoleProperSettle val = dataList[i];
			num += val.PropertyA;
			num2 += val.PropertyB;
			num3 += val.PropertyC;
		}
		RoleInvestDataList.Add(num);
		RoleInvestDataList.Add(num2);
		RoleInvestDataList.Add(num3);
	}

	public void UseInvestProperData()
	{
		ResultCharacterList[0].SetCurrentValue(RoleInvestDataList[0]);
		ResultCharacterList[1].SetCurrentValue(RoleInvestDataList[1]);
		ResultCharacterList[2].SetCurrentValue(RoleInvestDataList[2]);
	}

	public void SetRoleIdList(List<int> roleIdList)
	{
		RoleIdList = roleIdList;
	}

	public List<int> GetRoleIdList()
	{
		return RoleIdList;
	}

	public IRoleResultData GetRoleResultDataById(int roleId)
	{
		return RoleResultDataMap[roleId];
	}

	public void SetResultCharacterList(List<CharacterData> dataList)
	{
		ResultCharacterList = dataList;
	}

	public List<CharacterData> GetResultCharacterList()
	{
		return ResultCharacterList;
	}

	public void SetEvaluationLevel(int level)
	{
		if (EvaluationLevelInternal <= level)
		{
			EvaluationLevelInternal = level;
		}
	}

	public string GetRoleDialog()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		EntrustFinishDialog valueOrDefault = ConfigEntrustFinishDialogByEntrustIdAndLevel.GetConfig(EntrustId, EvaluationLevelInternal, true).GetValueOrDefault();
		int num = MoonChasingModel.Instance.GetPopularityValue() - LastPopularity;
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		if (num > 0)
		{
			if (!flag)
			{
				return valueOrDefault.UpDialogGirl;
			}
			return valueOrDefault.UpDialog;
		}
		if (!flag)
		{
			return valueOrDefault.UnchangedDialogGirl;
		}
		return valueOrDefault.UnchangedDialog;
	}
}
