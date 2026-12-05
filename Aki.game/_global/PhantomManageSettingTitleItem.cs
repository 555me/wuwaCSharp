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
using FilterDefine;
using UnrealEngine;

public class PhantomManageSettingTitleItem : GridProxyAbstract<InventoryDefine.IManageConfigTitleItemData>, IStaticVariableResetter
{
	private enum EComponent
	{
		TextName,
		LayoutGrid
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshAsync(obj.data, obj.isSelected, obj.gridIndex);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val2, ref this);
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

		public PhantomManageSettingTitleItem _003C_003E4__this;

		public InventoryDefine.IManageConfigTitleItemData data;

		public bool isSelected;

		public int gridIndex;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLayoutAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int ruleId;

		public PhantomManageSettingTitleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageSettingTitleItem phantomManageSettingTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					FilterRule value = FilterConfig.Instance.GetFilterRuleConfig(ruleId).Value;
					int filterType = value.FilterType;
					phantomManageSettingTitleItem.GridType = InventoryDefine.recFilterRuleToGirdType[(FilterDefine.EFilterType)filterType];
					string resourceId = ((phantomManageSettingTitleItem.GridType == InventoryDefine.ESettingGridType.Small) ? "UiItem_Inventory_EchoSetGroup02_Prefab" : "UiItem_Inventory_EchoSetGroup04_Prefab");
					phantomManageSettingTitleItem.ItemLayout = new SettingGridLayout(ruleId, phantomManageSettingTitleItem.GridType);
					phantomManageSettingTitleItem.ItemLayout.CallbackOnClicked = phantomManageSettingTitleItem.OnClickedGrid;
					UUIVerticalLayout verticalLayout = phantomManageSettingTitleItem.GetVerticalLayout(1);
					UniTask val = phantomManageSettingTitleItem.ItemLayout.CreateThenShowByResourceIdAsync(resourceId, ((ULGUIBehaviour)verticalLayout).GetRootComponent());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayoutAsync_003Ed__18>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageSettingTitleItem _003C_003E4__this;

