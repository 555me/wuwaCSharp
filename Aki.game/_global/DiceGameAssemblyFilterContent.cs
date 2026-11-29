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

internal sealed class DiceGameAssemblyFilterContent : UiPanelBase
{
	private class EComponents
	{
		public const int ScrollView = 1;

		public const int GroupItem = 2;

		public const int BtnReset = 3;

		public const int BtnConfirm = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameAssemblyFilterContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameAssemblyFilterContent CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals10.ResetButton = new ButtonItem();
					CS_0024_003C_003E8__locals10.ConfirmButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals10.ResetButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals10.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals10.ResetButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals10.Reset();
				});
				CS_0024_003C_003E8__locals10.ConfirmButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals10.OnConfirm?.Invoke();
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

	internal Action? OnConfirm;

	private GenericScrollViewNew<DiceGameAssemblyFilterGroup, DiceGameAssemblyFilterGroupData>? Groups;

	private ButtonItem? ResetButton;

	private ButtonItem? ConfirmButton;

	private FilterViewData? ViewData;

	private readonly Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> Selected = new Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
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
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<DiceGameAssemblyFilterGroup> gridProxyCreateFunction = () => new DiceGameAssemblyFilterGroup();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Groups = new GenericScrollViewNew<DiceGameAssemblyFilterGroup, DiceGameAssemblyFilterGroupData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Open(FilterViewData viewData)
	{
		if (ViewData == viewData)
		{
			return;
		}
		ViewData = viewData;
		Selected.Clear();
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(viewData.UniqueId);
		if (filterResultData != null)
		{
			foreach (var (key, dictionary2) in filterResultData.GetSelectRuleData())
			{
				Selected[key] = new Dictionary<int, string>(dictionary2);
			}
		}
		RefreshGroups();
	}

	internal void SetInteractive(bool interactive)
	{
		ResetButton?.SetEnableClick(interactive);
		ConfirmButton?.SetEnableClick(interactive);
	}

	internal void Reset()
	{
		foreach (Dictionary<int, string> value in Selected.Values)
		{
			value.Clear();
		}
		RefreshGroups();
	}

	internal Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> GetSelection()
	{
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> dictionary = new Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>();
		foreach (var (key, dictionary3) in Selected)
		{
			dictionary[key] = new Dictionary<int, string>(dictionary3);
		}
		return dictionary;
	}

	internal static void ApplySelection(FilterViewData viewData, Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> selection)
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(viewData.UniqueId);
		if (filterResultData == null)
		{
			return;
		}
		foreach (var (filterType, filterIdSet) in selection)
		{
			filterResultData.SetSelectRuleData(filterType, filterIdSet);
		}
		viewData.ConfirmFunction?.Invoke();
	}

	internal void Close()
	{
		ViewData = null;
	}

	private void RefreshGroups()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		if (ViewData == null)
		{
			return;
		}
		List<DiceGameAssemblyFilterGroupData> list = new List<DiceGameAssemblyFilterGroupData>();
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Nullable val = ((filterResultData == null) ? ((Nullable)null) : FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId));
		if (filterResultData != null && val.HasValue)
		{
			Filter value = val.Value;
			int[] array = value.RuleList();
			foreach (int num in array)
			{
				Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(num);
				if (!filterRuleConfig.HasValue)
				{
					continue;
				}
				FilterRule value2 = filterRuleConfig.Value;
				FilterDefine.EFilterType filterType = (FilterDefine.EFilterType)value2.FilterType;
				if (!Selected.TryGetValue(filterType, out Dictionary<int, string> value3))
				{
					value3 = (Selected[filterType] = new Dictionary<int, string>());
				}
				List<DiceGameAssemblyFilterChoice> list2 = new List<DiceGameAssemblyFilterChoice>();
				foreach (FilterItemData item in FilterModel.Instance.GetFilterItemDataList(num, filterResultData.ConfigId) ?? new List<FilterItemData>())
				{
					list2.Add(new DiceGameAssemblyFilterChoice(item.FilterId, item.Content ?? string.Empty, value3));
				}
				value2 = filterRuleConfig.Value;
				list.Add(new DiceGameAssemblyFilterGroupData(filterType, value2.Title, list2));
			}
		}
		Groups?.RefreshByData(list);
	}
}
