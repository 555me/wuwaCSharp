using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleOrnamentTabView : UiTabViewBase
{
	private enum EComponentType
	{
		RootItem,
		ContentLayout,
		HideViewToggle,
		ConfirmButton,
		ObtainLayout,
		ObtainItem,
		TitleText,
		ContentText,
		Draggable,
		HintItem,
		SkinOrnamentItem
	}

	private class RoleOrnamentHintItem : UiPanelBase
	{
		private enum EChildComponentType
		{
			Sprite,
			Text,
			Button
		}

		protected override void OnRegisterComponent()
		{
			int num = 3;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUISprite));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list;
		}

		public void SetLocalText(string text, params object[] args)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), text, args);
		}

		public void SetShowText(string text)
		{
			GetText(1).ShowTextNew(text);
		}

		public void SetSprite(string resourcePath, bool setSize = false)
		{
			SetSpriteByPath(resourcePath, GetSprite(0), setSize);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleOrnamentTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleOrnamentTabView CS_0024_003C_003E8__locals29 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016e;
					}
					CS_0024_003C_003E8__locals29.RootViewModel = (SkinRootViewModel)CS_0024_003C_003E8__locals29.ExtraParams;
					CS_0024_003C_003E8__locals29.RootViewModel.Bind(CS_0024_003C_003E8__locals29.OnRootViewModelUpdate);
					CS_0024_003C_003E8__locals29.ViewModel = new RoleOrnamentViewModel();
					CS_0024_003C_003E8__locals29.ViewModel.Init(CS_0024_003C_003E8__locals29.RootViewModel.ViewData);
					CS_0024_003C_003E8__locals29.ViewModel.Bind(CS_0024_003C_003E8__locals29.OnViewModelUpdate);
					CS_0024_003C_003E8__locals29.HintItem = new RoleOrnamentHintItem();
					val2 = CS_0024_003C_003E8__locals29.HintItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				CS_0024_003C_003E8__locals29.ConfirmButton = new ButtonItem();
				val2 = CS_0024_003C_003E8__locals29.ConfirmButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_016e;
				IL_016e:
				val.GetResult();
				CS_0024_003C_003E8__locals29.ConfirmButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals29.OnClickConfirmButton();
				});
				UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals29.GetVerticalLayout(1);
				Func<RoleSkinOrnamentItem> gridProxyCreateFunction = CS_0024_003C_003E8__locals29.CreateSkinOrnamentItem;
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(10)).GetOwner();
				CS_0024_003C_003E8__locals29.ContentLayout = new GenericLayout<RoleSkinOrnamentItem, RoleSkinData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIVerticalLayout? verticalLayout2 = CS_0024_003C_003E8__locals29.GetVerticalLayout(4);
				Func<RoleOrnamentObtainItem> gridProxyCreateFunction2 = CS_0024_003C_003E8__locals29.CreateObtainItem;
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(5)).GetOwner();
				CS_0024_003C_003E8__locals29.ObtainLayout = new GenericLayout<RoleOrnamentObtainItem, IGetWayItemData>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
				UUIExtendToggle? extendToggle = CS_0024_003C_003E8__locals29.GetExtendToggle(2);
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
				((ULGUIBehaviour)CS_0024_003C_003E8__locals29.GetDraggable(8)).RootUIComp.Get().SetUIActive(false);
				CS_0024_003C_003E8__locals29.UiViewSequence.AddSequenceFinishEvent("UiOut", (string _) =>
				{
					CS_0024_003C_003E8__locals29.OnUiOutSequenceFinish();
				});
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

	private SkinRootViewModel RootViewModel;

	private RoleOrnamentViewModel ViewModel;

	private GenericLayout<RoleSkinOrnamentItem, RoleSkinData> ContentLayout;

	private GenericLayout<RoleOrnamentObtainItem, IGetWayItemData> ObtainLayout;

	private RoleOrnamentHintItem HintItem;

	private ButtonItem ConfirmButton;

	private bool SkipCameraBlend;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickHideViewToggle));
		BtnBindInfo = list2;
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
		EModelStateInSkinView? modelState = RootViewModel.GetModelState();
		if (modelState == EModelStateInSkinView.ShowGlider || modelState == EModelStateInSkinView.ShowCalabash)
		{
			SkipCameraBlend = true;
		}
		ISkinViewData viewData = RootViewModel.ViewData;
		if (viewData.SkipOrnamentCameraBlend == true)
		{
			SkipCameraBlend = true;
			viewData.SkipOrnamentCameraBlend = false;
		}
		RootViewModel.SetModelState(EModelStateInSkinView.ShowRole);
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
		RefreshDefaultSelect();
		RefreshContentLayout();
		RefreshUiSceneRoleActor();
	}

	protected override void OnBeforeHide()
	{
		RootViewModel.UnbindCameraInput();
	}

	protected override void OnBeforeDestroy()
	{
		RootViewModel.UnBind(OnRootViewModelUpdate);
		ViewModel.UnBind(OnViewModelUpdate);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
		EventSystem.Instance.Add(EEventName.OnOrnamentChange, (Action)OnOrnamentChange);
		EventSystem.Instance.Add<int>(EEventName.OnOrnamentUnlock, OnOrnamentUnlock);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSkinRootViewDestroy, (Action)OnSkinRootViewDestroy);
		EventSystem.Instance.Remove(EEventName.OnOrnamentChange, (Action)OnOrnamentChange);
		EventSystem.Instance.Remove<int>(EEventName.OnOrnamentUnlock, OnOrnamentUnlock);
	}

	private void RefreshDefaultSelect()
	{
		int? num = null;
		int? num2 = null;
		SkinTabViewParam tabViewParam = RootViewModel.GetTabViewParam();
		if (tabViewParam != null && tabViewParam.SkinId.HasValue)
		{
			num = tabViewParam.SkinId;
			num2 = tabViewParam.OrnamentId ?? ViewModel.GetDefaultOrnamentId(num.Value);
		}
		if (!num.HasValue)
		{
			num = ViewModel.GetDefaultSkinId(RootViewModel.RoleId);
			if (num.Value != ViewModel.GetSelectedSkinId())
			{
				num2 = ViewModel.GetDefaultOrnamentId(num.Value);
			}
		}
		int valueOrDefault = num2.GetValueOrDefault();
		if (!num2.HasValue)
		{
			valueOrDefault = ViewModel.GetDefaultOrnamentId(num.Value);
			num2 = valueOrDefault;
		}
		ViewModel.SetSelectedSkinId(num.Value);
		ViewModel.SetSelectedOrnamentId(num2.Value);
	}

	private void RefreshOrnamentView(bool playAnim = true)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		RoleOrnamentModel instance = RoleOrnamentModel.Instance;
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		RoleOrnamentData roleOrnamentData = instance.GetRoleOrnamentData(selectedOrnamentId);
		RefreshText(roleOrnamentData.GetName(), roleOrnamentData.GetBgDescription());
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		bool flag = RoleSkinModel.Instance.GetRoleSkinData(selectedSkinId).IsLocked();
		bool flag2 = instance.IsOwnOrnament(selectedOrnamentId);
		bool flag3 = flag & flag2;
		if (flag3)
		{
			HintItem.SetShowText("OrnamentUiText_04");
		}
		bool flag4 = flag2 && !flag;
		bool flag5 = RoleOrnamentModel.Instance.IsSkinWearingOrnament(selectedOrnamentId, selectedSkinId);
		if (flag4)
		{
			ConfirmButton.SetShowText(flag5 ? "OrnamentUiText_02" : "OrnamentUiText_01");
		}
		bool flag6 = !flag2;
		ObtainLayout.SetActive(flag6);
		if (flag6)
		{
			RefreshObtainLayout(selectedOrnamentId);
		}
		List<int> conflictOrnamentsOnSkin = instance.GetConflictOrnamentsOnSkin(selectedOrnamentId, selectedSkinId, includeDefault: false);
		bool flag7 = !flag5 && conflictOrnamentsOnSkin.Count > 0;
		if (flag7)
		{
			Ornament value = RoleConfig.Instance.GetOrnamentConfig(conflictOrnamentsOnSkin[0]).Value;
			HintItem.SetLocalText("OrnamentUiText_03", ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null));
			if (playAnim)
			{
				UiViewSequence.StopSequenceByKey("RedTips");
				UiViewSequence.PlaySequence("RedTips", blockClick: true);
			}
		}
		HintItem.SetUiActive(flag3 | flag7);
		bool flag8 = flag2 & flag;
		if (flag8)
		{
			ConfirmButton.SetShowText("OrnamentUiText_07");
		}
		ConfirmButton.SetUiActive(flag4 | flag8);
		if (playAnim)
		{
			UiViewSequence.StopSequenceByKey("Switch");
			UiViewSequence.PlaySequence("Switch", blockClick: true);
		}
	}

	private void RefreshOrnamentModel()
	{
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		List<int> wearPreviewOrnamentResult = RoleOrnamentModel.Instance.GetWearPreviewOrnamentResult(selectedOrnamentId, selectedSkinId);
		List<OrnamentModelContext> list = new List<OrnamentModelContext>();
		for (int i = 0; i < wearPreviewOrnamentResult.Count; i++)
		{
			int ornamentId = wearPreviewOrnamentResult[i];
			list.Add(UiModelUtil.BuildOrnamentModelContext(selectedSkinId, ornamentId));
		}
		UiModelUtil.RefreshRoleOrnaments(RootViewModel.TsUiSceneRoleActor.Model, list.ToArray());
	}

	private void RefreshText(string name, string desc)
	{
		GetText(6).ShowTextNew(name);
		GetText(7).ShowTextNew(desc);
	}

	private void RefreshContentLayout()
	{
		int roleId = RootViewModel.RoleId;
		List<RoleSkinData> roleSkinDataList = RoleSkinModel.Instance.GetRoleSkinDataList(roleId);
		roleSkinDataList.Sort((RoleSkinData a, RoleSkinData b) =>
		{
			bool flag = a.IsWear();
			bool flag2 = b.IsWear();
			if (flag == flag2)
			{
				return 0;
			}
			return (!flag) ? 1 : (-1);
		});
		ContentLayout.RefreshByData(roleSkinDataList);
	}

	private void RefreshObtainLayout(int itemId)
	{
		List<IGetWayItemData> getWayDataList = InventoryModel.Instance.GetGetWayDataList(itemId);
		ObtainLayout.RefreshByData(getWayDataList);
	}

	private void RefreshUiSceneRoleActor()
	{
		RoleController.Instance.RefreshUiSceneRoleActor(RootViewModel.TsUiSceneRoleActor, RootViewModel.RoleId, ViewModel.GetSelectedSkinId());
	}

	private void RefreshContentGridSelected()
	{
		List<RoleSkinOrnamentItem> layoutItemList = ContentLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			layoutItemList[i]?.RefreshGridSelected();
		}
	}

	private void RefreshContentItems()
	{
		List<RoleSkinOrnamentItem> layoutItemList = ContentLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			layoutItemList[i]?.RefreshOrnamentItems();
		}
	}

	private void RevertRoleSkin()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RootViewModel.RoleId);
		if (roleInstanceById != null && RootViewModel.TsUiSceneRoleActor != null)
		{
			RoleController.Instance.RefreshUiSceneRoleActor(RootViewModel.TsUiSceneRoleActor, RootViewModel.RoleId, roleInstanceById.GetRoleSkinId());
		}
	}

	private void RevertOrnamentModel(bool useSelectedSkinId = false)
	{
		if (RootViewModel.TsUiSceneRoleActor?.Model != null)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RootViewModel.RoleId);
			int num = (useSelectedSkinId ? ViewModel.GetSelectedSkinId() : roleInstanceById.GetRoleSkinId());
			List<int> skinAllWearingOrnaments = RoleOrnamentModel.Instance.GetSkinAllWearingOrnaments(num);
			List<OrnamentModelContext> list = new List<OrnamentModelContext>();
			for (int i = 0; i < skinAllWearingOrnaments.Count; i++)
			{
				int ornamentId = skinAllWearingOrnaments[i];
				list.Add(UiModelUtil.BuildOrnamentModelContext(num, ornamentId));
			}
			UiModelUtil.RefreshRoleOrnaments(RootViewModel.TsUiSceneRoleActor.Model, list.ToArray());
		}
	}

	private void TryPlayRoleMontage()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(selectedOrnamentId).Value;
		if (value.UiRoleState != 0)
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Favor);
		}
	}

	private RoleSkinOrnamentItem CreateSkinOrnamentItem()
	{
		RoleSkinOrnamentItem roleSkinOrnamentItem = new RoleSkinOrnamentItem();
		roleSkinOrnamentItem.SetClickOrnamentCallback(OnClickOrnamentCallback);
		roleSkinOrnamentItem.SetGetPreviewSkinIdFunc(GetPreviewSkinIdFunc);
		roleSkinOrnamentItem.SetGetPreviewOrnamentIdFunc(GetPreviewOrnamentIdFunc);
		return roleSkinOrnamentItem;
	}

	private RoleOrnamentObtainItem CreateObtainItem()
	{
		return new RoleOrnamentObtainItem();
	}

	private void OnUiOutSequenceFinish()
	{
		GetItem(0).SetUIActive(false);
	}

	private void OnRootViewModelUpdate(ESkinRootViewData data)
	{
		if (data == ESkinRootViewData.CurSelectTabViewName && IsShowOrShowing)
		{
			RevertRoleSkin();
			RevertOrnamentModel();
		}
	}

	private void OnViewModelUpdate(ERoleOrnamentTabViewData data)
	{
		switch (data)
		{
		case ERoleOrnamentTabViewData.SelectedOrnamentId:
			RefreshOrnamentView();
			RefreshContentGridSelected();
			RefreshOrnamentModel();
			UpdateCamera(true);
			TryPlayRoleMontage();
			break;
		case ERoleOrnamentTabViewData.SelectedSkinId:
			RefreshUiSceneRoleActor();
			break;
		}
	}

	private void OnClickHideViewToggle(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		UUIItem item = GetItem(0);
		if ((int)state == 1)
		{
			RootViewModel.SetCaptionItemActive(state: true);
			item.SetUIActive(true);
			UiViewSequence.PlaySequence("UiIn", blockClick: true);
		}
		else
		{
			RootViewModel.SetCaptionItemActive(state: false);
			UiViewSequence.PlaySequence("UiOut", blockClick: true);
		}
		UpdateCamera();
		TryPlayRoleMontage();
	}

	private void OnClickConfirmButton()
	{
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		if (RoleSkinModel.Instance.GetRoleSkinData(selectedSkinId).IsLocked())
		{
			RootViewModel.SetTabViewParam(new SkinTabViewParam
			{
				SkinId = selectedSkinId
			});
			RootViewModel.SetSelectTabViewName(EUiTabViewName.RoleSkinTabView);
		}
		else if (RoleController.Instance.CheckCanWearOrnamentAndShowTip())
		{
			int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
			if (RoleOrnamentModel.Instance.IsOwnOrnament(selectedOrnamentId))
			{
				bool flag = RoleOrnamentModel.Instance.IsSkinWearingOrnament(selectedOrnamentId, selectedSkinId);
				RoleController.Instance.RequestChangeOrnamentRequest(selectedSkinId, selectedOrnamentId, !flag);
			}
		}
	}

	private void OnClickOrnamentCallback(int skinId, int ornamentId)
	{
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		ViewModel.SetPreSelectedOrnamentId(selectedOrnamentId);
		ViewModel.SetSelectedSkinId(skinId);
		ViewModel.SetSelectedOrnamentId(ornamentId);
	}

	private void OnSkinRootViewDestroy()
	{
		RevertRoleSkin();
		RevertOrnamentModel();
		RootViewModel.UnbindCameraInput();
	}

	private void OnOrnamentChange()
	{
		RevertOrnamentModel(useSelectedSkinId: true);
		RefreshOrnamentView(playAnim: false);
		RefreshContentItems();
	}

	private void OnOrnamentUnlock(int ornamentId)
	{
		RefreshDefaultSelect();
		RefreshContentLayout();
	}

	private int GetPreviewSkinIdFunc()
	{
		return ViewModel.GetSelectedSkinId();
	}

	private int GetPreviewOrnamentIdFunc()
	{
		return ViewModel.GetSelectedOrnamentId();
	}

	private UiCameraInputBindingData GetCameraInputData()
	{
		return ViewModel.GetOrnamentTabCameraInputData(RootViewModel.GetDragItem(), RootViewModel.TsUiSceneRoleActor, IsHidingUi());
	}

	private bool IsAllowCameraRotate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(selectedOrnamentId).Value;
		if (!IsHidingUi())
		{
			return value.AllowUiCameraRotate;
		}
		return value.AllowHideUiCameraRotate;
	}

	private bool IsHidingUi()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(2).GetToggleState() == 0;
	}

	private void UpdateCamera(bool? isFromOrnament = null)
	{
		TryPushOrnamentCamera(isFromOrnament);
		RootViewModel.ConfigureCameraInput(GetCameraInputData());
		if (IsAllowCameraRotate())
		{
			RootViewModel.BindCameraInput();
		}
		else
		{
			RootViewModel.UnbindCameraInput();
		}
	}

	private void TryPushOrnamentCamera(bool? isFromOrnament = null, Action? callback = null)
	{
		int selectedOrnamentId = ViewModel.GetSelectedOrnamentId();
		int selectedSkinId = ViewModel.GetSelectedSkinId();
		bool flag = IsHidingUi();
		bool skipCameraBlend = SkipCameraBlend;
		if (SkipCameraBlend)
		{
			SkipCameraBlend = false;
		}
		string blendName = (flag ? "1001" : GetOrnamentCameraBlendName(selectedOrnamentId, isFromOrnament));
		string ornamentCameraHandleName = GetOrnamentCameraHandleName(selectedOrnamentId, selectedSkinId, flag);
		UiCameraHandleData handleData = UiCameraUtil.CreateHandleData(ornamentCameraHandleName, ornamentCameraHandleName);
		UiCameraModel.Instance.PushCameraHandle(handleData, !skipCameraBlend, !skipCameraBlend, blendName, checkSameHandle: false, (UiCameraDefine.IFinishData _) =>
		{
			callback?.Invoke();
		});
	}

	private string GetOrnamentCameraBlendName(int targetOrnament, bool? isFromOrnament = null)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (isFromOrnament != true)
		{
			return "1001";
		}
		int preSelectedOrnamentId = ViewModel.GetPreSelectedOrnamentId();
		if (preSelectedOrnamentId == 0)
		{
			return "1001";
		}
		Nullable ornamentConfig = RoleConfig.Instance.GetOrnamentConfig(preSelectedOrnamentId);
		if (!ornamentConfig.HasValue)
		{
			return "1001";
		}
		Ornament value = ornamentConfig.Value;
		for (int i = 0; i < value.UiCameraBlendLength; i++)
		{
			Nullable val = value.UiCameraBlend(i);
			if (val.HasValue)
			{
				DicIntString value2 = val.Value;
				if (value2.Key == targetOrnament)
				{
					return value2.Value ?? "1001";
				}
			}
		}
		return "1001";
	}

	private string GetOrnamentCameraHandleName(int ornamentId, int skinId, bool isHidingUi)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(ornamentId).Value;
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(skinId).Value;
		if (isHidingUi)
		{
			if (value.HideUiCameraLength <= 0)
			{
				return string.Empty;
			}
			if (!RoleModel.Instance.IsMainRole(value2.RoleId))
			{
				return value.HideUiCamera(0) ?? string.Empty;
			}
			MainRoleConfig value3 = RoleConfig.Instance.GetMainRoleById(value2.RoleId).Value;
			object obj;
			if (value3.Gender != 1)
			{
				obj = value.HideUiCamera(1);
				if (obj == null)
				{
					return string.Empty;
				}
			}
			else
			{
				obj = value.HideUiCamera(0) ?? string.Empty;
			}
			return (string)obj;
		}
		if (value.UiCameraLength <= 0)
		{
			return string.Empty;
		}
		if (!RoleModel.Instance.IsMainRole(value2.RoleId))
		{
			return value.UiCamera(0) ?? string.Empty;
		}
		MainRoleConfig value4 = RoleConfig.Instance.GetMainRoleById(value2.RoleId).Value;
		object obj2;
		if (value4.Gender != 1)
		{
			obj2 = value.UiCamera(1);
			if (obj2 == null)
			{
				return string.Empty;
			}
		}
		else
		{
			obj2 = value.UiCamera(0) ?? string.Empty;
		}
		return (string)obj2;
	}
}
