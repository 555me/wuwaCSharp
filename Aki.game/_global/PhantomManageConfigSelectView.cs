using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomManageConfigSelectView : UiViewBase
{
	private enum EComponent
	{
		Scroll,
		ClearButton,
		ConfirmButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageConfigSelectView _003C_003E4__this;

		private string _003CgridType_003E5__2;

		private string _003ClayoutItemPath_003E5__3;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageConfigSelectView phantomManageConfigSelectView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003CgridType_003E5__2 = phantomManageConfigSelectView.ViewData.GridType;
					_003ClayoutItemPath_003E5__3 = UiResourceConfig.Instance.GetResourcePath(_003CgridType_003E5__2);
					val = phantomManageConfigSelectView.LoadPrefabAsync(_003ClayoutItemPath_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnCreateAsync_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				if (result == null || !((UnrealObject)result).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("GridType", _003CgridType_003E5__2);
					buffer[1] = ("路径", _003ClayoutItemPath_003E5__3);
					instance.Error((ELogModule)210, (ELogAuthor)76, "动态加载筛选格子失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					AUIBaseActor val2 = (AUIBaseActor)(object)((result is AUIBaseActor) ? result : null);
					phantomManageConfigSelectView.ItemGrid = val2.GetUIItem();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgridType_003E5__2 = null;
				_003ClayoutItemPath_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgridType_003E5__2 = null;
			_003ClayoutItemPath_003E5__3 = null;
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

	protected GenericScrollViewNew<SelectGroup, InventoryDefine.ISelectGroupData>? Scroll;

	private InventoryDefine.ISelectViewData? ViewData;

	private UUIItem? ItemGrid;

	public PhantomManageConfigSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedClear));
		num++;
		span2[num] = (2, new Action(OnClickedConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		ViewData = OpenParam as InventoryDefine.ISelectViewData;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__7))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ItemGrid.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).ContentUIItem), false);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		Func<SelectGroup> gridProxyCreateFunction = InitSelectGroup;
		AActor owner = ((UActorComponent)ItemGrid).GetOwner();
		Scroll = new GenericScrollViewNew<SelectGroup, InventoryDefine.ISelectGroupData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		InventoryDefine.ISelectGroupData[] data = ConvertData();
		Scroll.RefreshByData(data);
	}

	private InventoryDefine.ISelectGroupData[] ConvertData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.ISelectViewData viewData = ViewData;
		int[] ruleIdList = viewData.RuleIdList;
		int filterId = viewData.FilterId;
		Filter value = FilterConfig.Instance.GetFilterConfig(filterId).Value;
		bool isSupportSelectAll = value.IsSupportSelectAll;
		List<InventoryDefine.ISelectGroupData> list = new List<InventoryDefine.ISelectGroupData>();
		int[] array = ruleIdList;
		foreach (int num in array)
		{
			Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(num);
			int[] valueList = ((!viewData.ValueMap.TryGetValue(num, out int[] value2)) ? Array.Empty<int>() : value2);
			InventoryDefine.SelectGroupData selectGroupData = new InventoryDefine.SelectGroupData
			{
				FilterId = filterId,
				FilterRuleId = num,
				HasSelectAll = isSupportSelectAll
			};
			FilterRule value3 = filterRuleConfig.Value;
			selectGroupData.NeedChangeColor = value3.NeedChangeColor;
			selectGroupData.ValueList = valueList;
			InventoryDefine.SelectGroupData item = selectGroupData;
			list.Add(item);
		}
		return list.ToArray();
	}

	private SelectGroup InitSelectGroup()
	{
		return new SelectGroup();
	}

	private Dictionary<int, int[]> GetAllSelectData()
	{
		List<SelectGroup> scrollItemList = Scroll.GetScrollItemList();
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (SelectGroup item in scrollItemList)
		{
			int ruleId = item.GetRuleId();
			int[] selectValueList = item.GetSelectValueList();
			dictionary.Add(ruleId, selectValueList);
		}
		return dictionary;
	}

	private void OnClickedClear()
	{
		foreach (SelectGroup scrollItem in Scroll.GetScrollItemList())
		{
			scrollItem.ResetSelect();
		}
	}

	private void OnClickedConfirm()
	{
		Dictionary<int, int[]> allSelectData = GetAllSelectData();
		ViewData.CallbackConfirm(allSelectData);
		CloseMe();
	}
}
