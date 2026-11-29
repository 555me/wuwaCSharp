using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevDetailItem : GridProxyAbstract<IRoleDevDetailItemData>
{
	private enum EComponent
	{
		TxtTitle,
		TxtMatLimit,
		HorizontalLayoutContent,
		ItemBaseB,
		ItemBtnConfirm,
		ItemPanelNotObtained,
		ItemFinishTag,
		TextNoMaterial
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevDetailItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevDetailItem roleDevDetailItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					roleDevDetailItem.ButtonConfirm = new ButtonItem(roleDevDetailItem.GetItem(4));
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private GenericLayout<RoleDevDetailSubItemList, IMaterialItemData>? ItemGroupHorizontalLayout;

	private IRoleDevDetailItemData? Data;

	private ButtonItem? ButtonConfirm;

	private bool IsMaterialProspective;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ItemGroupHorizontalLayout = new GenericLayout<RoleDevDetailSubItemList, IMaterialItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), InitItemGroupItem);
	}

	public override void Refresh(IRoleDevDetailItemData data, bool isSelected, int gridIndex)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Title);
		List<IMaterialItemData> list = new List<IMaterialItemData>();
		foreach (IItemMaterial item3 in data.ItemGroup)
		{
			list.Add(RoleDevDetailSubItemList.CreateMaterialData(item3.ItemId, item3.RequiredCount));
		}
		ItemGroupHorizontalLayout?.RefreshByData(list);
		bool flag = true;
		foreach (IMaterialItemData item4 in list)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(item4.ItemId);
			if (item4.RequiredCount > itemCountByConfigId)
			{
				flag = false;
				break;
			}
		}
		IsMaterialProspective = false;
		foreach (IItemMaterial item5 in data.ItemGroup)
		{
			int itemId = item5.ItemId;
			Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
			int? num;
			if (!roleDevStaticConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				num = valueOrDefault.UnknownItemId;
			}
			if (itemId == num)
			{
				IsMaterialProspective = true;
				break;
			}
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag && !IsMaterialProspective);
		}
		ButtonConfirm.GetRootItem().SetUIActive(!IsMaterialProspective);
		ButtonConfirm.SetLocalTextNew(IsMaterialProspective ? "RoleProject_Access_None" : "RoleProject_Button03");
		ButtonConfirm?.SetFunction(OnBtnTrack);
		ButtonConfirm?.SetEnableClick(OnCanExecuteBtnTrack());
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(IsMaterialProspective);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "RoleProject_Access_None");
		RefreshTextMatLimit(data);
	}

	private void RefreshTextMatLimit(IRoleDevDetailItemData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		RoleDevConfig instance = RoleDevConfig.Instance;
		if (instance == null)
		{
			return;
		}
		Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
		int? num;
		if (!roleDevStaticConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
			num = valueOrDefault.UnknownItemId;
		}
		int? num2 = num;
		bool flag = false;
		foreach (IItemMaterial item in data.ItemGroup)
		{
			if (item.ItemId == num2)
			{
				continue;
			}
			Nullable itemJumpGroupConfig = instance.GetItemJumpGroupConfig(item.ItemId);
			if (itemJumpGroupConfig.HasValue)
			{
				RoleDevItemJumpGroup valueOrDefault2 = itemJumpGroupConfig.GetValueOrDefault();
				if (valueOrDefault2.ItemType == 5)
				{
					flag = true;
					break;
				}
			}
		}
		UUIText text = GetText(1);
		if (flag)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			int num3 = 1;
			ExchangeShared value = ExchangeRewardConfig.Instance.GetExchangeShareConfig(num3).Value;
			int exchangeRewardShareCount = ExchangeRewardModel.Instance.GetExchangeRewardShareCount(num3);
			int maxCount = value.MaxCount;
			int value2 = maxCount - exchangeRewardShareCount;
			LguiUtil.Instance.SetLocalText(text, "ReceivedCount", new _003C_003Ez__ReadOnlySingleElementList<object>($"{value2}/{maxCount}"));
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private bool OnCanExecuteBtnTrack()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (Data?.ItemGroup != null)
		{
			Nullable roleDevStaticConfig = RoleDevConfig.Instance.GetRoleDevStaticConfig();
			int? num;
			if (!roleDevStaticConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				num = valueOrDefault.UnknownItemId;
			}
			int? num2 = num;
			foreach (IItemMaterial item in Data.ItemGroup)
			{
				if (item.ItemId == num2)
				{
					return false;
				}
			}
		}
		return true;
	}

	private RoleDevDetailSubItemList InitItemGroupItem()
	{
		return new RoleDevDetailSubItemList();
	}

	public void OnBtnTrack(int _)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int num = Data?.ItemGroup[0].ItemId ?? 0;
		Nullable val = RoleDevConfig.Instance?.GetItemJumpGroupConfig(num);
		int num2;
		RoleDevItemJumpGroup valueOrDefault;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			num2 = valueOrDefault.SpecialJumpGroup;
		}
		int num3 = num2;
		if (num3 > 0 && AdventureGuideModel.Instance.GetIsDetectionPreOpenByPreOpenId(num3))
		{
			HandlePreOpenDetection(num3);
			return;
		}
		ERoleDevSubPageButton eRoleDevSubPageButton = Data?.ButtonType ?? ERoleDevSubPageButton.None;
		RoleDevController.Instance.LogRoleDevSubPageClick(Data?.RoleId ?? 0, Data?.MainPage ?? ERoleDevMainPage.None, eRoleDevSubPageButton);
		if (eRoleDevSubPageButton != ERoleDevSubPageButton.SkillWeaponMaterialGo || !TryWeaponSkillTrack(num))
		{
			object jumpIdList;
			if (!val.HasValue)
			{
				jumpIdList = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				jumpIdList = valueOrDefault.JumpGroup();
			}
			int? firstUnlockedTeleportId = RoleDevUtils.GetFirstUnlockedTeleportId((int[])jumpIdList);
			if (firstUnlockedTeleportId.HasValue)
			{
				HandleSkipTaskJump(firstUnlockedTeleportId.Value);
			}
		}
	}

	private bool TryWeaponSkillTrack(int jumpGroupId)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoleDevConfig.Instance?.GetItemJumpGroupConfig(jumpGroupId);
		if (!val.HasValue)
		{
			return false;
		}
		int? num = Data?.RoleId;
		Nullable val2 = RoleDevConfig.Instance?.GetRoleDevProjectConfig(num.Value);
		if (val2.HasValue)
		{
			RoleDevProject value = val2.Value;
			if (value.SkillItemJumpType() != null)
			{
				RoleDevItemJumpGroup value2 = val.Value;
				int[] array = value2.JumpGroup();
				value = val2.Value;
				IntArray[] array2 = value.SkillItemJumpType();
				for (int i = 0; i < array2.Length; i++)
				{
					IntArray val3 = array2[i];
					if (val3.ArrayIntLength < 2)
					{
						continue;
					}
					int num2 = val3.ArrayInt(0);
					value2 = val.Value;
					if (num2 != value2.ItemType)
					{
						continue;
					}
					int num3 = val3.ArrayInt(1);
					if (num3 >= 0 && num3 < array.Length)
					{
						int num4 = array[num3];
						if (num4 != 0 && RoleDevUtils.CheckAccessPathUnlocked(num4))
						{
							HandleSkipTaskJump(num4);
							return true;
						}
					}
				}
				return false;
			}
		}
		return false;
	}

	private void HandleSkipTaskJump(int skipTaskId)
	{
		SkipTaskManager.RunByConfigId(skipTaskId, Data?.ItemGroup[0].ItemId ?? 0);
	}

	private void HandlePreOpenDetection(int specialJumpId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineModel.Instance.GetIsTeamModel())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
			return;
		}
		Nullable preOpenDetectionConfById = AdventureGuideConfig.Instance.GetPreOpenDetectionConfById(specialJumpId);
		if (!preOpenDetectionConfById.HasValue)
		{
			return;
		}
		PreOpenDetection value = preOpenDetectionConfById.Value;
		if (value.Spoiler)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreOpenSpoilConfirmBoxFromRoleDev);
			Action value2 = () =>
			{
				AdventureGuideController.Instance.HandlePreOpenDetectionByPreOpenId(specialJumpId);
			};
			confirmBoxDataNew.FunctionMap.Add(2, value2);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			AdventureGuideController.Instance.HandlePreOpenDetectionByPreOpenId(specialJumpId);
		}
	}
}
