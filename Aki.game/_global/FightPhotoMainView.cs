using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FightPhotoMainView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponents
	{
		ItemCaption,
		TextureRole,
		TextName,
		TextureLastRoleAni,
		TextLastNameAni,
		ItemDrag,
		ItemLevelGroupContent,
		ItemLevelGroup,
		BtnReward,
		TextLevelGName,
		ItemLockPanel,
		ItemUnlockPanel,
		LayoutLevel,
		ItemContent,
		TextTargetRole,
		LayoutTaskTarget,
		ItemTaskTarget,
		LayoutRole,
		ItemRole,
		BtnGoto,
		ItemRedPoint,
		TextReward,
		ArtTextReward1,
		ArtTextReward2,
		ArtTextReward3,
		ArtTextReward4,
		ItemLockTip,
		TextLock,
		TextureLastRole
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FightPhotoMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FightPhotoMainView fightPhotoMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fightPhotoMainView.ActivityData = fightPhotoMainView.OpenParam as FightPhotoActivityData;
					List<UniTask> list = new List<UniTask>();
					UUIItem item = fightPhotoMainView.GetItem(0);
					fightPhotoMainView.CaptionItem = new PopupCaptionItem();
					list.Add(fightPhotoMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					fightPhotoMainView.CaptionItem.SetTitle(fightPhotoMainView.ActivityData.GetTitle());
					fightPhotoMainView.CaptionItem.SetCloseCallBack(fightPhotoMainView.OnCloseBtnClick);
					fightPhotoMainView.PanelLock = new FunctionalPanelConditionLock();
					list.Add(fightPhotoMainView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)fightPhotoMainView.GetItem(26)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private const int TEAM_MAX_NUMBER = 3;

	private FightPhotoActivityData? ActivityData;

	private FightPhotoLevelGroupData? CurrentLevelGroupData;

	private FightPhotoLevelData? CurrentLevelData;

	private List<int> CurrentRoleList = new List<int>();

	private bool IsCurrentLevelGroupUnlock;

	private bool IsQuickRoleSelectViewOpen;

	private int SelectedIndex = -1;

	private PopupCaptionItem? CaptionItem;

	private FunctionalPanelConditionLock? PanelLock;

	private NoCircleAttachView<FightPhotoLevelGroupData, FightPhotoLevelGroupItem>? NoCircleAttachView;

	private GenericLayout<FightPhotoLevelItem, FightPhotoLevelData>? LevelLayout;

	private GenericLayout<FightPhotoTaskTargetItem, string>? TaskTargetLayout;

	private GenericLayout<FightPhotoRoleItem, int>? RoleLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIHorizontalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIVerticalLayout)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIHorizontalLayout)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(UUIArtText)),
			(23, typeof(UUIArtText)),
			(24, typeof(UUIArtText)),
			(25, typeof(UUIArtText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIText)),
			(28, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(19, new Action(OnGotoBtnClick)),
			(8, new Action(OnRewardBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(6);
		NoCircleAttachView = new NoCircleAttachView<FightPhotoLevelGroupData, FightPhotoLevelGroupItem>(((UActorComponent)item).GetOwner());
		NoCircleAttachView.SetIfNeedFakeItem(state: true);
		NoCircleAttachView.CreateItems(((UActorComponent)GetItem(7)).GetOwner(), 0f, CreateNoCircleAttachItem, EAttachDirection.Vertical);
		NoCircleAttachView?.SetControllerItem(item2);
		GetItem(7).SetUIActive(false);
		LevelLayout = new GenericLayout<FightPhotoLevelItem, FightPhotoLevelData>((UUILayoutBase)(object)GetHorizontalLayout(12), CreateLevelItem);
		TaskTargetLayout = new GenericLayout<FightPhotoTaskTargetItem, string>((UUILayoutBase)(object)GetVerticalLayout(15), CreateTaskTargetItem);
		RoleLayout = new GenericLayout<FightPhotoRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(17), CreateRoleItem);
		List<FightPhotoLevelGroupData> levelGroupDataList = ActivityData.GetLevelGroupDataList();
		int selectLevelGroupDataIndex = ActivityData.GetSelectLevelGroupDataIndex();
		NoCircleAttachView.ReloadView(levelGroupDataList.Count, levelGroupDataList.ToArray(), selectLevelGroupDataIndex);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshFightPhotoLevelRedDot, (Action)OnRefreshFightPhotoLevelRedDot);
	}

	protected override void OnBeforeShow()
	{
		SplashScreenController.Instance.FinishCurTask();
		ActivityData.IsNeedShowFightPhotoMainView = false;
		int finishedTaskNum = ActivityData.GetFinishedTaskNum();
		int totalTaskNum = ActivityData.GetTotalTaskNum();
		UUIText? text = GetText(21);
		if (text != null)
		{
			text.SetText($"{finishedTaskNum}/{totalTaskNum}", true);
		}
		int num = finishedTaskNum / 10;
		UUIArtText? artText = GetArtText(22);
		if (artText != null)
		{
			artText.SetText(num.ToString());
		}
		int num2 = finishedTaskNum % 10;
		UUIArtText? artText2 = GetArtText(23);
		if (artText2 != null)
		{
			artText2.SetText(num2.ToString());
		}
		int num3 = totalTaskNum / 10;
		UUIArtText? artText3 = GetArtText(24);
		if (artText3 != null)
		{
			artText3.SetText(num3.ToString());
		}
		int num4 = totalTaskNum % 10;
		UUIArtText? artText4 = GetArtText(25);
		if (artText4 != null)
		{
			artText4.SetText(num4.ToString());
		}
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(ActivityData.IsTaskHasRedDot());
		}
	}

	protected override void OnAfterShow()
	{
		if (ActivityData.IsNeedShowTip)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("FightPhotoUnlockNewLevel");
			ActivityData.IsNeedShowTip = false;
		}
	}

	protected override void OnTick(float delta)
	{
		if (CurrentLevelGroupData == null)
		{
			return;
		}
		if (CurrentLevelGroupData.IsUnLock)
		{
			if (!IsCurrentLevelGroupUnlock)
			{
				RefreshView(CurrentLevelGroupData);
			}
			return;
		}
		string text = ConfigMultiTextLang.GetLocalTextNew("FightPhotoUnlockTime", (string)null) ?? "{0}后解锁";
		string text2 = ActivityModel.Instance.GetRemainTimeText(CurrentLevelGroupData.UnlockTime, text) ?? "";
		UUIText? text3 = GetText(27);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	private void RefreshView(FightPhotoLevelGroupData data)
	{
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnLock);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsUnLock);
		}
		UUIText? text = GetText(9);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(data.IsUnLock);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.TargetRoleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), data.TargetRoleName);
		if (CurrentLevelGroupData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), CurrentLevelGroupData.TargetRoleName);
		}
		CurrentLevelGroupData = data;
		IsCurrentLevelGroupUnlock = data.IsUnLock;
		LevelLayout.DeselectCurrentGridProxy();
		LevelLayout.RefreshByData(data.LevelDataList, () =>
		{
			int currentLevelId = ActivityData.GetCurrentLevelId();
			FightPhotoLevelData fightPhotoLevelData = data.FirstUnFinishedLevelData;
			if (currentLevelId != 0)
			{
				ActivityData.SetCurrentLevelId(0);
				fightPhotoLevelData = ActivityData.GetLevelData(currentLevelId);
			}
			LevelLayout.SelectGridProxyByKey(fightPhotoLevelData);
			InstanceDungeonEntranceModel.Instance.SelectInstanceId = fightPhotoLevelData.InstanceId;
			RefreshRightPanel(fightPhotoLevelData);
		});
	}

	private void RefreshRightPanel(FightPhotoLevelData levelData)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentLevelData != null)
		{
			SetTextureByPath(CurrentLevelData.RoleBigTexture, GetTexture(28));
			SetTextureByPath(CurrentLevelData.RoleBigTexture, GetTexture(3));
		}
		CurrentLevelData = levelData;
		SetTextureByPath(levelData.RoleBigTexture, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(9), levelData.Name);
		TaskTargetLayout.RefreshByData(levelData.TaskTargetText, () =>
		{
			foreach (FightPhotoTaskTargetItem layoutItem in TaskTargetLayout.GetLayoutItemList())
			{
				layoutItem.SetIsFinished(CurrentLevelData.IsFinished);
			}
		});
		CurrentRoleList = levelData.GetRoleIdListIncludeZero();
		RoleLayout.RefreshByData(CurrentRoleList);
		UUIButtonComponent? button = GetButton(19);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(levelData.IsUnLock);
			}
		}
		PanelLock?.SetUiActive(levelData.LevelGroupData.IsUnLock && !levelData.IsUnLock);
		if (!levelData.IsUnLock)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(levelData.PreLevelName, (string)null);
			PanelLock?.SetTextByTextId("PrefabTextItem_28127837_Text", localTextNew);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshFightPhotoLevelRedDot, (Action)OnRefreshFightPhotoLevelRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = 0;
	}

	private FightPhotoLevelGroupItem CreateNoCircleAttachItem(AActor actor, int index, int showNum)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		FightPhotoLevelGroupItem fightPhotoLevelGroupItem = new FightPhotoLevelGroupItem(actor);
		UniTaskExtensions.Forget(fightPhotoLevelGroupItem.CreateByActorAsync(actor));
		fightPhotoLevelGroupItem.OnToggleClickCallback = OnItemClick;
		fightPhotoLevelGroupItem.OnSelectCallback = OnItemSelectCallback;
		fightPhotoLevelGroupItem.CheckToggleCanClick = CheckToggleCanClick;
		return fightPhotoLevelGroupItem;
	}

	private void OnItemClick(int index, FightPhotoLevelGroupData data)
	{
		if (!NoCircleAttachView.IsVelocityMoveState() && data != null)
		{
			NoCircleAttachView.AttachToIndex(index);
		}
	}

	private void OnItemSelectCallback(int index, FightPhotoLevelGroupData data)
	{
		if (SelectedIndex != -1 && SelectedIndex != index)
		{
			string sequenceName = ((SelectedIndex > index) ? "PageUp" : "PageDown");
			PlaySequence(sequenceName);
		}
		if (SelectedIndex == -1 || SelectedIndex != index)
		{
			RefreshView(data);
		}
		SelectedIndex = index;
		NoCircleAttachView.GetCurrentSelectItem().GetRootItem().SetHierarchyIndex(NoCircleAttachView.GetDataLength() + 1);
	}

	private bool CheckToggleCanClick()
	{
		if (IsQuickRoleSelectViewOpen)
		{
			return false;
		}
		return !NoCircleAttachView.MovingState();
	}

	private FightPhotoLevelItem CreateLevelItem()
	{
		return new FightPhotoLevelItem
		{
			OnToggleCallBack = OnLevelItemClick,
			CheckToggleCanClick = CheckLevelToggleCanClick
		};
	}

	private bool CheckLevelToggleCanClick()
	{
		return !IsQuickRoleSelectViewOpen;
	}

	private void OnLevelItemClick(FightPhotoLevelData data)
	{
		PlaySequence("InfoSwitch");
		InstanceDungeonEntranceModel.Instance.SelectInstanceId = data.InstanceId;
		LevelLayout.SelectGridProxyByKey(data);
		RefreshRightPanel(data);
	}

	private FightPhotoTaskTargetItem CreateTaskTargetItem()
	{
		return new FightPhotoTaskTargetItem();
	}

	private FightPhotoRoleItem CreateRoleItem()
	{
		return new FightPhotoRoleItem
		{
			OnBtnClickCallback = OnRoleBtnClick
		};
	}

	private void OnRoleBtnClick(int index)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView) || NoCircleAttachView.MovingState() || NoCircleAttachView.IsVelocityMoveState())
		{
			return;
		}
		GenericLayout<FightPhotoLevelItem, FightPhotoLevelData>? levelLayout = LevelLayout;
		if (levelLayout != null && levelLayout.IsLock)
		{
			return;
		}
		List<RoleDataBase> list = new List<RoleDataBase>();
		Span<int> trialRoleList = CurrentLevelData.TrialRoleList;
		for (int i = 0; i < trialRoleList.Length; i++)
		{
			int id = trialRoleList[i];
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
			list.Add(roleDataById);
		}
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			if (roleInstance.GetRoleId() != 0)
			{
				list.Add(roleInstance);
			}
		}
		QuickRoleSelectViewData quickRoleSelectViewData = new QuickRoleSelectViewData(EFilterSortGroupId.FightPhoto, CurrentRoleList.ToArray(), list);
		quickRoleSelectViewData.OnConfirm = OnQuickSelectConfirm;
		quickRoleSelectViewData.CanConfirm = CanConfirm;
		quickRoleSelectViewData.IsNeedChangeBtnState = true;
		quickRoleSelectViewData.YellowTipText = GetRoleSelectedViewTip();
		quickRoleSelectViewData.OnHideFinish = () =>
		{
			SetLevelSwitchLock(locked: false);
		};
		SetLevelSwitchLock(locked: true);
		UiManager.Instance.OpenView(EUiViewName.QuickRoleSelectView, quickRoleSelectViewData, (bool success, int viewId) =>
		{
			if (!success)
			{
				SetLevelSwitchLock(locked: false);
			}
		});
	}

	private void SetLevelSwitchLock(bool locked)
	{
		IsQuickRoleSelectViewOpen = locked;
		if (locked)
		{
			NoCircleAttachView?.DisableDragEvent();
		}
		else
		{
			NoCircleAttachView?.EnableDragEvent();
		}
	}

	private void OnQuickSelectConfirm(int[] roleIdList)
	{
		List<int> list = new List<int>(roleIdList);
		while (list.Count < 3)
		{
			list.Add(0);
		}
		CurrentRoleList = list;
		RoleLayout.RefreshByData(CurrentRoleList);
	}

	private bool CanConfirm(int[] roleIdList)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (roleIdList.Length == 0)
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (int num in roleIdList)
		{
			if (num > 100000)
			{
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
				TrialRoleInfo value = trialRoleConfig.Value;
				list.Add(value.ParentId);
			}
			else
			{
				list.Add(num);
			}
		}
		HashSet<int> hashSet = new HashSet<int>(list);
		if (hashSet.Count != list.Count)
		{
			ScrollingTipsController.Instance.ShowTipsById("SameRole");
			return false;
		}
		if (CurrentLevelData.IsFinished)
		{
			return true;
		}
		foreach (int targetRoleId in CurrentLevelData.LevelGroupData.TargetRoleIds)
		{
			if (!hashSet.Contains(targetRoleId))
			{
				return false;
			}
		}
		return true;
	}

	private string GetRoleSelectedViewTip()
	{
		if (CurrentLevelData.IsFinished)
		{
			return ConfigMultiTextLang.GetLocalTextNew("FightPhotoCanSelectAnyRole", (string)null) ?? "";
		}
		string targetRoleName = CurrentLevelData.LevelGroupData.TargetRoleName;
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FightPhotoSelectTip", (string)null) ?? "需要选择共鸣者{0}", new string[1] { ConfigMultiTextLang.GetLocalTextNew(targetRoleName, (string)null) ?? "" });
	}

	private void OnGotoBtnClick()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
			return;
		}
		LoadingModel.Instance.SetSpecifiedLoadingConfigId(CurrentLevelData.LoadingId);
		UniTaskExtensions.Forget(FightPhotoController.Instance.EnterFightPhotoDungeonDirectly(ActivityData.Id, CurrentLevelData.LevelId, CurrentLevelData.InstanceId, CurrentRoleList.ToArray()));
	}

	private void OnRefreshFightPhotoLevelRedDot()
	{
		NoCircleAttachView.GetCurrentSelectItem().RefreshRedDot();
	}

	private void OnRewardBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.FightPhotoRewardView, ActivityData);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Difficult")
		{
			UUIItem val = LevelLayout?.GetItemByIndex(1);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
