using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGiveGiftAction : SolarSchoolActionBase
{
	private int RoleId;

	private bool ViewOpened;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		RoleId = ActivityActionBase.GetParamInt(parameters, "SolarSchoolRoleId", RoleId);
	}

	protected override void OnStart()
	{
		SolarSchoolFriendData friendData = SolarSchoolGamePlayModel.Instance.FriendData;
		if (RoleId <= 0 || !SolarSchoolConfig.Instance.GetRole(RoleId).HasValue || !friendData.IsRoleUnlocked(RoleId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("actionId", ActionId);
			buffer[1] = ("roleId", RoleId);
			instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 赠礼 Action 角色参数非法或角色未解锁", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
		}
		else
		{
			SolarSchoolBagGiftParam param = new SolarSchoolBagGiftParam(RoleId, OnGiftSelected, OnGiftViewClosed);
			ViewOpened = true;
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolBagView, param);
		}
	}

	private int OnGiftSelected(int itemId)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRunning())
		{
			return 0;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolFriendData friendData = instance.FriendData;
		if (friendData.IsFavorFrozen(RoleId))
		{
			string conditionHintText = SolarSchoolUtils.GetConditionHintText(friendData.GetNextLevelPreUnlockConditionId(RoleId));
			ScrollingTipsController.Instance.ShowTipsByText(conditionHintText);
			return 0;
		}
		if (friendData.GetFavor(RoleId) >= friendData.GetCurrentLevelFavorCap(RoleId))
		{
			Nullable role = SolarSchoolConfig.Instance.GetRole(RoleId);
			ScrollingTipsController instance2 = ScrollingTipsController.Instance;
			string textId = (friendData.IsFavorLevelMaxed(RoleId) ? "SolarSchool_FondnessOver2" : "SolarSchool_FondnessOver");
			object[] array = new object[1];
			object textKey;
			if (!role.HasValue)
			{
				textKey = null;
			}
			else
			{
				SolarSchoolRole valueOrDefault = role.GetValueOrDefault();
				textKey = valueOrDefault.Name;
			}
			array[0] = new TableTextArgNew((string?)textKey);
			instance2.ShowTipsByTextId(textId, array);
			return 0;
		}
		return instance.GiveGift(itemId, RoleId);
	}

	private void OnGiftViewClosed()
	{
		ViewOpened = false;
		MarkDone();
	}

	protected override void OnDelete()
	{
		CloseOpenedView();
	}

	private void CloseOpenedView()
	{
		if (ViewOpened)
		{
			ViewOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolBagView);
		}
	}
}
