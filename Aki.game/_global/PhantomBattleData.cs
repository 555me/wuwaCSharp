using System;
using System.Collections.Generic;
using Aki.Config;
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

	public List<PhantomSortStruct> GetMainPropArray()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomSortStruct> list = new List<PhantomSortStruct>();
		foreach (PhantomPropInfo item in GetPhantomMainProp())
		{
			PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
			PhantomSortStruct phantomSortStruct = new PhantomSortStruct();
			phantomSortStruct.PhantomPropId = phantomMainPropertyItemId.PropId;
			phantomSortStruct.Value = item.Value;
			phantomSortStruct.IfPercentage = phantomMainPropertyItemId.AddType == 2;
			list.Add(phantomSortStruct);
		}
		return list;
	}

	public List<PhantomSortStruct> GetSubPropArray()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomSortStruct> list = new List<PhantomSortStruct>();
		foreach (PhantomPropInfo item in GetPhantomSubProp())
		{
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item.PhantomPropId);
			PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
			PhantomSortStruct phantomSortStruct = new PhantomSortStruct();
			PropertyIndex value = propertyIndexInfo.Value;
			phantomSortStruct.PhantomPropId = value.Id;
			phantomSortStruct.Value = item.Value;
			phantomSortStruct.IfPercentage = phantomSubPropertyById.AddType == 2;
			list.Add(phantomSortStruct);
		}
		return list;
	}

	public bool GetIfHaveRecommendMainProp(int roleId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<AttrRecommendInfo> list = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(roleId, GetCost())?.GetMainAttrRecommendInfo();
		if (list != null)
		{
			foreach (PhantomPropInfo item in GetPhantomMainProp())
			{
				PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(item.PhantomPropId);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (phantomMainPropertyItemId.AddType == list[i].GetAddType() && phantomMainPropertyItemId.PropId == list[i].GetAttrId())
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
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<AttrRecommendInfo> list = VisionRecommendModel.Instance.GetRoleCostAttrRecommendInfo(roleId, GetCost())?.GetSubAttrRecommendInfo();
		if (list != null)
		{
			foreach (PhantomPropInfo item in GetPhantomSubProp())
			{
				PhantomSubProperty phantomSubPropertyById = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(item.PhantomPropId);
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					if (phantomSubPropertyById.AddType == list[i].GetAddType() && phantomSubPropertyById.PropId == list[i].GetAttrId())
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
