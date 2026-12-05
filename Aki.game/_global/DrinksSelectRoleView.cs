using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DrinksSelectRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DrinksSelectRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DrinksSelectRoleView drinksSelectRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					drinksSelectRoleView.PanelLock = new FunctionalPanelConditionLock();
					UniTask val = drinksSelectRoleView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)drinksSelectRoleView.GetItem(15)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				drinksSelectRoleView.PanelLock.SetButtonVisible(bVisible: false);
				drinksSelectRoleView.CaptionItem = new PopupCaptionItem(drinksSelectRoleView.GetItem(0));
				drinksSelectRoleView.CaptionItem.SetCloseCallBack(drinksSelectRoleView.OnClickedClose);
				drinksSelectRoleView.CaptionItem.SetHelpBtnActive(state: true);
				drinksSelectRoleView.CaptionItem.SetHelpCallBack(() =>
				{
					HelpController.Instance.OpenHelpById(494);
				});
				drinksSelectRoleView.RoleLayout = new GenericLayout<DrinksRoleSelectItem, int>((UUILayoutBase)(object)drinksSelectRoleView.GetVerticalLayout(1), drinksSelectRoleView.CreateRoleItem);
				drinksSelectRoleView.RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(drinksSelectRoleView.GetScrollViewWithScrollbar(10), drinksSelectRoleView.CreatePropItem);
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

	public PopupCaptionItem CaptionItem;

	private GenericLayout<DrinksRoleSelectItem, int> RoleLayout;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private FunctionalPanelConditionLock PanelLock;

	private int CurSelectConfig = -1;

	private string? CurCameraName;

	private bool NeedRemove = true;

	private ButtonItem ConfirmBtn;

	private bool IsConfirmHide;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUISprite)),
			(13, typeof(UUISprite)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUINiagara)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(16, new Action(OnClickedWine)),
			(18, new Action(OnClickedReward))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotStart));
		EventSystem.Instance.Add(EEventName.OnDrinksUnlockClickedNotify, (Action)OnRedDotRefresh);
		NeedRemove = true;
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDrinksUnlockClickedNotify, (Action)OnRedDotRefresh);
		if (NeedRemove)
		{
			EventSystem.Instance.Remove(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotStart));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ConfirmBtn = new ButtonItem(GetItem(14));
		ConfirmBtn.SetFunction(OnClickedConfirm);
		InitRoleSelect();
		string cameraNameByLevelId = DrinksModel.Instance.GetCameraNameByLevelId(CurSelectConfig);
		CurCameraName = cameraNameByLevelId;
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		DrinksModel.Instance.GetSceneController().HideNpc();
		UiCameraModel.Instance.DisablePlayerActor();
		OnRedDotRefresh();
		RefreshRoleSelect(isInit: true);
		DrinksModel.Instance.EntityShowOnOpenInviteView();
	}

	protected override void OnBeforeHide()
	{
		if (IsConfirmHide)
		{
			IsConfirmHide = false;
		}
		else
		{
			UiCameraModel.Instance.EnablePlayerActor();
		}
		ResumeTimeDilation();
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("DrinksSelectRoleView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("DrinksSelectRoleView");
	}

	protected void InitRoleSelect()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DrinksRoleInvite> allInvite = DrinksConfig.Instance.GetAllInvite();
		List<int> list = new List<int>();
		foreach (DrinksRoleInvite item in allInvite)
		{
			DrinksRoleInvite current = item;
			if (DrinksModel.Instance.CheckLevelIsUnlock(current.Id))
			{
				CurSelectConfig = current.Id;
			}
			list.Add(current.Id);
		}
		if (CurSelectConfig == -1)
		{
			CurSelectConfig = list[0];
		}
		RoleLayout.RefreshByData(list, null, playGridAnim: true);
	}

	protected void RefreshRoleSelect(bool isInit = false)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		Nullable inviteConfig = DrinksConfig.Instance.GetInviteConfig(CurSelectConfig);
		RoleConfig instance = RoleConfig.Instance;
		DrinksRoleInvite value = inviteConfig.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		string cameraNameByLevelId = DrinksModel.Instance.GetCameraNameByLevelId(CurSelectConfig);
		CurCameraName = cameraNameByLevelId;
		if (!isInit)
		{
			PushCamera();
		}
		UUIText? text = GetText(3);
		RoleInfo value2 = roleConfig.Value;
		text.ShowTextNew(value2.Name);
		DrinksConfig instance2 = DrinksConfig.Instance;
		value = inviteConfig.Value;
		Nullable drinkMix = instance2.GetDrinkMix(value.DrinksFavor);
		bool flag = DrinksModel.Instance.CheckLevelIsUnlock(CurSelectConfig);
		bool flag2 = false;
		Dictionary<int, IDrinksMixRoleInfo> drinksProgressMap = SpringManorModel.Instance.ActivityData.GetDrinksProgressMap();
		if (flag)
		{
			value = inviteConfig.Value;
			drinksProgressMap.TryGetValue(value.RoleId, out var value3);
			flag2 = value3?.MaxLike ?? false;
			UpdatePlayerStorage();
		}
		else
		{
			FunctionalPanelConditionLock panelLock = PanelLock;
			value = inviteConfig.Value;
			panelLock.SetTextByTextId(value.LockTxt);
		}
		FColor changeColor = ((UUIItem)GetText(6)).changeColor;
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			bool flag3 = flag2;
			Nullable val = changeColor;
			((UUIItem)text2).SetChangeColor(flag3, ref val);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!flag2);
		}
		UUITexture? texture = GetTexture(9);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag2);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag2);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2);
		}
		ConfirmBtn.SetUiActive(flag);
		value = inviteConfig.Value;
		drinksProgressMap.TryGetValue(value.RoleId, out var value4);
		string textId = ((value4 != null) ? "Drinks_Button_Next" : "Drinks_Button_First");
		ConfirmBtn.SetLocalTextNew(textId);
		PanelLock.SetUiActive(!flag);
		if (flag2)
		{
			DrinksDrinkMix value5 = drinkMix.Value;
			SetTextureByPath(value5.Icon, GetTexture(9));
			UUIText? text3 = GetText(6);
			value5 = drinkMix.Value;
			text3.ShowTextNew(value5.Name);
			UUIText? text4 = GetText(7);
			value = inviteConfig.Value;
			text4.ShowTextNew(value.DrinksUnlock);
		}
		else
		{
			GetText(6).SetText("???", true);
			UUIText? text5 = GetText(7);
			value = inviteConfig.Value;
			text5.ShowTextNew(value.DrinksLock);
		}
		RefreshReward();
	}

	private void RefreshReward()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DrinksModel.Instance.CheckLevelIsUnlock(CurSelectConfig);
		Nullable inviteConfig = DrinksConfig.Instance.GetInviteConfig(CurSelectConfig);
		bool flag2 = false;
		bool flag3 = false;
		DrinksRoleInvite value;
		if (flag)
		{
			Dictionary<int, IDrinksMixRoleInfo> drinksProgressMap = SpringManorModel.Instance.ActivityData.GetDrinksProgressMap();
			value = inviteConfig.Value;
			drinksProgressMap.TryGetValue(value.RoleId, out IDrinksMixRoleInfo value2);
			flag2 = value2?.FirstPass ?? false;
			flag3 = value2?.RewardGet ?? false;
			UpdatePlayerStorage();
		}
		RewardConfig instance = RewardConfig.Instance;
		value = inviteConfig.Value;
		List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.FirstAward);
		UUISprite? sprite = GetSprite(12);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag2);
		}
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(flag2 && !flag3);
		}
		UUIButtonComponent? button = GetButton(18);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag2 && !flag3);
		}
		UUISprite? sprite2 = GetSprite(13);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag3);
		}
		bool capturedIsReceive = flag3;
		RewardScrollView.RefreshByData(dropPackagePreviewItemList, () =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in RewardScrollView.GetScrollItemList())
			{
				scrollItem.SetReceivedVisible(capturedIsReceive);
			}
		});
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (CurCameraName != null)
		{
			UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)CurCameraName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		if (CurCameraName != null)
		{
			UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)CurCameraName, nextViewName, closeViewId, operationType);
		}
	}

	private void PushCamera()
	{
		if (CurCameraName != null)
		{
			UiCameraModel.Instance.PushCameraHandleByOpenView(CurCameraName, GetViewId());
		}
	}

	private void UpdatePlayerStorage()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.DrinksUnlockLevelClicked);
		bool flag = false;
		if (player == null || !player.Contains(CurSelectConfig))
		{
			flag = true;
		}
		if (player != null)
		{
			if (player.Contains(CurSelectConfig))
			{
				return;
			}
			player.Add(CurSelectConfig);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.DrinksUnlockLevelClicked, player);
		}
		else
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.DrinksUnlockLevelClicked, new HashSet<int> { CurSelectConfig });
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnDrinksUnlockClickedNotify);
		}
	}

	private void OnToggleStateChange(int id)
	{
		CurSelectConfig = id;
		RoleLayout.RefreshWithoutDataSync();
		RefreshRoleSelect();
	}

	private bool GetToggleStateSelected(int id)
	{
		return CurSelectConfig == id;
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private DrinksRoleSelectItem CreateRoleItem()
	{
		return new DrinksRoleSelectItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			OnToggleStateChangeFunction = OnToggleStateChange
		};
	}

	private void OnClickedClose()
	{
		DrinksModel.Instance.GetSceneController().ShowNpc();
		DrinksModel.Instance.EntityHideOnCloseInviteView();
		UiManager.Instance.ResetToBattleView();
	}

	private void OnClickedConfirm(int _)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		NeedRemove = false;
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksSelectRoleView, show: true);
		Nullable inviteConfig = DrinksConfig.Instance.GetInviteConfig(CurSelectConfig);
		EDrinksGameplayOpenWay openWay = (EDrinksGameplayOpenWay)OpenParam;
		DrinksController instance = DrinksController.Instance;
		DrinksRoleInvite value = inviteConfig.Value;
		UniTaskExtensions.ContinueWith<bool, bool>(instance.SelectRoleAndPlaySeq(value.RoleId, openWay), (Func<bool, bool>)((bool isConfirmHide) => IsConfirmHide = isConfirmHide));
	}

	private void OnClickedWine()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		Nullable inviteConfig = DrinksConfig.Instance.GetInviteConfig(CurSelectConfig);
		DrinksConfig instance = DrinksConfig.Instance;
		DrinksRoleInvite value = inviteConfig.Value;
		DrinksDrinkMix value2 = instance.GetDrinkMix(value.DrinksFavor).Value;
		int[] mixArrayArray = value2.GetMixArrayArray();
		DrinksSoftDrinkData drinksConfigById = DrinksModel.Instance.GetDrinksConfigById(mixArrayArray[0]);
		DrinksSoftDrinkData drinksConfigById2 = DrinksModel.Instance.GetDrinksConfigById(mixArrayArray[1]);
		DrinksResultInfo drinksResultInfo = new DrinksResultInfo
		{
			RequireId = 0
		};
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = drinksConfigById.GetMenuBaseId();
		num2++;
		span[num2] = drinksConfigById2.GetMenuBaseId();
		drinksResultInfo.DrinkBase = list;
		value = inviteConfig.Value;
		drinksResultInfo.Batching = value.GetDrinksFavorBatchingArray();
		value = inviteConfig.Value;
		drinksResultInfo.Ornament = value.DrinksFavorOrnament;
		DrinksResultInfo data = drinksResultInfo;
		DrinksShowInfo drinksShowInfo = new DrinksShowInfo
		{
			Data = data
		};
		value = inviteConfig.Value;
		drinksShowInfo.RoleId = value.RoleId;
		drinksShowInfo.IsGamePlay = false;
		DrinksShowInfo param = drinksShowInfo;
		UiManager.Instance.OpenView(EUiViewName.DrinksShowView, param);
	}

	private void OnClickedReward()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Nullable inviteConfig = DrinksConfig.Instance.GetInviteConfig(CurSelectConfig);
		DrinksController instance = DrinksController.Instance;
		int curSelectConfig = CurSelectConfig;
		DrinksRoleInvite value = inviteConfig.Value;
		UniTaskExtensions.ContinueWith<bool>(instance.RequestMixDrinkRoleReward(curSelectConfig, value.RoleId), (Action<bool>)((bool flag) =>
		{
			if (flag)
			{
				RefreshReward();
			}
		}));
	}

	private void OnPlotStart(EUiViewName _, bool __)
	{
		EventSystem.Instance.Remove(EEventName.PlotViewChange, (Delegate)new Action<EUiViewName, bool>(OnPlotStart));
		UiLayer.Instance.SetShowMaskLayer(EUiViewName.DrinksSelectRoleView, show: false);
	}

	private void OnRedDotRefresh()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DrinksRoleInvite> allInvite = DrinksConfig.Instance.GetAllInvite();
		List<int> list = new List<int>();
		foreach (DrinksRoleInvite item in allInvite)
		{
			DrinksRoleInvite current = item;
			list.Add(current.Id);
		}
		RoleLayout.RefreshByData(list);
	}
}
