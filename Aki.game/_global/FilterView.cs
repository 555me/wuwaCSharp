using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

public class FilterView : UiViewBase
{
	private enum ECompDefine
	{
		Scroll,
		ClearButton,
		ConfirmButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnCreateAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FilterView _003C_003E4__this;

		private FilterResultData _003CresultData_003E5__2;

		private string _003ClayoutItemPath_003E5__3;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterView filterView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003CresultData_003E5__2 = FilterModel.Instance.GetFilterResultData(filterView.ViewData.UniqueId);
					Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(_003CresultData_003E5__2.ConfigId);
					UiResourceConfig instance = UiResourceConfig.Instance;
					Filter value = filterConfig.Value;
					_003ClayoutItemPath_003E5__3 = instance.GetResourcePath(value.GridType);
					val = filterView.LoadPrefabAsync(_003ClayoutItemPath_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003COnCreateAsync_003Ed__9>(ref val, ref this);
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
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("配置项id", _003CresultData_003E5__2.ConfigId);
					buffer[1] = ("路径", _003ClayoutItemPath_003E5__3);
					instance2.Error((ELogModule)210, (ELogAuthor)10, "动态加载筛选格子失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					AUIBaseActor val2 = (AUIBaseActor)(object)((result is AUIBaseActor) ? result : null);
					filterView.LayoutItem = val2.GetUIItem();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CresultData_003E5__2 = null;
				_003ClayoutItemPath_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CresultData_003E5__2 = null;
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

	protected GenericScrollView<FilterGroup>? Scroll;

	private FilterViewData? ViewData;

	private UUIItem? LayoutItem;

	public FilterView(UiViewInfo viewInfo)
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
		span2[num] = (1, new Action(ResetView));
		num++;
		span2[num] = (2, new Action(SaveDataAndCloseView));
		BtnBindInfo = list2;
	}

	private void ResetView()
	{
		foreach (FilterGroup scrollItem in Scroll.GetScrollItemList())
		{
			scrollItem.ResetTempFilterDataMap();
			scrollItem.RefreshGroupItem();
			scrollItem.RefreshSelectAllToggleState();
		}
	}

	private void SaveDataAndCloseView()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		foreach (KeyValuePair<object, FilterGroup> item in Scroll.GetScrollItemMap())
		{
			Dictionary<int, string> tempFilterDataMap = item.Value.GetTempFilterDataMap();
			filterResultData.SetSelectRuleData((FilterDefine.EFilterType)item.Key, tempFilterDataMap);
		}
		ViewData.ConfirmFunction?.Invoke();
		CloseMe();
	}

	protected override void OnBeforeCreate()
	{
		ViewData = OpenParam as FilterViewData;
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__9))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		LayoutItem.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).ContentUIItem), false);
		InitFilter();
	}

	private ILayoutItem<FilterGroup> InitFilterGroup(object ruleId, UUIItem uiItem, int index)
	{
		FilterGroup filterGroup = new FilterGroup(uiItem);
		filterGroup.ShowTemp((int)ruleId, ViewData.UniqueId);
		FilterDefine.EFilterType filterType = filterGroup.GetFilterType();
		return new LayoutItem<FilterGroup>
		{
			Key = filterType,
			Value = filterGroup
		};
	}

	protected override void OnBeforeDestroy()
	{
		Scroll.ClearChildren();
	}

	private void InitFilter()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Scroll = new GenericScrollView<FilterGroup>(GetScrollViewWithScrollbar(0), InitFilterGroup, LayoutItem);
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId);
		GenericScrollView<FilterGroup>? scroll = Scroll;
		Filter value = filterConfig.Value;
		scroll.RefreshByData(value.RuleList());
	}
}
