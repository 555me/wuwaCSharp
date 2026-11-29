using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews.EyeProtect;

public class EyeProtectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public class EComponent
	{
		public const int CaptionItem = 0;

		public const int Layout = 1;

		public const int Item = 2;

		public const int BtnReset = 3;

		public const int BtnConfirm = 4;

		public const int TogEye = 5;

		public const int Parent = 6;

		public const int ScreenDrag = 7;

		public const int TexMask = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EyeProtectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EyeProtectView eyeProtectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				if (eyeProtectView.VmCache != null)
				{
					eyeProtectView.CaptionItem = new PopupCaptionItem();
					eyeProtectView.ResetBtnItem = new ButtonItem();
					eyeProtectView.ConfirmBtnItem = new ButtonItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						eyeProtectView.VmCache.InitParam(),
						eyeProtectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)eyeProtectView.GetItem(0)).GetOwner()),
						eyeProtectView.ResetBtnItem.CreateThenShowByActorAsync(((UActorComponent)eyeProtectView.GetItem(3)).GetOwner()),
						eyeProtectView.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)eyeProtectView.GetItem(4)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				eyeProtectView.VmCache.InitSliderDataList(EModeValue.Strong);
				eyeProtectView.VmCache.InitSliderDataList(EModeValue.Weak);
				eyeProtectView.VmCache.InitSliderDataList(EModeValue.Custom);
				eyeProtectView.CaptionItem.SetHelpCallBack(eyeProtectView.OpenHelpView);
				eyeProtectView.CaptionItem.SetCloseCallBack(eyeProtectView.OnCloseClick);
				eyeProtectView.CaptionItem.SetCurrencyItemVisible(bVisible: false);
				eyeProtectView.CaptionItem.SetTitleLocalText(eyeProtectView.VmCache.GetTitle());
				eyeProtectView.ResetBtnItem.SetFunction(eyeProtectView.OnResetClick);
				eyeProtectView.ResetBtnItem.SetLocalTextNew("EyeProtectMode_ResetSetting");
				eyeProtectView.ConfirmBtnItem.SetFunction(eyeProtectView.OnConfirmClick);
				eyeProtectView.ConfirmBtnItem.SetLocalTextNew("EyeProtectMode_ApplySetting");
				eyeProtectView.RefreshApplyBtn();
				eyeProtectView.GetExtendToggle(5).SetToggleState((EToggleState)1, false, false, false);
				eyeProtectView.GetExtendToggle(5).OnStateChange.Add((Action<EToggleState>)eyeProtectView.OnEyeToggleStateChange);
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

	public EyeProtectViewModel? VmCache;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<EyeProtectItem, EyeProtectItemData>? LayoutItems;

	private List<EyeProtectItemData> ItemDataList = new List<EyeProtectItemData>();

	private ButtonItem? ResetBtnItem;

	private ButtonItem? ConfirmBtnItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIDraggableComponent)),
			(8, typeof(UUIItem))
		};
	}

	protected override void OnBeforeCreate()
	{
		VmCache = OpenParam as EyeProtectViewModel;
		VmCache.OnSliderValueChange = RefreshApplyBtn;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag(ViewInfo.Name);
	}

	protected override void OnBeforeHide()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag(ViewInfo.Name);
	}

	protected override void OnBeforeDestroy()
	{
		UiLayer.Instance.SetLayerActive(ELayerType.HUD, show: true);
		VmCache?.FilterCameraComponent?.ClosePhotograph();
		GetExtendToggle(5).OnStateChange.Remove((Action<EToggleState>)OnEyeToggleStateChange);
		EyeProtectController.Instance.SwitchFilter(isOn: true);
		EyeProtectController.Instance.ApplyEyeProtectSetting();
	}

	protected override void OnStart()
	{
		if (VmCache != null)
		{
			LayoutItems = new GenericLayout<EyeProtectItem, EyeProtectItemData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateEyeProtectItem);
			ItemDataList = VmCache.GetModeDataList();
			LayoutItems.RefreshByData(ItemDataList);
			SelectTagByIndex(VmCache.ModeCurValue.GetValueOrDefault());
		}
	}

	protected override void OnAddEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(7);
		if (draggable != null)
		{
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
		}
		if (draggable != null)
		{
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		}
		if (draggable != null)
		{
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		if (draggable != null)
		{
			draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		}
		if (draggable != null)
		{
			draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
	}

	protected override void OnRemoveEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(7);
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		}
		if (draggable != null)
		{
			((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		}
		InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
	}

	private EyeProtectItem CreateEyeProtectItem()
	{
		return new EyeProtectItem
		{
			SelectCallback = SelectTagByIndex,
			CanExecuteChange = CanToggleChange
		};
	}

	private void SelectTagByIndex(int gridIndex)
	{
		EyeProtectItemData eyeProtectItemData = ItemDataList[gridIndex];
		if (eyeProtectItemData != null)
		{
			LayoutItems?.SelectGridProxy(gridIndex);
			VmCache?.OnModeValueChange(eyeProtectItemData.GetModeValue());
			RefreshApplyBtn();
			if (eyeProtectItemData.GetModeValue() == 2)
			{
				GetItem(3).SetUIActive(true);
			}
			else
			{
				GetItem(3).SetUIActive(false);
			}
		}
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != LayoutItems?.GetSelectedGridIndex();
	}

	private void OnResetClick(int _)
	{
		HandleResetClick();
	}

	private void HandleResetClick()
	{
		EyeProtectViewModel? vmCache = VmCache;
		if (vmCache == null || vmCache.ModeCurValue != 2)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("EyeProtectMode_Tips_ResetFail");
			return;
		}
		EyeProtectItem eyeProtectItem = null;
		List<EyeProtectSliderData> sliderDataList = VmCache.GetSliderDataList(EModeValue.Custom);
		if (sliderDataList == null)
		{
			return;
		}
		foreach (EyeProtectSliderData item in sliderDataList)
		{
			item.OnChangeValue(item.DefaultCurValue);
		}
		if (LayoutItems == null)
		{
			return;
		}
		foreach (EyeProtectItem layoutItem in LayoutItems.GetLayoutItemList())
		{
			EyeProtectItemData? data = layoutItem.Data;
			if (data != null && data.GetModeValue() == 2)
			{
				eyeProtectItem = layoutItem;
				break;
			}
		}
		if (eyeProtectItem != null)
		{
			eyeProtectItem.ScrollView?.RefreshByData(sliderDataList);
			ScrollingTipsController.Instance.ShowTipsByTextId("EyeProtectMode_Tips_ResetSuccess");
		}
	}

	private void OnConfirmClick(int _)
	{
		HandleConfirmClick();
	}

	private void HandleConfirmClick()
	{
		EyeProtectViewModel? vmCache = VmCache;
		if (vmCache != null && vmCache.IsDirty)
		{
			VmCache?.OnModeValueApply();
			if (LayoutItems != null)
			{
				foreach (EyeProtectItem layoutItem in LayoutItems.GetLayoutItemList())
				{
					layoutItem.OnApply(VmCache.ModeCurValue.Value);
				}
			}
			List<EyeProtectSliderData> sliderDataList = VmCache.GetSliderDataList(EModeValue.Custom);
			if (sliderDataList != null)
			{
				foreach (EyeProtectSliderData item in sliderDataList)
				{
					item.OnApplyValue();
				}
				VmCache.IsSliderDirty = false;
			}
			MenuModel.Instance.IsEdited = true;
		}
		ScrollingTipsController.Instance.ShowTipsByTextId("EyeProtectMode_Tips_ApplySuccess");
		RefreshApplyBtn();
	}

	private void OnEyeToggleStateChange(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		GetItem(6).SetUIActive((int)state == 1);
		GetItem(8).SetUIActive((int)state == 1);
	}

	private void OnCloseClick()
	{
		EyeProtectViewModel? vmCache = VmCache;
		if (vmCache != null && vmCache.IsDirty)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.EyeProtectModeExit);
			confirmBoxDataNew.FunctionMap.Add(2, CloseMySelf);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			CloseMySelf();
		}
	}

	public void CloseMySelf()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		FilterSettingController.Instance.CloseViewAndReturnWorld();
	}

	private void OpenHelpView()
	{
		HelpController.Instance.OpenHelpById(390);
	}

	private void RefreshApplyBtn()
	{
		bool? flag = VmCache?.IsDirty;
		ConfirmBtnItem?.SetEnableClick(flag == true);
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		VmCache?.OnDragMoved(eventData);
	}

	private void OnDragBegin(ULGUIPointerEventData _)
	{
		VmCache?.OnDragBegin();
	}

	private void OnDragEnded(ULGUIPointerEventData _)
	{
		VmCache?.OnDragEnded();
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification _)
	{
		VmCache?.OnInputUiLookUp(axisName, value);
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification _)
	{
		VmCache?.OnInputUiTurn(axisName, value);
	}
}