		public InventoryDefine.IManageConfigTitleItemData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageSettingTitleItem phantomManageSettingTitleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomManageSettingTitleItem.Data = data;
					phantomManageSettingTitleItem.RrefreshTitle();
					UniTask val = phantomManageSettingTitleItem.RefreshByViewModelAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshByViewModelAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageSettingTitleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageSettingTitleItem phantomManageSettingTitleItem = _003C_003E4__this;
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
						goto IL_00ec;
					}
					if (phantomManageSettingTitleItem.ItemLayout != null)
					{
						goto IL_008a;
					}
					val2 = phantomManageSettingTitleItem.InitLayoutAsync(phantomManageSettingTitleItem.Data.FilterRuleId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByViewModelAsync_003Ed__13>(ref val, ref this);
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
				goto IL_008a;
				IL_00ec:
				val.GetResult();
				goto end_IL_000e;
				IL_008a:
				InventoryDefine.IManageConfigSettingGridData[] gridData = phantomManageSettingTitleItem.GetGridData();
				val2 = phantomManageSettingTitleItem.ItemLayout.RefreshAsync(gridData);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByViewModelAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_00ec;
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

	private InventoryDefine.IManageConfigTitleItemData? Data;

	public static PhantomManageConfigViewModel? ViewModel;

	private InventoryDefine.ESettingGridType GridType = InventoryDefine.ESettingGridType.Small;

	private SettingGridLayout? ItemLayout;

	static PhantomManageSettingTitleItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ViewModel = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ViewModel = null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ViewModel.Bind(OnViewModelUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
	}

	private void OnViewModelUpdate(EPhantomManageConfigViewData data)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		switch (data)
		{
		case EPhantomManageConfigViewData.SelectConfig:
			UniTaskExtensions.Forget(RefreshByViewModelAsync());
			break;
		case EPhantomManageConfigViewData.EditState:
			UniTaskExtensions.Forget(RefreshByViewModelAsync());
			break;
		case EPhantomManageConfigViewData.EditData:
			UniTaskExtensions.Forget(RefreshByViewModelAsync());
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__12))]
	public override UniTask RefreshAsync(InventoryDefine.IManageConfigTitleItemData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshByViewModelAsync_003Ed__13))]
	public UniTask RefreshByViewModelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByViewModelAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByViewModelAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(InventoryDefine.IManageConfigTitleItemData data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass14_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.data = data;
		CS_0024_003C_003E8__locals5.isSelected = isSelected;
		CS_0024_003C_003E8__locals5.gridIndex = gridIndex;
		UiAsyncTask task = new UiAsyncTask("RefreshAsync", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass14_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	private void RrefreshTitle()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(Data.FilterRuleId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		FilterRule value = filterRuleConfig.Value;
		instance.SetLocalTextNew(text, value.Title);
	}

	public void RefreshByView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshByViewModelAsync());
	}

	public override object GetKey(InventoryDefine.IManageConfigTitleItemData data, int displayIndex)
	{
		return data.FilterRuleId;
	}

	[AsyncStateMachine(typeof(_003CInitLayoutAsync_003Ed__18))]
	private UniTask InitLayoutAsync(int ruleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayoutAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ruleId = ruleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayoutAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedGrid(InventoryDefine.IManageConfigSettingGridData data, bool isAdd)
	{
		if (GridType == InventoryDefine.ESettingGridType.Small)
		{
			ViewModel.SetEditDataById(data.RuleId, data.Value, isAdd);
		}
		else if (isAdd)
		{
			InventoryDefine.ISelectViewData selectViewData = GetSelectViewData(data);
			UiManager.Instance.OpenView(EUiViewName.PhantomManageConfigSelectView, selectViewData);
		}
		else
		{
			ViewModel.SetEditDataById(data.RuleId, data.Value, isAdd: false);
		}
	}

	private void OnSelectViewConfirm(Dictionary<int, int[]> selection)
	{
		foreach (KeyValuePair<int, int[]> item in selection)
		{
			ViewModel.SetEditDataByIdList(item.Key, item.Value);
		}
	}

	private InventoryDefine.ISelectViewData GetSelectViewData(InventoryDefine.IManageConfigSettingGridData data)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int[]> editDataByRuleId = ViewModel.GetEditDataByRuleId(data.RuleId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(Data.FilterId);
		InventoryDefine.SelectViewData selectViewData = new InventoryDefine.SelectViewData();
		Filter value = filterConfig.Value;
		selectViewData.GridType = value.GridType;
		selectViewData.FilterId = Data.FilterId;
		selectViewData.RuleIdList = new int[1] { data.RuleId };
		selectViewData.ValueMap = editDataByRuleId;
		selectViewData.CallbackConfirm = OnSelectViewConfirm;
		return selectViewData;
	}

	private InventoryDefine.IManageConfigSettingGridData[] GetGridData()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int filterRuleId = Data.FilterRuleId;
		PhantomManageConfigData selectConfig = ViewModel.GetSelectConfig();
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(filterRuleId);
		FilterRule value = filterRuleConfig.Value;
		int[] array = value.IdList();
		bool editState = ViewModel.GetEditState();
		int[] array2 = Array.Empty<int>();
		Dictionary<int, int[]> editDataByRuleId = ViewModel.GetEditDataByRuleId(filterRuleId);
		int[] value2;
		if (editDataByRuleId == null || !editState)
		{
			array2 = selectConfig.GetValueListByRuleId(filterRuleId);
		}
		else if (editDataByRuleId.TryGetValue(filterRuleId, out value2))
		{
			array2 = value2;
		}
		bool flag = array2.Length == 0;
		value = filterRuleConfig.Value;
		int filterType = value.FilterType;
		InventoryDefine.ESettingGridType eSettingGridType = InventoryDefine.recFilterRuleToGirdType[(FilterDefine.EFilterType)filterType];
		List<InventoryDefine.IManageConfigSettingGridData> list = new List<InventoryDefine.IManageConfigSettingGridData>();
		bool isEmpty = !editState & flag;
		bool isAdd = (eSettingGridType == InventoryDefine.ESettingGridType.Big) & editState;
		InventoryDefine.ManageConfigSettingGridData item = new InventoryDefine.ManageConfigSettingGridData
		{
			IsFirst = true,
			IsEmpty = isEmpty,
			IsAdd = isAdd,
			IsSelect = false,
			IsEditing = editState,
			RuleId = filterRuleId,
			Value = 0
		};
		list.Add(item);
		int[] array3 = array;
		foreach (int value3 in array3)
		{
			bool isSelect = Array.IndexOf(array2, value3) >= 0;
			InventoryDefine.ManageConfigSettingGridData item2 = new InventoryDefine.ManageConfigSettingGridData
			{
				IsFirst = false,
				IsEmpty = false,
				IsAdd = false,
				IsSelect = isSelect,
				IsEditing = editState,
				RuleId = filterRuleId,
				Value = value3
			};
			list.Add(item2);
		}
		return list.ToArray();
	}
}
