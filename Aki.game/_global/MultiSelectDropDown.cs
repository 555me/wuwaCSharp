using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MultiSelectDropDown<TData, T> : UiPanelBase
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
	private struct _003CInit_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiSelectDropDown<TData, T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiSelectDropDown<TData, T> CS_0024_003C_003E8__locals3 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskExtension.Finally(CS_0024_003C_003E8__locals3.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals3.SourceItem).GetOwner()), (Action)(() =>
					{
						CS_0024_003C_003E8__locals3.SetActive(visibility: true);
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__23>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiSelectDropDown<TData, T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiSelectDropDown<TData, T> multiSelectDropDown = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (multiSelectDropDown.MaskButton != null)
					{
						goto IL_00a2;
					}
					multiSelectDropDown.MaskButton = new DynamicMaskButton();
					multiSelectDropDown.MaskButton.SetButtonFunction(multiSelectDropDown.HideDropList);
					UniTask val = multiSelectDropDown.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__36>(ref val2, ref this);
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
				goto IL_00a2;
				IL_00a2:
				multiSelectDropDown.OriginalWorldTrans = ((AActor)multiSelectDropDown.RootActor).RootComponent.D_K2_GetComponentToWorld();
				multiSelectDropDown.MaskButton.SetAttachChildItem(multiSelectDropDown.RootItem);
				multiSelectDropDown.MaskButton.SetActive(visibility: true);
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

	private Func<UUIItem, MultiSelectTitleItemBase<TData>> CreateTitleItem;

	private GenericLayoutNew<DropDownItemBase<TData>>? Layout;

	private IReadOnlyList<T>? DataList;

	private readonly HashSet<int> SelectedIndices = new HashSet<int>();

	private DynamicMaskButton? MaskButton;

	private Action<List<int>>? OnCloseCall;

	private Action<int, bool>? OnItemToggleCall;

	private Action? OnOpenCall;

	private ECommonDropDownShowType ShowType = ECommonDropDownShowType.Auto;

	private bool CalculateDirty;

	private readonly Transform SelfToCanvasTrans = Transform.Create();

	private readonly Vector ButtonBottomToCanvasPos = Vector.Create();

	private readonly Vector ListBottomInCanvasSpace = Vector.Create();

	private Func<T, TData>? GetDataFunction;

	private MultiSelectTitleItemBase<TData>? TitleItem;

	private Nullable OriginalWorldTrans;

	private bool SuppressCallback;

	private bool LayoutDirty;

	private const float BOTTOM_OFFSET = 75f;

	public MultiSelectDropDown(UUIItem sourceItem, Func<UUIItem, T, DropDownItemBase<TData>> createDropDownItem, Func<UUIItem, MultiSelectTitleItemBase<TData>> createTitleItem)
	{
		SourceItem = sourceItem;
		CreateDropDownItem = createDropDownItem;
		CreateTitleItem = createTitleItem;
	}

	[AsyncStateMachine(typeof(MultiSelectDropDown<, >._003CInit_003Ed__23))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__23>(ref obj);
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
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		if (item.bIsUIActive)
		{
			HideDropList();
			EventSystem.Instance.Emit(EEventName.OnDropDownListVisibleChanged, p1: false);
			return;
		}
		RebuildLayoutIfDirty();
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
		if (!SuppressCallback)
		{
			if (SelectedIndices.Contains(selectedIndex))
			{
				SelectedIndices.Remove(selectedIndex);
			}
			else
			{
				SelectedIndices.Add(selectedIndex);
			}
			OnItemToggleCall?.Invoke(selectedIndex, SelectedIndices.Contains(selectedIndex));
			UpdateTitle();
		}
	}

	private bool CanExecuteFunction(int selectedIndex)
	{
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		Layout.UnBindLateUpdate();
		MaskButton?.Destroy();
		TitleItem.Destroy();
	}

	public void InitScroll(IReadOnlyList<T> dataList, Func<T, TData> getDataFunction, List<int>? defaultIndices = null)
	{
		if (defaultIndices == null)
		{
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = 0;
			defaultIndices = list;
		}
		DataList = dataList;
		GetDataFunction = getDataFunction;
		SelectedIndices.Clear();
		foreach (int defaultIndex in defaultIndices)
		{
			SelectedIndices.Add(defaultIndex);
		}
		MarkLayoutDirty();
		UpdateTitle();
	}

	public void RefreshAllDropDownItem()
	{
		if (DataList != null)
		{
			MarkLayoutDirty();
			UpdateTitle();
		}
	}

	private void MarkLayoutDirty()
	{
		LayoutDirty = true;
		if (GetItem(1).bIsUIActive)
		{
			RebuildLayoutIfDirty();
		}
	}

	private void RebuildLayoutIfDirty()
	{
		if (!LayoutDirty)
		{
			return;
		}
		LayoutDirty = false;
		Layout.RebuildLayoutByDataNew((IList)DataList);
		SuppressCallback = true;
		foreach (int selectedIndex in SelectedIndices)
		{
			Layout.GetLayoutItemByKey(selectedIndex)?.SetToggle(bSelected: true);
		}
		SuppressCallback = false;
	}

	private void HideDropList()
	{
		GetItem(1).SetUIActive(false);
		HideMaskButton();
		List<int> list = new List<int>(SelectedIndices);
		list.Sort((int a, int b) => a - b);
		OnCloseCall?.Invoke(list);
	}

	[AsyncStateMachine(typeof(MultiSelectDropDown<, >._003CShowMaskButton_003Ed__36))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private void UpdateTitle()
	{
		List<TData> list = new List<TData>();
		foreach (int selectedIndex in SelectedIndices)
		{
			list.Add(GetDataFunction(DataList[selectedIndex]));
		}
		TitleItem.ShowMultiSelectTitle(list);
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

	private void SetBottomAutoSize(float listBottom, float screenBottom)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		UActorComponent componentByClass = ((UActorComponent)item).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass()));
		if (!((UUISizeControlByOther)((componentByClass is UUISizeControlByOther) ? componentByClass : null)).ControlHeight)
		{
			float height = listBottom - screenBottom - 75f;
			item.SetHeight(height);
		}
	}

	private void CalculateListPosition(float deltaTime)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (!OriginalWorldTrans.HasValue || !CalculateDirty)
		{
			return;
		}
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetButton(0)).RootUIComp;
		ULGUICanvas rootCanvas = rootUIComp.Get().GetRootCanvas();
		FTransformDouble val = ((USceneComponent)UiLayer.Instance.GetLayerRootUiItem(ELayerType.Pop)).D_K2_GetComponentToWorld();
		Transform val2 = Transform.Create((ITransform)(object)val.Inverse());
		Transform selfToCanvasTrans = SelfToCanvasTrans;
		val = OriginalWorldTrans.Value;
		selfToCanvasTrans.FromUeTransform(ref val);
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

	public IReadOnlySet<int> GetSelectedIndices()
	{
		return SelectedIndices;
	}

	public void SetSelectedIndices(List<int> indices)
	{
		SuppressCallback = true;
		foreach (int selectedIndex in SelectedIndices)
		{
			Layout.GetLayoutItemByKey(selectedIndex)?.SetToggle(bSelected: false);
		}
		SelectedIndices.Clear();
		foreach (int index in indices)
		{
			SelectedIndices.Add(index);
			Layout.GetLayoutItemByKey(index)?.SetToggle(bSelected: true);
		}
		SuppressCallback = false;
		UpdateTitle();
	}

	public void ToggleItem(int index, bool isChecked)
	{
		SuppressCallback = true;
		if (isChecked)
		{
			SelectedIndices.Add(index);
		}
		else
		{
			SelectedIndices.Remove(index);
		}
		Layout.GetLayoutItemByKey(index)?.SetToggle(isChecked);
		SuppressCallback = false;
		UpdateTitle();
	}

	public void SetShowType(ECommonDropDownShowType showType)
	{
		if (ShowType != showType)
		{
			ShowType = showType;
			CalculateDirty = true;
		}
	}

	public void SetOnCloseCall(Action<List<int>> onCloseCall)
	{
		OnCloseCall = onCloseCall;
	}

	public void SetOnItemToggleCall(Action<int, bool> onItemToggleCall)
	{
		OnItemToggleCall = onItemToggleCall;
	}

	public void SetOnOpenCall(Action onOpenCall)
	{
		OnOpenCall = onOpenCall;
	}

	public DropDownItemBase<TData> GetDropDownItemObject(int index)
	{
		RebuildLayoutIfDirty();
		return Layout.GetLayoutItemByIndex(index);
	}

	public DropDownItemBase<TData>[] GetDropDownItemList()
	{
		RebuildLayoutIfDirty();
		return Layout.GetLayoutItemList().ToArray();
	}
}
