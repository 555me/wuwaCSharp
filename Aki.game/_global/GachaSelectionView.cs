using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GachaSelectionView : UiViewBase
{
	private enum EComponent
	{
		TitleText,
		TipText,
		SelectionScrollView,
		CurSelectedItem,
		CurSelectedNameText,
		ConfirmBtn,
		SelectionTipText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaSelectionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaSelectionView gachaSelectionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					gachaSelectionView.SelectionScrollView = new GenericScrollViewNew<GachaSelectionItem, GachaPoolData>(gachaSelectionView.GetScrollViewWithScrollbar(2), gachaSelectionView.CreateSelectionItem);
					gachaSelectionView.CurSelectedItem = new SmallItemGrid();
					UniTask val = gachaSelectionView.CurSelectedItem.CreateThenShowByActorAsync(((UActorComponent)gachaSelectionView.GetItem(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				gachaSelectionView.GachaInfo = (gachaSelectionView.OpenParam as GachaSelectionViewData).GachaInfo;
				gachaSelectionView.RefreshSelection();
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

	private ProtoGachaInfo? GachaInfo;

	private GenericScrollViewNew<GachaSelectionItem, GachaPoolData>? SelectionScrollView;

	private GachaPoolData[]? SelectionDataList;

	private SmallItemGrid? CurSelectedItem;

	private int CurSelectedPoolId
	{
		get
		{
			int selectedGridIndex = SelectionScrollView.GetGenericLayout().GetSelectedGridIndex();
			if (SelectionDataList == null || selectedGridIndex < 0 || selectedGridIndex >= SelectionDataList.Length)
			{
				return 0;
			}
			return SelectionDataList[selectedGridIndex].PoolInfo.Id;
		}
	}

	public GachaSelectionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnConfirmBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.GachaSelectionViewRefresh, (Delegate)new Action<ProtoGachaInfo>(OnDataChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.GachaSelectionViewRefresh, (Delegate)new Action<ProtoGachaInfo>(OnDataChange));
	}

	private void OnConfirmBtnClick()
	{
		int curSelectedPoolId = CurSelectedPoolId;
		ReportGachaSelection(curSelectedPoolId);
		GachaController.Instance.GachaUsePoolRequest(GachaInfo.Id, curSelectedPoolId);
		UiManager.Instance.CloseView(EUiViewName.GachaSelectionView);
	}

	private void ReportGachaSelection(int poolId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(poolId);
		if (gachaViewInfo.HasValue)
		{
			double poolEndTimeByPoolId = GachaInfo.GetPoolEndTimeByPoolId(poolId);
			OnConfirmGachaSelectionLogEvent onConfirmGachaSelectionLogEvent = new OnConfirmGachaSelectionLogEvent();
			GachaViewInfo value = gachaViewInfo.Value;
			onConfirmGachaSelectionLogEvent.i_type = value.Type;
			value = gachaViewInfo.Value;
			onConfirmGachaSelectionLogEvent.i_roleid_id = value.ShowIdList()[0];
			onConfirmGachaSelectionLogEvent.i_time_left = ((poolEndTimeByPoolId > 0.0) ? ((int)(poolEndTimeByPoolId - TimeUtil.Instance.GetServerTime())) : 0);
			LogReportController.Instance.LogReport(onConfirmGachaSelectionLogEvent);
		}
	}

	private void OnDataChange(ProtoGachaInfo gachaInfo)
	{
		GachaInfo = gachaInfo;
		RefreshSelection();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private GachaSelectionItem CreateSelectionItem()
	{
		return new GachaSelectionItem
		{
			ToggleCallBack = SelectItemByIndex,
			CanToggleChange = CanToggleChange
		};
	}

	private void SelectItemByIndex(int gridIndex)
	{
		SelectionScrollView?.GetGenericLayout()?.SelectGridProxy(gridIndex);
		OnItemSelect();
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != SelectionScrollView?.GetGenericLayout()?.GetSelectedGridIndex();
	}

	private GachaPoolData[]? CreateSelectionDataList()
	{
		if (GachaInfo == null)
		{
			return null;
		}
		ProtoGachaPoolInfo[] validPoolList = GachaInfo.GetValidPoolList();
		if (validPoolList == null)
		{
			return null;
		}
		GachaPoolData[] array = new GachaPoolData[validPoolList.Length];
		for (int i = 0; i < validPoolList.Length; i++)
		{
			GachaPoolData gachaPoolData = new GachaPoolData(GachaInfo, validPoolList[i]);
			array[i] = gachaPoolData;
		}
		return array;
	}

	private bool CheckPoolListValid()
	{
		ProtoGachaPoolInfo[] validPoolList = GachaInfo.GetValidPoolList();
		if (validPoolList == null || SelectionDataList == null)
		{
			return false;
		}
		return validPoolList.Length == SelectionDataList.Length;
	}

	private void RefreshSelection()
	{
		int lastSelectedPoolId;
		if (SelectionScrollView != null)
		{
			SelectionDataList = CreateSelectionDataList();
			if (SelectionDataList != null && SelectionDataList.Length != 0)
			{
				lastSelectedPoolId = CurSelectedPoolId;
				SelectionScrollView.RefreshByData(SelectionDataList, AfterRefreshSelection);
			}
		}
		void AfterRefreshSelection()
		{
			if (!CheckPoolListValid())
			{
				RefreshSelection();
			}
			else
			{
				int usePoolId = ((lastSelectedPoolId > 0) ? lastSelectedPoolId : GachaInfo.UsePoolId);
				int num = 0;
				if (usePoolId > 0)
				{
					num = Array.FindIndex(SelectionDataList, (GachaPoolData data) => data.PoolInfo.Id == usePoolId);
					if (num < 0)
					{
						num = 0;
					}
				}
				SelectionScrollView.GetGenericLayout().SelectGridProxy(num);
				OnItemSelect();
			}
		}
	}

	private void OnItemSelect()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int selectedGridIndex = SelectionScrollView.GetGenericLayout().GetSelectedGridIndex();
		int id = SelectionDataList[selectedGridIndex].PoolInfo.Id;
		GachaViewInfo value = GachaConfig.Instance.GetGachaViewInfo(id).Value;
		int num = value.ShowIdList()[0];
		int type = value.Type;
		Nullable gachaViewTypeConfig = GachaConfig.Instance.GetGachaViewTypeConfig(type);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		GachaViewTypeInfo value2 = gachaViewTypeConfig.Value;
		instance.SetLocalTextNew(text, value2.OptionalTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(1);
		value2 = gachaViewTypeConfig.Value;
		instance2.SetLocalTextNew(text2, value2.OptionalDesc);
		if (GachaModel.Instance.IsRolePool((GachaDefine.EGachaViewType)type))
		{
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(num);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(4);
			RoleInfo value3 = roleInfoById.Value;
			instance3.SetLocalTextNew(text3, value3.Name);
			CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
			{
				Data = null,
				ItemConfigId = num
			};
			CurSelectedItem.Apply(parameters);
		}
		else
		{
			Nullable weaponItemConfig = InventoryConfig.Instance.GetWeaponItemConfig(num);
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text4 = GetText(4);
			WeaponConf value4 = weaponItemConfig.Value;
			instance4.SetLocalTextNew(text4, value4.WeaponName);
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = null,
				ItemConfigId = num
			};
			CurSelectedItem.Apply(parameters2);
		}
		bool flag = GachaInfo.UsePoolId == id;
		string textStringId = (flag ? "Text_GachaOptionalText1_Text" : "Text_GachaOptionalText2_Text");
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!flag);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), textStringId);
	}
}
