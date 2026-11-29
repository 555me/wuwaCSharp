using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleFavorLockComponent : RoleFavorViewComponentBase
{
	private GenericLayout<RoleFavorLockItem, RoleFavorLockItemData>? GenericLayout;

	private List<RoleFavorLockItemData> RoleFavorLockItemData = new List<RoleFavorLockItemData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<RoleFavorLockItem> gridProxyCreateFunction = CreateLockItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		GenericLayout = new GenericLayout<RoleFavorLockItem, RoleFavorLockItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		ClearGenericLayout();
		RoleFavorLockItemData = new List<RoleFavorLockItemData>();
	}

	protected override void OnSetData(RoleFavorContentDataBase contentData)
	{
		RoleFavorLockItemData = new List<RoleFavorLockItemData>();
	}

	protected override void OnRefreshView()
	{
		SetTitleText();
		SetTipsText();
		SetConditionDesc();
	}

	private void ClearGenericLayout()
	{
		if (GenericLayout != null)
		{
			GenericLayout.ClearChildren();
			GenericLayout = null;
		}
	}

	private void SetConditionDesc()
	{
		RoleFavorLockItemData = GetRoleFavorLockItemData();
		GenericLayout?.RefreshByData(RoleFavorLockItemData);
	}

	private RoleFavorLockItem CreateLockItem()
	{
		return new RoleFavorLockItem();
	}

	private void SetTitleText()
	{
		string titleTableId = GetTitleTableId();
		LguiUtil.Instance.SetLocalText(GetText(2), titleTableId);
	}

	private void SetTipsText()
	{
		UUIItem item = GetItem(4);
		UUIItem item2 = GetItem(3);
		if (ContentData != null && ContentData.FavorContentType == EFavorContentType.Action && ContentData is RoleFavorActionContentData { FavorActionParamType: EFavorActionType.IdleAction })
		{
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalText(GetText(1), "FavorUnlockNewIdleAction");
		}
		else
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	private string GetTitleTableId()
	{
		string result = "";
		if (ContentData == null)
		{
			return result;
		}
		switch (ContentData.FavorContentType)
		{
		case EFavorContentType.Action:
			result = "FavorUnlockActionCondition";
			break;
		case EFavorContentType.ExperienceFile:
		case EFavorContentType.ExperienceStory:
			result = "FavorUnlockkStoryCondition";
			break;
		case EFavorContentType.PreciousItem:
			result = "FavorUnlockPreciousItemCondition";
			break;
		case EFavorContentType.Voice:
			result = "FavorUnlockVoiceCondition";
			break;
		}
		return result;
	}

	private List<RoleFavorLockItemData> GetRoleFavorLockItemData()
	{
		List<RoleFavorLockItemData> result = new List<RoleFavorLockItemData>();
		if (ContentData == null)
		{
			return result;
		}
		int configId = ContentData.ConfigId;
		int configConGroupId = ContentData.ConfigConGroupId;
		return GetRoleFavorLockItemDataByConfig(configId, configConGroupId);
	}

	private List<RoleFavorLockItemData> GetRoleFavorLockItemDataByConfig(int id, int condGroupId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		List<RoleFavorLockItemData> list = new List<RoleFavorLockItemData>();
		if (ContentData == null)
		{
			return list;
		}
		int roleId = ContentData.RoleId;
		EFavorContentType favorContentType = ContentData.FavorContentType;
		Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(condGroupId);
		if (!conditionGroupConfig.HasValue)
		{
			return list;
		}
		ConditionGroup value = conditionGroupConfig.Value;
		int[] groupIdArray = value.GetGroupIdArray();
		int num = groupIdArray.Length;
		for (int i = 0; i < num; i++)
		{
			int conditionId = groupIdArray[i];
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			bool flag = false;
			flag = ((favorContentType != EFavorContentType.Action) ? RoleFavorConditionModel.Instance.IsConditionFinish(roleId, favorContentType, id, conditionId) : MotionModel.Instance.IsCondtionFinish(roleId, id, conditionId));
			Condition value2 = conditionConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Description, (string)null);
			list.Add(new RoleFavorLockItemData(!flag, localTextNew ?? ""));
		}
		return list;
	}
}
