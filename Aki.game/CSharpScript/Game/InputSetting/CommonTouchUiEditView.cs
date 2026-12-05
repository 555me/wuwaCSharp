using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditView : UiTickViewBase, ITouchUiEditView
{
	private static class EChildType
	{
		public const int BattleViewItem = 0;

		public const int AlphaSlider = 1;

		public const int SizeSlider = 2;

		public const int DownButton = 3;

		public const int UpButton = 4;

		public const int RightButton = 5;

		public const int LeftButton = 6;

		public const int ResetButton = 7;

		public const int SaveButton = 8;

		public const int CloseButton = 9;

		public const int DraggableComponent = 10;

		public const int SettingItem = 11;

		public const int SelectedItem = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonTouchUiEditView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonTouchUiEditView commonTouchUiEditView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				TouchUiEditProxy editProxyFromOpenParam = commonTouchUiEditView.GetEditProxyFromOpenParam(commonTouchUiEditView.OpenParam);
				if (editProxyFromOpenParam != null)
				{
					commonTouchUiEditView.EditProxy = editProxyFromOpenParam;
					commonTouchUiEditView.EditProxy.SetView(commonTouchUiEditView);
					UniTask val2 = commonTouchUiEditView.EditProxy.OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
				val.GetResult();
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

	private TouchUiEditProxy EditProxy;

	private Nullable LocalOffsetVector;

	private FVector ResultLocation;

	private ITouchUiEditItem? SelectedItemCache;

	public CommonTouchUiEditView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUISliderComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIDraggableComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickedResetButton)),
			(8, new Action(OnClickedSaveButton)),
			(9, new Action(OnClickedCloseButton))
		};
	}

	protected TouchUiEditProxy? GetEditProxyFromOpenParam(object? openParam)
	{
		if (openParam == null)
		{
			Log.Instance.Error((ELogModule)282, (ELogAuthor)75, "打开CommonTouchUiEditView时未指定OpenParam", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (openParam is TouchUiEditProxy)
		{
			return openParam as TouchUiEditProxy;
		}
		if (openParam is object[] array && array.Length != 0 && array[0] is MenuData menuData)
		{
			return TouchUiEditController.Instance.CreateProxyForFunction(menuData.FunctionId);
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ResultLocation = ((USceneComponent)GetItem(11)).RelativeLocation;
		EditProxy.OnStart();
		GetItem(12).SetUIActive(false);
	}

	protected override void OnTick(float delta)
	{
		EditProxy.OnTick(delta);
	}

	protected override void OnAddEventListener()
	{
		GetSlider(2).OnValueChangeCb.Bind((Action<float>)OnSizeSliderValueChanged);
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnAlphaSliderValueChanged);
		UUIButtonComponent? button = GetButton(3);
		button.OnPointDownCallBack.Bind((Action)OnPressDownButton);
		button.OnPointCancelCallBack.Bind((Action)OnReleaseDownButton);
		button.OnPointUpCallBack.Bind((Action)OnReleaseDownButton);
		UUIButtonComponent? button2 = GetButton(4);
		button2.OnPointDownCallBack.Bind((Action)OnPressUpButton);
		button2.OnPointCancelCallBack.Bind((Action)OnReleaseUpButton);
		button2.OnPointUpCallBack.Bind((Action)OnReleaseUpButton);
		UUIButtonComponent? button3 = GetButton(6);
		button3.OnPointDownCallBack.Bind((Action)OnPressLeftButton);
		button3.OnPointCancelCallBack.Bind((Action)OnReleaseLeftButton);
		button3.OnPointUpCallBack.Bind((Action)OnReleaseLeftButton);
		UUIButtonComponent? button4 = GetButton(5);
		button4.OnPointDownCallBack.Bind((Action)OnPressRightButton);
		button4.OnPointCancelCallBack.Bind((Action)OnReleaseRightButton);
		button4.OnPointUpCallBack.Bind((Action)OnReleaseRightButton);
		UUIDraggableComponent? draggable = GetDraggable(10);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		TouchUiEditViewModel.AddDelegateOnSelectedItemChange(OnSelectedItemChange);
		ITouchUiEditItem currentSelectedItem = TouchUiEditViewModel.GetCurrentSelectedItem();
		if (currentSelectedItem != null)
		{
			TouchUiEditViewModel.NotifySelectedItemChange(currentSelectedItem);
		}
	}

	protected override void OnRemoveEventListener()
	{
		((FScriptDelegate)GetSlider(2).OnValueChangeCb).Unbind();
		((FScriptDelegate)GetSlider(1).OnValueChangeCb).Unbind();
		UUIButtonComponent? button = GetButton(3);
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button2 = GetButton(4);
		((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button3 = GetButton(6);
		((FScriptDelegate)button3.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button3.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button4 = GetButton(5);
		((FScriptDelegate)button4.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button4.OnPointUpCallBack).Unbind();
		UUIDraggableComponent? draggable = GetDraggable(10);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		TouchUiEditViewModel.RemoveDelegateOnSelectedItemChange(OnSelectedItemChange);
	}

	protected override void OnBeforeDestroy()
	{
		EditProxy.OnBeforeDestroy();
	}

	public UUIItem GetAttachRoot()
	{
		return GetItem(0);
	}

	public UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(2);
	}

	private void ClampBound(FVector relativeLocation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(11);
		float num = (float)((UActorComponent)item).GetOwner().D_GetActorScale3D().X;
		FVector2D pivot = item.GetPivot();
		float y = pivot.Y;
		float x = pivot.X;
		AActor owner = ((UActorComponent)RootItem.GetRenderCanvas()).GetOwner();
		UUIItem uIItem = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem();
		float width = uIItem.Width;
		float height = uIItem.Height;
		float num2 = width / 2f;
		float num3 = height / 2f;
		float num4 = item.Width * num;
		float num5 = item.Height * num;
		relativeLocation.X = MathUtils.Instance.Clamp(relativeLocation.X, 0f - num2 + num4 * x, num2 - num4 * (1f - x));
		relativeLocation.Y = MathUtils.Instance.Clamp(relativeLocation.Y, 0f - num3 + num5 * y, num3 - num5 * (1f - y));
	}

	private void SetRelativeLocation(FVector relativeLocation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(11);
		ClampBound(relativeLocation);
		item.SetUIRelativeLocation(relativeLocation);
	}

	private void OnClickedResetButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonReset);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			EditProxy.Reset();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedSaveButton()
	{
		EditProxy.Save();
	}

	private void OnClickedCloseButton()
	{
		if (EditProxy.IsEdited())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonNotSave);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				EditProxy.ResetEditData();
				CloseMe();
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				EditProxy.Save(checkOverlap: false);
				CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			EditProxy.ResetEditData();
			CloseMe();
		}
	}

	private void OnSizeSliderValueChanged(float value)
	{
		EditProxy.SetScale(value);
	}

	private void OnAlphaSliderValueChanged(float value)
	{
		EditProxy.SetAlpha(value);
	}

	private void OnPressDownButton()
	{
		EditProxy.SetOffsetDeltaY(-1);
	}

	private void OnReleaseDownButton()
	{
		EditProxy.SetOffsetDeltaY(0);
	}

	private void OnPressUpButton()
	{
		EditProxy.SetOffsetDeltaY(1);
	}

	private void OnReleaseUpButton()
	{
		EditProxy.SetOffsetDeltaY(0);
	}

	private void OnPressLeftButton()
	{
		EditProxy.SetOffsetDeltaX(-1);
	}

	private void OnReleaseLeftButton()
	{
		EditProxy.SetOffsetDeltaX(0);
	}

	private void OnPressRightButton()
	{
		EditProxy.SetOffsetDeltaX(1);
	}

	private void OnReleaseRightButton()
	{
		EditProxy.SetOffsetDeltaX(0);
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		AActor owner = ((UActorComponent)eventData.dragComponent).GetOwner();
		string displayName = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().GetDisplayName();
		UUIItem item = GetItem(11);
		if (displayName != item.GetDisplayName())
		{
			return;
		}
		if (LocalOffsetVector.HasValue)
		{
			AActor owner2 = ((UActorComponent)eventData.dragComponent).GetOwner();
			FVectorDouble val = ((owner2 is AUIBaseActor) ? owner2 : null).D_GetActorScale3D();
			FVector val2 = FVectorDouble.op_Implicit(ref val);
			float num = localPointInPlane.X - LocalOffsetVector.Value.X;
			float num2 = localPointInPlane.Y - LocalOffsetVector.Value.Y;
			if (num == 0f || num2 == 0f)
			{
				return;
			}
			ResultLocation.X += num * val2.X;
			ResultLocation.Y += num2 * val2.Y;
			SetRelativeLocation(ResultLocation);
		}
		LocalOffsetVector = localPointInPlane;
	}

	private void OnDragBegin()
	{
		OnDragBegin(null);
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		LocalOffsetVector = null;
	}

	private void OnDragEnded()
	{
		OnDragEnded(null);
	}

	private void OnDragEnded(ULGUIPointerEventData? eventData)
	{
		LocalOffsetVector = null;
	}

	private void OnSelectedItemChange(ITouchUiEditItem item)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		GetSlider(2).SetValue(item.Data.Scale, true);
		GetSlider(1).SetValue(item.Data.Alpha, true);
		if (SelectedItemCache != item)
		{
			SelectedItemCache = item;
			UUIItem rootItem = item.RootItem;
			UUIItem? item2 = GetItem(12);
			((UActorComponent)item2).GetOwner().K2_AttachToActor(((UActorComponent)rootItem).GetOwner(), FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			item2.SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
			item2.SetStretchLeft(0f);
			item2.SetStretchRight(0f);
			item2.SetStretchTop(0f);
			item2.SetStretchBottom(0f);
			item2.SetUIActive(true);
		}
	}
}
