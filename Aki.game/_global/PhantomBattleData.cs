using System.Collections.Generic;
using Aki.Protocol;

public class PhantomBattleData : PhantomDataBase
{
	private int UniqueId;

	public void SetData(PhantomItem phantomItemInfo)
	{
		UniqueId = phantomItemInfo.IncrId;
		PhantomLevel = phantomItemInfo.PhantomLevel;
		ItemId = phantomItemInfo.Id;
		PhantomExp = phantomItemInfo.PhantomExp;
		PhantomMainProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)phantomItemInfo.PhantomMainProp);
		PhantomSubProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)phantomItemInfo.PhantomSubProp);
		FetterGroupId = phantomItemInfo.FetterGroupId;
		FuncValue = phantomItemInfo.FuncValue;
		SetSkinId(phantomItemInfo.SkinId);
		SetIncId(UniqueId);
		UnAckSubProp = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)phantomItemInfo.UnAckSubProp);
		LockSubPropIndices = new List<int>((IEnumerable<int>)phantomItemInfo.LockPropIndex);
	}

	public virtual int GetUniqueId()
	{
		return UniqueId;
	}

	public bool GetIfHaveRecommendMainProp(int roleId)
	{
		List<AttrRecommendInfo> list = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(roleId, GetCost())?.GetMainAttrRecommendInfo();
		if (list != null)
		{
			foreach (PhantomSortStruct item in GetMainPropArray())
			{
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (item.AddType == list[i].GetAddType() && item.PhantomPropId == list[i].GetAttrId())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool GetIfHaveRecommendSubProp(int roleId)
	{
		List<AttrRecommendInfo> list = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(roleId, GetCost())?.GetSubAttrRecommendInfo();
		if (list != null)
		{
			foreach (PhantomSortStruct item in GetSubPropArray())
			{
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (item.AddType == list[i].GetAddType() && item.PhantomPropId == list[i].GetAttrId())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override bool IsBreach()
	{
		return PhantomSubProp.Count > 0;
	}
}
