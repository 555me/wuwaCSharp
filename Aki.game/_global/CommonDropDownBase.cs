using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class CommonDropDownBase : UiPanelBase
{
	protected enum ECompDefine
	{
		Button,
		ListRoot,
		Layout,
		LayoutItem,
		Title
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonDropDownBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonDropDownBase commonDropDownBase = _003C_003E4__this;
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
						goto IL_0106;
					}
					val2 = commonDropDownBase.CreateByActorAsync(((UActorComponent)commonDropDownBase.SourceItem).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__15>(ref val, ref this);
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
				commonDropDownBase.SetActive(visibility: true);
				commonDropDownBase.MaskButton = new DynamicMaskButton();
				commonDropDownBase.MaskButton.SetButtonFunction(commonDropDownBase.HideDropList);
				val2 = commonDropDownBase.MaskButton.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
				val.GetResult();
				commonDropDownBase.MaskButton.SetActive(visibility: false);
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

	protected UUIItem SourceItem;

	protected const float BOTTOM_OFFSET = 75f;

	protected int SelectedIndex = -1;

	protected bool DoNotSelectCall;

	protected DynamicMaskButton? MaskButton;

	protected Func<int, int, bool>? OnChangeCall;

	protected Action? OnOpenCall;

	protected ECommonDropDownShowType ShowType = ECommonDropDownShowType.Auto;

	protected bool CalculateDirty;

	protected readonly Transform SelfToCanvasTrans = Transform.Create();

	protected readonly Vector ButtonBottomToCanvasPos = Vector.Create();

	protected readonly Vector ListBottomInCanvasSpace = Vector.Create();

	protected FTransformDouble OriginalWorldTrans;

	protected abstract UUIItem? GetRootUiItem();

	[AsyncStateMachine(typeof(_003CInit_003Ed__15))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	protected void ButtonClick()
	{
		UUIItem item = GetItem(1);
		if (item.bIsUIActive)
		{
			HideDropList();
			EventSystem.Instance.Emit(EEventName.OnDropDownListVisibleChanged, p1: false);
			return;
		}
		item.SetUIActive(true);
		CalculateDirty = true;
		ShowMaskButton();
		OnOpenCall?.Invoke();
		EventSystem.Instance.Emit(EEventName.OnDropDownListVisibleChanged, p1: true);
	}

	protected bool CanExecuteFunction(int selectedIndex)
	{
		if (OnChangeCall != null)
		{
			return OnChangeCall(SelectedIndex, selectedIndex);
		}
		return SelectedIndex != selectedIndex;
	}

	public void SetOnCanChangeCall(Func<int, int, bool> onChangeCall)
	{
		OnChangeCall = onChangeCall;
	}

	protected void HideDropList()
	{
		GetItem(1).SetUIActive(false);
		HideMaskButton();
	}

	protected void ShowMaskButton()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		OriginalWorldTrans = ((AActor)RootActor).RootComponent.D_K2_GetComponentToWorld();
		MaskButton.SetAttachChildItem(RootItem);
		MaskButton.SetActive(visibility: true);
	}

	protected void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	protected void SetListShowBottom()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		item.SetAnchorVAlign((UIAnchorVerticalAlign)3);
		item.SetPivot(new FVector2D(0.5f, 1f));
		item.SetAnchorOffsetX(0f);
		item.SetAnchorOffsetY(0f);
	}

	protected void SetListShowTop()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		item.SetAnchorVAlign((UIAnchorVerticalAlign)1);
		item.SetPivot(new FVector2D(0.5f, 0f));
		item.SetAnchorOffsetX(0f);
		item.SetAnchorOffsetY(0f);
	}

	protected void SetBottomAutoSize(float listBottom, float screenBottom)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		UActorComponent componentByClass = ((UActorComponent)item).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		UUISizeControlByOther val = (UUISizeControlByOther)(object)((componentByClass is UUISizeControlByOther) ? componentByClass : null);
		if (val == null || !val.ControlHeight)
		{
			float height = listBottom - screenBottom - 75f;
			item.SetHeight(height);
		}
	}

	public int GetSelectedIndex()
	{
		return SelectedIndex;
	}

	public void SetShowType(ECommonDropDownShowType showType)
	{
		if (ShowType != showType)
		{
			ShowType = showType;
			CalculateDirty = true;
		}
	}

	public void SetOnOpenCall(Action onOpenCall)
	{
		OnOpenCall = onOpenCall;
	}

	protected void CalculateListPosition(float deltaTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		_ = OriginalWorldTrans;
		if (!CalculateDirty)
		{
			return;
		}
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetButton(0)).RootUIComp;
		ULGUICanvas rootCanvas = rootUIComp.Get().GetRootCanvas();
		FTransformDouble val = ((USceneComponent)UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop)).D_K2_GetComponentToWorld();
		Transform val2 = Transform.Create((ITransform)(object)val.Inverse());
		SelfToCanvasTrans.FromUeTransform(ref OriginalWorldTrans);
		SelfToCanvasTrans.ComposeTransforms(val2, SelfToCanvasTrans);
		Vector buttonBottomToCanvasPos = ButtonBottomToCanvasPos;
		FVector relativeLocation = ((USceneComponent)rootUIComp.Get()).RelativeLocation;
		FVectorDouble val3 = FVectorDouble.op_Implicit(ref relativeLocation);
		buttonBottomToCanvasPos.DeepCopy(ref val3);
		Vector buttonBottomToCanvasPos2 = ButtonBottomToCanvasPos;
		buttonBottomToCanvasPos2.Y -= (double)(rootUIComp.Get().GetHeight() / 2f);
		double y = ButtonBottomToCanvasPos.Y - (double)GetRootUiItem().GetHeight();
		ListBottomInCanvasSpace.Y = y;
		SelfToCanvasTrans.TransformPosition(ButtonBottomToCanvasPos, ButtonBottomToCanvasPos);
		SelfToCanvasTrans.TransformPosition(ListBottomInCanvasSpace, ListBottomInCanvasSpace);
		FVector2D clipRectMin = rootCanvas.GetClipRectMin();
		if (ShowType == ECommonDropDownShowType.Down)
		{
			SetListShowBottom();
			if (ListBottomInCanvasSpace.Y < (double)(clipRectMin.Y + 75f))
			{
				SetBottomAutoSize((float)ButtonBottomToCanvasPos.Y, clipRectMin.Y);
			}
			CalculateDirty = false;
		}
		else if (ShowType == ECommonDropDownShowType.Up)
		{
			SetListShowTop();
			CalculateDirty = false;
		}
		else
		{
			if (ListBottomInCanvasSpace.Y < (double)clipRectMin.Y)
			{
				SetListShowTop();
			}
			else
			{
				SetListShowBottom();
			}
			CalculateDirty = false;
		}
	}
}
