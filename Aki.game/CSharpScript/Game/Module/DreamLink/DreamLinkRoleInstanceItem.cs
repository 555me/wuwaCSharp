using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRoleInstanceItem : UiPanelBase
{
	private class EChildComponentDefine
	{
		public const int ExtendToggleSelf = 0;

		public const int SpriteEmpty = 1;

		public const int TextureRoleIcon = 2;

		public const int PanelLock = 3;

		public const int RedDotItem = 4;

		public const int PanelDone = 5;

		public const int EffectItem = 6;

		public const int SpriteNum = 7;

		public const int TextureBg = 8;

		public const int TextureLight = 9;
	}

	private RogueRoleInstData? Data;

	public Action<int> RefreshHandler = (int index) =>
	{
	};

	public int Index;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1)
			{
				DreamLinkData currentActivityData = DreamLinkController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					currentActivityData.SaveDungeonRedDotStateByInstId(Data.InstId);
					GetItem(4).SetUIActive(false);
				}
			}
		}));
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			EventSystem.Instance.Emit(EEventName.OnSelectRoleDreamDungeon, Data.InstId);
		}
		RefreshHandler(Index);
	}

	public void Refresh(RogueRoleInstData roleInstData, bool isSelect)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		Data = roleInstData;
		DreamLinkData activityData = DreamLinkController.Instance.GetCurrentActivityData();
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		extendToggle.SetToggleState((EToggleState)(isSelect ? 1 : 0), true, false, false);
		extendToggle.CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			RogueRoleInstData? data = Data;
			if (data == null || !data.IsUnlock)
			{
				Nullable config = ConfigRogueWhiteCatInstById.GetConfig(activityData.GetRoleInstDataIndex(Data.InstId) + 1, true);
				if (config.HasValue)
				{
					ConditionConfig instance2 = ConditionConfig.Instance;
					RogueWhiteCatInst value3 = config.Value;
					Nullable conditionGroupConfig = instance2.GetConditionGroupConfig(value3.ConditionGroupId);
					ConditionGroup value4 = conditionGroupConfig.Value;
					if (!StringUtils.IsBlank(value4.HintText))
					{
						ScrollingTipsController instance3 = ScrollingTipsController.Instance;
						value4 = conditionGroupConfig.Value;
						instance3.ShowTipsByTextId(value4.HintText);
					}
				}
				return false;
			}
			return true;
		}));
		if (isSelect)
		{
			EventSystem.Instance.Emit(EEventName.OnSelectRoleDreamDungeon, Data.InstId);
		}
		IDreamLinkDungeonToggleItemParams dreamLinkDungeonToggleItemParams = activityData?.GetDungeonToggleItemParams();
		Nullable dreamLinkRoleDungeonConfig = DreamLinkConfig.Instance.GetDreamLinkRoleDungeonConfig(roleInstData.InstId);
		RoleConfig instance = RoleConfig.Instance;
		DreamLinkRoleDungeon value = dreamLinkRoleDungeonConfig.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		RoleInfo value2 = roleConfig.Value;
		SetTextureByPath(value2.RoleHeadIconCircle, GetTexture(2));
		value = dreamLinkRoleDungeonConfig.Value;
		SetSpriteByPath(value.IndexTexturePath, GetSprite(7), setSize: false);
		if (dreamLinkDungeonToggleItemParams != null)
		{
			SetTextureByPath(dreamLinkDungeonToggleItemParams.TextureBgPath, GetTexture(8));
			SetTextureByPath(dreamLinkDungeonToggleItemParams.TextureLightPath, GetTexture(9));
			FColor val = FColor.FromHex(dreamLinkDungeonToggleItemParams.EffectColor);
			FLinearColor val2 = new FLinearColor(ref val);
			GetUiNiagara(6).SetNiagaraVarLinearColor("Color", val2);
		}
		UUITexture texture = GetTexture(2);
		UUISprite sprite = GetSprite(1);
		if (!roleInstData.IsUnlock)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(true);
			((UUIItem)texture).SetColor(FColor.FromHex("8F7FD999"));
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(true);
		}
		else
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(false);
			((UUIItem)texture).SetColor(FColor.FromHex("#ffffff"));
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)sprite).SetUIActive(false);
		}
		if (activityData.GetInstStage() == EDreamLinkStage.First)
		{
			UUITexture? texture2 = GetTexture(2);
			bool isFinish = roleInstData.IsFinish;
			Nullable val3 = FColor.FromHex("738ec6ff");
			((UUIItem)texture2).SetChangeColor(isFinish, ref val3);
		}
		else
		{
			UUITexture? texture3 = GetTexture(2);
			bool isFinish2 = roleInstData.IsFinish;
			Nullable val3 = FColor.FromHex("9A7F8EFF");
			((UUIItem)texture3).SetChangeColor(isFinish2, ref val3);
		}
		GetItem(3).SetUIActive(!roleInstData.IsUnlock);
		GetItem(5).SetUIActive(roleInstData.IsFinish);
		GetItem(4).SetUIActive(activityData.CheckDungeonRedDotStateByInstId(roleInstData.InstId));
	}

	public void SetToggleState(bool isSelect)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
	}
}
