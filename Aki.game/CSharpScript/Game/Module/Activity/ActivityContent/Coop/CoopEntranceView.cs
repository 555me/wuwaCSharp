using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopEntranceView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopEntranceView CS_0024_003C_003E8__locals24 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				List<UniTask> list = new List<UniTask>();
				CS_0024_003C_003E8__locals24.RoleButtonList = new List<CoopEntryRoleItem>();
				CS_0024_003C_003E8__locals24.CaptionItem = new PopupCaptionItem();
				list.Add(CS_0024_003C_003E8__locals24.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(0)).GetOwner()));
				CS_0024_003C_003E8__locals24.RewardButton = new CoopRewardButton();
				CS_0024_003C_003E8__locals24.RewardButton.ClickCallback = CS_0024_003C_003E8__locals24.OnClickRewardBtn;
				list.Add(CS_0024_003C_003E8__locals24.RewardButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(11)).GetOwner()));
				if (CS_0024_003C_003E8__locals24.ActivityData.CoopRoleDataList != null)
				{
					for (int i = 5; i <= 10; i++)
					{
						CoopEntryRoleItem coopEntryRoleItem = new CoopEntryRoleItem(CS_0024_003C_003E8__locals24.ActivityData)
						{
							SelectCallback = CS_0024_003C_003E8__locals24.OnClickedRole,
							PointerEnterCallback = CS_0024_003C_003E8__locals24.OnRolePointerEnter,
							PointerExitCallback = CS_0024_003C_003E8__locals24.OnRolePointerExit
						};
						list.Add(coopEntryRoleItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals24.GetItem(i)).GetOwner()));
						CS_0024_003C_003E8__locals24.RoleButtonList.Add(coopEntryRoleItem);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_017f;
				}
				goto end_IL_000e;
				IL_017f:
				val.GetResult();
				CS_0024_003C_003E8__locals24.CaptionItem.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(420);
				});
				CS_0024_003C_003E8__locals24.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals24.CloseMe();
				});
				CS_0024_003C_003E8__locals24.CaptionItem.SetTitleLocalText("Coop_Title");
				bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
				UUIItem? item = CS_0024_003C_003E8__locals24.GetItem(1);
				if (item != null)
				{
					item.SetUIActive(flag);
				}
				UUIItem? item2 = CS_0024_003C_003E8__locals24.GetItem(2);
				if (item2 != null)
				{
					item2.SetUIActive(flag);
				}
				UUIItem? item3 = CS_0024_003C_003E8__locals24.GetItem(3);
				if (item3 != null)
				{
					item3.SetUIActive(!flag);
				}
				UUIItem? item4 = CS_0024_003C_003E8__locals24.GetItem(4);
				if (item4 != null)
				{
					item4.SetUIActive(!flag);
				}
				end_IL_000e:;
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

	private List<CoopEntryRoleItem>? RoleButtonList;

	private CoopActivityData? ActivityData;

	private PopupCaptionItem? CaptionItem;

	private CoopRewardButton? RewardButton;

	private int ValueBeforeShow;

	public CoopEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText))
		};
	}

	protected override void OnBeforeCreate()
	{
		ActivityData = OpenParam as CoopActivityData;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCoopLevelUpdate, (Action)RefreshRole);
		EventSystem.Instance.Add(EEventName.OnCoopLevelUpdate, (Action)RefreshRewardButton);
		EventSystem.Instance.Add(EEventName.OnCoopSpUpdate, (Action)RefreshRewardButton);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCoopLevelUpdate, (Action)RefreshRole);
		EventSystem.Instance.Remove(EEventName.OnCoopLevelUpdate, (Action)RefreshRewardButton);
		EventSystem.Instance.Remove(EEventName.OnCoopSpUpdate, (Action)RefreshRewardButton);
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshRole();
		RefreshRewardButton();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (GameSettingsDeviceRender.Instance.IsVulkanRHI() != 0)
		{
			ValueBeforeShow = UKismetSystemLibrary.GetConsoleVariableIntValue("r.LGUI.CreateMeshSectionOptVis");
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.LGUI.CreateMeshSectionOptVis 0", (APlayerController)null);
		}
	}

	protected override void OnBeforeHide()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.LGUI.CreateMeshSectionOptVis {ValueBeforeShow}", (APlayerController)null);
	}

	private void OnClickedRole(CoopRoleData data)
	{
		int roleIndexByRoleId = ActivityData.GetRoleIndexByRoleId(data.RoleId);
		if (roleIndexByRoleId != -1)
		{
			UiManager.Instance.OpenView(EUiViewName.CoopRoleSelectView, new CoopRoleSelectViewParams
			{
				ActivityData = ActivityData,
				Index = roleIndexByRoleId,
				Level = 0,
				LevelId = 0,
				IsOpenByUpGradeView = false
			});
		}
	}

	private void RefreshRole()
	{
		List<CoopRoleData> coopRoleDataList = ActivityData.CoopRoleDataList;
		if (coopRoleDataList == null)
		{
			return;
		}
		for (int i = 0; i < RoleButtonList.Count; i++)
		{
			CoopEntryRoleItem coopEntryRoleItem = RoleButtonList[i];
			CoopRoleData coopRoleData = ((i < coopRoleDataList.Count) ? coopRoleDataList[i] : null);
			if (coopRoleData != null)
			{
				coopEntryRoleItem.Refresh(coopRoleData, isSelected: false, i);
			}
		}
	}

	private void RefreshRewardButton()
	{
		int claimedRewardCount = ActivityData.GetClaimedRewardCount();
		RewardButton?.RefreshRewardCount(claimedRewardCount);
		RewardButton?.SetRedDotShow(ActivityData.IsHasCoopSpRewardRedDot());
	}

	private void OnClickRewardBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.CoopSpRewardView, ActivityData);
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityData?.Id)
		{
			RefreshRole();
		}
	}

	private void OnRolePointerEnter(CoopRoleData data)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(data.RoleId);
		if (!coopRoleConfigByRoleId.HasValue)
		{
			return;
		}
		UUIText text = GetText(13);
		if (text != null)
		{
			CoopRole value = coopRoleConfigByRoleId.Value;
			if (!string.IsNullOrEmpty(value.RoleName))
			{
				LguiUtil instance = LguiUtil.Instance;
				value = coopRoleConfigByRoleId.Value;
				instance.SetLocalTextNew(text, value.RoleName);
			}
		}
		int roleCurCoopLevelIdFinalZero = ActivityData.GetRoleCurCoopLevelIdFinalZero(data.RoleId);
		UUIText text2 = GetText(14);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(roleCurCoopLevelIdFinalZero > 0);
		}
		if (text2 != null && roleCurCoopLevelIdFinalZero > 0)
		{
			Nullable coopConfigById = CoopConfig.Instance.GetCoopConfigById(roleCurCoopLevelIdFinalZero);
			if (coopConfigById.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				CoopRoleLevel value2 = coopConfigById.Value;
				instance2.SetLocalTextNew(text2, value2.LevelUpText);
			}
		}
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void OnRolePointerExit()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
