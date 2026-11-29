using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleFavorHintView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private List<RoleFavorHintData> RoleFavorHintDataList = new List<RoleFavorHintData>();

	private GenericLayoutNew<RoleFavorHintItem>? VerticalLayout;

	private int FinishSequenceItemCount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout))
		};
	}

	protected override void OnStart()
	{
		RoleFavorHintDataList = (OpenParam as List<RoleFavorHintData>) ?? new List<RoleFavorHintData>();
		RoleFavorHintDataList = CombineData(RoleFavorHintDataList);
		VerticalLayout = new GenericLayoutNew<RoleFavorHintItem>((UUILayoutBase)(object)GetVerticalLayout(1), FavorExpItemFactory.InitFavorExpItem);
		VerticalLayout.RebuildLayoutByDataNew(RoleFavorHintDataList);
		FinishSequenceItemCount = RoleFavorHintDataList.Count;
		foreach (KeyValuePair<object, RoleFavorHintItem> item in VerticalLayout.GetLayoutItemMap())
		{
			item.Value.SetSequenceFinishCallBack(OnSequenceFinishCallBack);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<RoleFavorHintData>>(EEventName.UpdateRoleFavorHintView, UpdateRoleFavorHintView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateRoleFavorHintView, (Delegate)new Action<IReadOnlyList<RoleFavorHintData>>(UpdateRoleFavorHintView));
	}

	private void UpdateRoleFavorHintView(IReadOnlyList<RoleFavorHintData> roleFavorHintData)
	{
		List<RoleFavorHintData> list = new List<RoleFavorHintData>(roleFavorHintData.Count);
		for (int i = 0; i < roleFavorHintData.Count; i++)
		{
			list.Add(roleFavorHintData[i]);
		}
		List<RoleFavorHintData> list2 = CombineData(list);
		int count = list2.Count;
		for (int j = 0; j < count; j++)
		{
			RoleFavorHintData item = list2[j];
			RoleFavorHintDataList.Add(item);
		}
		VerticalLayout.ClearChildren();
		VerticalLayout.RebuildLayoutByDataNew(RoleFavorHintDataList);
		FinishSequenceItemCount = RoleFavorHintDataList.Count;
		foreach (KeyValuePair<object, RoleFavorHintItem> item2 in VerticalLayout.GetLayoutItemMap())
		{
			item2.Value.SetSequenceFinishCallBack(OnSequenceFinishCallBack);
		}
	}

	private List<RoleFavorHintData> CombineData(List<RoleFavorHintData> roleFavorHintData)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (FormationModel.Instance.CurrentFormationData == null)
		{
			return roleFavorHintData;
		}
		List<int> roleIdList = FormationModel.Instance.CurrentFormationData.RoleIdList;
		if (roleIdList == null || roleIdList.Count == 0)
		{
			return roleFavorHintData;
		}
		int count = roleIdList.Count;
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		bool flag = true;
		RoleFavorHintData roleFavorHintData2 = null;
		for (int i = 0; i < count; i++)
		{
			int num2 = roleIdList[i];
			int count2 = roleFavorHintData.Count;
			bool flag2 = false;
			for (int j = 0; j < count2; j++)
			{
				RoleFavorHintData roleFavorHintData3 = roleFavorHintData[j];
				RoleInfo value = roleFavorHintData3.RoleConfig.Value;
				if (value.Id == num2)
				{
					if (num == 0)
					{
						num = roleFavorHintData3.Exp;
						flag2 = true;
						roleFavorHintData2 = roleFavorHintData3;
					}
					else
					{
						flag2 = roleFavorHintData3.Exp == num;
					}
					hashSet.Add(j);
					break;
				}
			}
			if (!flag2)
			{
				flag = false;
			}
		}
		if (flag && roleFavorHintData2 != null)
		{
			int count3 = roleFavorHintData.Count;
			List<RoleFavorHintData> list = new List<RoleFavorHintData>();
			list.Add(roleFavorHintData2);
			for (int k = 0; k < count3; k++)
			{
				if (!hashSet.Contains(k))
				{
					RoleFavorHintData item = roleFavorHintData[k];
					list.Add(item);
				}
			}
			return list;
		}
		return roleFavorHintData;
	}

	protected override void OnBeforeDestroy()
	{
		RoleFavorHintDataList.Clear();
		if (VerticalLayout != null)
		{
			VerticalLayout.ClearChildren();
			VerticalLayout = null;
		}
		FinishSequenceItemCount = 0;
	}

	private void OnSequenceFinishCallBack()
	{
		FinishSequenceItemCount--;
		if (FinishSequenceItemCount == 0)
		{
			UiManager.Instance.CloseView(EUiViewName.RoleFavorHintView);
		}
	}
}
