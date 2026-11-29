using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonDropDown<TData, T> : UiPanelBase
{
	private enum ECompDefine
	{
		Button,
		ListRoot,
		Layout,
		LayoutItem,
		Title
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonDropDown<TData, T> _003C_003E4__this;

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
			CommonDropDown<TData, T> commonDropDown = _003C_003E4__this;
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
					val2 = commonDropDown.CreateByActorAsync(((UActorComponent)commonDropDown.SourceItem).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__22>(ref val, ref this);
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
				commonDropDown.SetActive(visibility: true);
				commonDropDown.MaskButton = new DynamicMaskButton();
				commonDropDown.MaskButton.SetButtonFunction(commonDropDown.HideDropList);
				val2 = commonDropDown.MaskButton.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0106;
				IL_0106:
				val.GetResult();
				commonDropDown.MaskButton.SetActive(visibility: false);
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

	private UUIItem SourceItem;

	private Func<UUIItem, T, DropDownItemBase<TData>> CreateDropDownItem;

	private Func<UUIItem, TitleItemBase<TData>> CreateTitleItem;

	private GenericLayoutNew<DropDownItemBase<TData>> Layout;

	private const float BOTTOM_OFFSET = 75f;

	private IReadOnlyList<T> DataList;

	private int SelectedIndex = -1;

	private bool DoNotSelectCall;

	private DynamicMaskButton? MaskButton;

	private Action<int, T> OnSelectCall;

	private Func<int, int, bool>? OnChangeCall;

	private Action? OnOpenCall;

	private ECommonDropDownShowType ShowType = ECommonDropDownShowType.Auto;

	private bool CalculateDirty;

	private readonly Transform SelfToCanvasTrans = Transform.Create();

	private readonly Vector ButtonBottomToCanvasPos = Vector.Create();

	private readonly Vector ListBottomInCanvasSpace = Vector.Create();

	private Func<T, TData> GetDataFunction;

	private TitleItemBase<TData> TitleItem;

	private FTransformDouble OriginalWorldTrans;

	public CommonDropDown(UUIItem sourceItem, Func<UUIItem, T, DropDownItemBase<TData>> createDropDownItem, Func<UUIItem, TitleItemBase<TData>> createTitleItem)
	{
		SourceItem = sourceItem;
		CreateDropDownItem = createDropDownItem;
		CreateTitleItem = createTitleItem;
	}

	[AsyncStateMachine(typeof(CommonDropDown<, >._003CInit_003Ed__22))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__22>(ref obj);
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

	private void ButtonClick()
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

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<DropDownItemBase<TData>>(GetLayoutBase(2), InitItem, GetItem(3));
		Layout.BindLateUpdate(CalculateListPosition);
		GetItem(1).SetUIActive(false);
		TitleItem = CreateTitleItem(GetItem(4));
	}

	private LayoutItem<DropDownItemBase<TData>> InitItem(object data, UUIItem uiItem, int index)
	{
		DropDownItemBase<TData> dropDownItemBase = CreateDropDownItem(uiItem, (T)data);
		TData data2 = GetDataFunction((T)data);
		dropDownItemBase.ShowDropDownItemBase(data2, index);
		dropDownItemBase.SetToggleFunction(OnSelectChange);
		dropDownItemBase.SetCanExecuteFunction(CanExecuteFunction);
		return new LayoutItem<DropDownItemBase<TData>>
		{
			Key = index,
			Value = dropDownItemBase
		};
	}

	private void OnSelectChange(int selectedIndex)
	{
		int selectedIndex2 = SelectedIndex;
		SelectedIndex = selectedIndex;
		CancelLastSelect(selectedIndex2);
		HandleSelect();
		if (!DoNotSelectCall)
		{
			OnSelectCall?.Invoke(SelectedIndex, DataList[SelectedIndex]);
		}
	}

	private bool CanExecuteFunction(int selectedIndex)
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

	protected override void OnBeforeDestroy()
	{
		Layout.UnBindLateUpdate();
		MaskButton?.Destroy();
		TitleItem.Destroy();
	}

	public void InitScroll(IReadOnlyList<T> dataList, Func<T, TData> getDataFunction, int defaultIndex = 0, bool triggerSelectCall = true)
	{
		DataList = dataList;
		GetDataFunction = getDataFunction;
		foreach (DropDownItemBase<TData> layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.SetToggleForce(bSelected: false);
		}
		SelectedIndex = -1;
		Layout.RebuildLayoutByDataNew(dataList);
		SetSelectedIndex(defaultIndex, triggerSelectCall);
	}

	private void HideDropList()
	{
		GetItem(1).SetUIActive(false);
		HideMaskButton();
	}

	private void ShowMaskButton()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		OriginalWorldTrans = ((AActor)RootActor).RootComponent.D_K2_GetComponentToWorld();
		MaskButton.SetAttachChildItem(RootItem);
		MaskButton.SetActive(visibility: true);
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private void CancelLastSelect(int lastSelect)
	{
		if (lastSelect != -1)
		{
			Layout.GetLayoutItemByKey(lastSelect)?.SetToggle(bSelected: false);
		}
	}

	private void HandleSelect()
	{
		TData data = GetDataFunction(DataList[SelectedIndex]);
		DropDownItemBase<TData> layoutItemByIndex = Layout.GetLayoutItemByIndex(SelectedIndex);
		TitleItem.ShowTemp(data, layoutItemByIndex);
		HideDropList();
	}

	private void SetListShowBottom()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		item.SetAnchorVAlign((UIAnchorVerticalAlign)3);
		item.SetPivot(new FVector2D(0.5f, 1f));
		item.SetAnchorOffsetX(0f);
		item.SetAnchorOffsetY(0f);
	}

	private void SetListShowTop()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(1);
		item.SetAnchorVAlign((UIAnchorVerticalAlign)1);
		item.SetPivot(new FVector2D(0.5f, 0f));
		item.SetAnchorOffsetX(0f);
		item.SetAnchorOffsetY(0f);
	}

	private void CalculateListPosition(float deltaTime)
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
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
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
		double y = ButtonBottomToCanvasPos.Y - (double)Layout.GetRootUiItem().GetHeight();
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

	private void SetBottomAutoSize(float listBottom, float screenBottom)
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

	public void SetSelectedIndex(int index, bool triggerSelectCall = true)
	{
		DoNotSelectCall = !triggerSelectCall;
		Layout.GetLayoutItemByKey(index)?.SetToggle(bSelected: true);
		DoNotSelectCall = false;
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

	public void SetOnSelectCall(Action<int, T> onSelectCall)
	{
		OnSelectCall = onSelectCall;
	}

	public void SetOnOpenCall(Action onOpenCall)
	{
		OnOpenCall = onOpenCall;
	}

	public DropDownItemBase<TData> GetDropDownItemObject(int index)
	{
		return Layout.GetLayoutItemByIndex(index);
	}

	public DropDownItemBase<TData>[] GetDropDownItemList()
	{
		return Layout.GetLayoutItemList().ToArray();
	}

	public void RefreshAllDropDownItem()
	{
		TData data = GetDataFunction(DataList[SelectedIndex]);
		DropDownItemBase<TData> layoutItemByIndex = Layout.GetLayoutItemByIndex(SelectedIndex);
		TitleItem.ShowTemp(data, layoutItemByIndex);
		Layout.RebuildLayoutByDataNew(DataList);
	}
}
