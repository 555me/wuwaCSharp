using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponEquipView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		CaptionItem,
		ContrastToggle,
		WeaponMultiTemplateScrollView,
		WeaponCountText,
		SortFilterItem,
		DecomposeButton,
		PaddingItem,
		CurEquipWeaponTipRootItem,
		CurEquipWeaponTipItem,
		CurSelectedWeaponTipRootItem,
		CurSelectedWeaponTipItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEquipCurSelectedWeaponAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponEquipView _003C_003E4__this;

		private PinballActivityData _003CactivityData_003E5__2;

		private int _003CroleId_003E5__3;

		private int _003ColdCurEquipWeaponIncId_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponEquipView pinballWeaponEquipView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fb;
				}
				if (pinballWeaponEquipView.CurSelectedWeaponTipData != null)
				{
					_003CactivityData_003E5__2 = pinballWeaponEquipView.Data?.ActivityData;
					if (_003CactivityData_003E5__2 != null)
					{
						PinballRoleDataBase pinballRoleDataBase = pinballWeaponEquipView.Data?.RoleData;
						if (pinballRoleDataBase != null)
						{
							_003CroleId_003E5__3 = pinballRoleDataBase.GetId();
							int incId = pinballWeaponEquipView.CurSelectedWeaponTipData.WeaponData.IncId;
							_003ColdCurEquipWeaponIncId_003E5__4 = pinballWeaponEquipView.GetCurEquipWeaponIncId();
							val = PinballController.Instance.PinballWeaponWearRequestAsync(_003CactivityData_003E5__2.Id, _003CroleId_003E5__3, incId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEquipCurSelectedWeaponAsync_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_00fb;
						}
					}
				}
				goto end_IL_000e;
				IL_00fb:
				val.GetResult();
				int roleWeaponMaxQuality = _003CactivityData_003E5__2.GetRoleWeaponMaxQuality(_003CroleId_003E5__3);
				pinballWeaponEquipView.Data?.ActivityData.UpdateRoleWeaponRedDot();
				int roleWeaponMaxQuality2 = _003CactivityData_003E5__2.GetRoleWeaponMaxQuality(_003CroleId_003E5__3);
				int curEquipWeaponIncId = pinballWeaponEquipView.GetCurEquipWeaponIncId();
				PinballWeaponMultiTemplateGridData gridDataByWeaponIncId = pinballWeaponEquipView.GetGridDataByWeaponIncId(_003ColdCurEquipWeaponIncId_003E5__4);
				if (gridDataByWeaponIncId != null)
				{
					pinballWeaponEquipView.UpdateWeaponGridDataIsCurRoleEquip(gridDataByWeaponIncId);
				}
				PinballWeaponMultiTemplateGridData gridDataByWeaponIncId2 = pinballWeaponEquipView.GetGridDataByWeaponIncId(curEquipWeaponIncId);
				if (gridDataByWeaponIncId2 != null)
				{
					pinballWeaponEquipView.UpdateWeaponGridDataIsCurRoleEquip(gridDataByWeaponIncId2);
				}
				pinballWeaponEquipView.UpdateCurEquipWeaponTipData();
				pinballWeaponEquipView.UpdateCurSelectedWeaponTipData();
				pinballWeaponEquipView.RefreshCurEquipWeaponTip();
				pinballWeaponEquipView.RefreshCurSelectedWeaponTip();
				pinballWeaponEquipView.RefreshGridByWeaponIncId(_003ColdCurEquipWeaponIncId_003E5__4);
				pinballWeaponEquipView.RefreshGridByWeaponIncId(curEquipWeaponIncId);
				if (roleWeaponMaxQuality != roleWeaponMaxQuality2)
				{
					pinballWeaponEquipView.RefreshGridsByQuality(roleWeaponMaxQuality);
					pinballWeaponEquipView.RefreshGridsByQuality(roleWeaponMaxQuality2);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CactivityData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CactivityData_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponEquipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponEquipView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals20.Data = CS_0024_003C_003E8__locals20.OpenParam as IPinballWeaponEquipViewData;
					CS_0024_003C_003E8__locals20.CurEquipWeaponTipItem = new PinballWeaponEquipTipItem();
					CS_0024_003C_003E8__locals20.CurSelectedWeaponTipItem = new PinballWeaponEquipTipItem();
					CS_0024_003C_003E8__locals20.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals20.FilterSortEntrance = new FilterSortEntrance<IMultiTemplateGridData>(CS_0024_003C_003E8__locals20.GetItem(4), (List<IMultiTemplateGridData> dataList, bool isOutSideChange, EFilterSortType operationType) =>
					{
						CS_0024_003C_003E8__locals20.OnSortResult(dataList, isOutSideChange, operationType);
					});
					CS_0024_003C_003E8__locals20.Capacity = PinballModel.Instance.GetPinballWeaponPackageCapacity();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						CS_0024_003C_003E8__locals20.CurEquipWeaponTipItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(8)).GetOwner()),
						CS_0024_003C_003E8__locals20.CurSelectedWeaponTipItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(10)).GetOwner()),
						CS_0024_003C_003E8__locals20.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals20.CurEquipWeaponTipItem.SetLockToggleShowState(bShow: false);
				CS_0024_003C_003E8__locals20.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals20.OnClickClose);
				CS_0024_003C_003E8__locals20.WeaponMultiTemplateScrollView = new MultiTemplateScrollView(CS_0024_003C_003E8__locals20.GetMultiTemplateScrollViewComponent(2));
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

	private int SelectedIndex = -1;

	private PinballWeaponMultiTemplateGridData SelectedGridData;

	private IPinballWeaponEquipViewData Data;

	private bool IsContrastEnabled;

	private int Capacity;

	protected List<IMultiTemplateGridData> GridDataList = new List<IMultiTemplateGridData>();

	protected List<IMultiTemplateGridData> CanEquipWeaponGridDataList = new List<IMultiTemplateGridData>();

	protected List<IMultiTemplateGridData> CanNotEquipWeaponGridDataList = new List<IMultiTemplateGridData>();

	protected List<IMultiTemplateGridData> AllWeaponGridDataList = new List<IMultiTemplateGridData>();

	protected IPinballWeaponEquipTipItemData CurSelectedWeaponTipData;

	protected IPinballWeaponEquipTipItemData CurEquipWeaponTipData;

	protected PinballWeaponEquipTipItem CurEquipWeaponTipItem;

	protected PinballWeaponEquipTipItem CurSelectedWeaponTipItem;

	protected MultiTemplateScrollView WeaponMultiTemplateScrollView;

	protected PopupCaptionItem CaptionItem;

	protected FilterSortEntrance<IMultiTemplateGridData> FilterSortEntrance;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickContrastToggle));
		num++;
		span2[num] = (5, new Action(OnClickDecomposeButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__19))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.OnPinballWeaponLockChanged, OnPinballWeaponLockChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, bool>(EEventName.OnPinballWeaponLockChanged, OnPinballWeaponLockChanged);
	}

	protected override void OnBeforeShow()
	{
		int num = 0;
		if (SelectedGridData != null)
		{
			num = SelectedGridData.Data.WeaponData.IncId;
			SelectedGridData = null;
		}
		UpdateWeaponGridDataList();
		FilterSortEntrance.UpdateData(EFilterSortGroupId.PinballWeaponEquip, AllWeaponGridDataList);
		int num2 = -1;
		if (num > 0)
		{
			num2 = GetGridIndexByWeaponIncId(num);
		}
		if (num2 < 0)
		{
			num2 = 1;
		}
		SetSelectedGridData(num2);
		UpdateCurSelectedWeaponTipData();
		UpdateCurEquipWeaponTipData();
		RefreshGrids();
		RefreshCurSelectedWeaponTip();
		RefreshCurEquipWeaponTip();
		RefreshCurEquipWeaponTipShowState();
		RefreshWeaponCountText();
	}

	protected override void OnAfterShow()
	{
		CheckToShowOverCapacityConfirm();
	}

	private void UpdateWeaponGridDataList()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		AllWeaponGridDataList.Clear();
		List<PinballWeaponData> weaponDataAll = Data.ActivityData.GetWeaponDataAll();
		PinballRoleConfig config = Data.RoleData.GetConfig();
		int id = config.Id;
		int personWeaponType = config.PersonWeaponType;
		int weaponType = config.WeaponType;
		PinballModel instance = PinballModel.Instance;
		foreach (PinballWeaponData item2 in weaponDataAll)
		{
			bool canEquip = instance.CheckWeaponCanEquip(item2, weaponType, personWeaponType);
			bool isCurRoleEquip = item2.RoleId == id;
			PinballWeaponMultiTemplateGridData item = new PinballWeaponMultiTemplateGridData(BuildWeaponGridData(item2, canEquip, isCurRoleEquip));
			AllWeaponGridDataList.Add(item);
		}
	}

	protected void UpdateGridData(List<IMultiTemplateGridData> sortDataList)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		GridDataList.Clear();
		CanEquipWeaponGridDataList.Clear();
		CanNotEquipWeaponGridDataList.Clear();
		foreach (IMultiTemplateGridData sortData in sortDataList)
		{
			if ((sortData.Data as IPinballItemSyncWeaponGridViewData).CanEquip)
			{
				CanEquipWeaponGridDataList.Add(sortData);
			}
			else
			{
				CanNotEquipWeaponGridDataList.Add(sortData);
			}
		}
		PinballRoleConfig config = Data.RoleData.GetConfig();
		int weaponType = config.WeaponType;
		Nullable pinballWeaponTypeConfigById = PinballConfig.Instance.GetPinballWeaponTypeConfigById(weaponType);
		PinballWeaponEquipTitleItemData pinballWeaponEquipTitleItemData = new PinballWeaponEquipTitleItemData();
		PinballWeaponType value = pinballWeaponTypeConfigById.Value;
		pinballWeaponEquipTitleItemData.TypeIconPath = value.Icon;
		value = pinballWeaponTypeConfigById.Value;
		pinballWeaponEquipTitleItemData.DescTextData = new TableTextArgNew("Pinball_Weapon_SelectInfo01", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null)));
		pinballWeaponEquipTitleItemData.CanEquip = true;
		PinballWeaponEquipTitleGridData item = new PinballWeaponEquipTitleGridData(pinballWeaponEquipTitleItemData);
		GridDataList.Add(item);
		GridDataList.AddRange(CanEquipWeaponGridDataList);
		if (CanNotEquipWeaponGridDataList.Count != 0)
		{
			PinballWeaponEquipTitleGridData item2 = new PinballWeaponEquipTitleGridData(new PinballWeaponEquipTitleItemData
			{
				TypeIconPath = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity33/CatapultStory/OutSide/SP_IconTitle02.SP_IconTitle02",
				DescTextData = new TableTextArgNew("Pinball_Weapon_SelectInfo02"),
				CanEquip = false
			});
			GridDataList.Add(item2);
			GridDataList.AddRange(CanNotEquipWeaponGridDataList);
		}
	}

	protected void UpdateWeaponGridDataIsCurRoleEquip(PinballWeaponMultiTemplateGridData weaponGridData)
	{
		IPinballItemSyncWeaponGridViewData data = weaponGridData.Data;
		data.IsCurRoleEquip = data.WeaponData.RoleId == Data?.RoleData.GetId();
	}

	protected void SetSelectedGridData(int index)
	{
		if (index >= 0 && index < GridDataList.Count)
		{
			PinballWeaponMultiTemplateGridData selectedGridData = SelectedGridData;
			if (selectedGridData != null)
			{
				selectedGridData.Data.IsSelected = false;
			}
			SelectedIndex = index;
			SelectedGridData = GridDataList[index] as PinballWeaponMultiTemplateGridData;
			SelectedGridData.Data.IsSelected = true;
			UpdateCurSelectedWeaponTipData();
		}
	}

	protected void UpdateCurSelectedWeaponTipData()
	{
		if (SelectedGridData != null)
		{
			bool canEquip = SelectedGridData.Data.CanEquip;
			EPinballWeaponEquipState state = EPinballWeaponEquipState.CanNotEquip;
			if (canEquip)
			{
				state = ((SelectedGridData.Data.WeaponData.IncId == GetCurEquipWeaponIncId()) ? EPinballWeaponEquipState.IsEquipped : EPinballWeaponEquipState.CanEquip);
			}
			PinballWeaponEquipTipItemData curSelectedWeaponTipData = new PinballWeaponEquipTipItemData
			{
				WeaponData = SelectedGridData.Data.WeaponData,
				ShowButton = true,
				State = state,
				ConfirmDelegate = OnClickEquipButton
			};
			CurSelectedWeaponTipData = curSelectedWeaponTipData;
		}
	}

	protected void UpdateCurEquipWeaponTipData()
	{
		PinballRoleDataBase pinballRoleDataBase = Data?.RoleData;
		if (pinballRoleDataBase != null)
		{
			PinballWeaponData weaponData = pinballRoleDataBase.GetWeaponData();
			if (weaponData != null)
			{
				PinballWeaponEquipTipItemData curEquipWeaponTipData = new PinballWeaponEquipTipItemData
				{
					WeaponData = weaponData,
					ShowButton = false,
					State = EPinballWeaponEquipState.IsEquipped
				};
				CurEquipWeaponTipData = curEquipWeaponTipData;
			}
		}
	}

	public void RefreshGrids()
	{
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(GridDataList);
		multiTemplateScrollViewRefreshContext.PlayGridAnim = true;
		WeaponMultiTemplateScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	public void RefreshCurSelectedWeaponTip()
	{
		if (CurSelectedWeaponTipData != null)
		{
			CurSelectedWeaponTipItem?.Refresh(CurSelectedWeaponTipData);
		}
	}

	public void RefreshCurEquipWeaponTip()
	{
		if (CurEquipWeaponTipData != null)
		{
			CurEquipWeaponTipItem?.Refresh(CurEquipWeaponTipData);
		}
	}

	public void RefreshCurEquipWeaponTipShowState()
	{
		if (CurEquipWeaponTipData != null)
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(IsContrastEnabled);
			}
		}
	}

	public void RefreshWeaponCountText()
	{
		int count = AllWeaponGridDataList.Count;
		UUIText text = GetText(3);
		LguiUtil.Instance.SetLocalTextNew(text, "Pinball_Weapon_SelectInfo03", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, Capacity }));
	}

	public void SelectGrid(int index)
	{
		int selectedIndex = SelectedIndex;
		if (selectedIndex == index)
		{
			return;
		}
		SetSelectedGridData(index);
		if (selectedIndex != -1)
		{
			ISyncGridProxy syncGridProxy = WeaponMultiTemplateScrollView?.GetProxyByGridIndex(selectedIndex);
			if (syncGridProxy != null)
			{
				((PinballItemSyncWeaponGridView)syncGridProxy).RefreshToggleState(bJumpToEnd: false);
			}
		}
		if (WeaponMultiTemplateScrollView?.GetProxyByGridIndex(index) is PinballItemSyncWeaponGridView pinballItemSyncWeaponGridView)
		{
			pinballItemSyncWeaponGridView.RefreshToggleState(bJumpToEnd: false);
		}
		RefreshCurSelectedWeaponTip();
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	public void EquipCurSelectedWeapon()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("EquipCurSelectedWeapon", EquipCurSelectedWeaponAsync);
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	public void OpenReplaceConfirmView()
	{
		PinballWeaponData pinballWeaponData = CurSelectedWeaponTipData?.WeaponData;
		if (pinballWeaponData != null && pinballWeaponData.RoleId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PinballWeaponReplaceConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				EquipCurSelectedWeapon();
			};
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(pinballWeaponData.Name, (string)null);
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(PinballModel.Instance.GetRoleNameByPinballRoleId(pinballWeaponData.RoleId), (string)null);
			confirmBoxDataNew.TextArgs = new string[2] { localTextNew, localTextNew2 };
			PinballController.Instance.OpenPinballSmallConfirmBoxView(confirmBoxDataNew);
		}
	}

	[AsyncStateMachine(typeof(_003CEquipCurSelectedWeaponAsync_003Ed__38))]
	public UniTask EquipCurSelectedWeaponAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEquipCurSelectedWeaponAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEquipCurSelectedWeaponAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshGridsByQuality(int quality)
	{
		if (quality <= 0)
		{
			return;
		}
		for (int i = 0; i < GridDataList.Count; i++)
		{
			if (GridDataList[i].GetTemplateIndex() == 1 && (GridDataList[i] as PinballWeaponMultiTemplateGridData).Data.WeaponData.Quality == quality)
			{
				RefreshGridByIndex(i);
			}
		}
	}

	private void RefreshGridByWeaponIncId(int weaponIncId)
	{
		if (weaponIncId > 0)
		{
			int gridIndexByWeaponIncId = GetGridIndexByWeaponIncId(weaponIncId);
			if (gridIndexByWeaponIncId >= 0)
			{
				RefreshGridByIndex(gridIndexByWeaponIncId);
			}
		}
	}

	private void RefreshGridByIndex(int gridIndex)
	{
		if (gridIndex >= 0)
		{
			WeaponMultiTemplateScrollView?.RefreshProxyDirectly(gridIndex);
		}
	}

	private int GetCurEquipWeaponIncId()
	{
		PinballRoleDataBase pinballRoleDataBase = Data?.RoleData;
		if (pinballRoleDataBase == null)
		{
			return 0;
		}
		return pinballRoleDataBase.GetWeaponData()?.IncId ?? 0;
	}

	private PinballWeaponMultiTemplateGridData GetGridDataByWeaponIncId(int weaponIncId)
	{
		foreach (IMultiTemplateGridData gridData in GridDataList)
		{
			if (gridData.GetTemplateIndex() == 1)
			{
				PinballWeaponMultiTemplateGridData pinballWeaponMultiTemplateGridData = gridData as PinballWeaponMultiTemplateGridData;
				if (pinballWeaponMultiTemplateGridData.Data.WeaponData.IncId == weaponIncId)
				{
					return pinballWeaponMultiTemplateGridData;
				}
			}
		}
		return null;
	}

	private int GetGridIndexByWeaponIncId(int weaponIncId)
	{
		for (int i = 0; i < GridDataList.Count; i++)
		{
			if (GridDataList[i].GetTemplateIndex() == 1 && (GridDataList[i] as PinballWeaponMultiTemplateGridData).Data.WeaponData.IncId == weaponIncId)
			{
				return i;
			}
		}
		return -1;
	}

	private IPinballItemSyncWeaponGridViewData BuildWeaponGridData(PinballWeaponData weaponData, bool canEquip, bool isCurRoleEquip)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PinballWeaponConfig value = PinballConfig.Instance.GetPinballWeaponConfigById(weaponData.Id).Value;
		int qualityId = value.QualityId;
		return new PinballItemSyncWeaponGridViewData
		{
			WeaponData = weaponData,
			IsSelected = false,
			CanEquip = canEquip,
			IsCurRoleEquip = isCurRoleEquip,
			QualityId = qualityId,
			OnStateChangeDelegate = OnWeaponGridStateChange,
			RoleId = Data.RoleData.GetId()
		};
	}

	private void CheckToShowOverCapacityConfirm()
	{
		if (AllWeaponGridDataList.Count >= Capacity)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PinballWeaponOverCapacityConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.PinballWeaponDecomposeView);
			};
			PinballController.Instance.OpenPinballSmallConfirmBoxView(confirmBoxDataNew);
		}
	}

	private void OnPinballWeaponLockChanged(int incId, bool bLock)
	{
		RefreshGridByWeaponIncId(incId);
	}

	private void OnSortResult(List<IMultiTemplateGridData> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		UpdateGridData(dataList);
		if (SelectedGridData != null)
		{
			SelectedIndex = -1;
			for (int i = 0; i < GridDataList.Count; i++)
			{
				if (GridDataList[i] == SelectedGridData)
				{
					SelectedIndex = i;
					break;
				}
			}
		}
		else
		{
			SelectedIndex = -1;
		}
		if (!isOutSideChange)
		{
			RefreshGrids();
		}
	}

	private void OnWeaponGridStateChange(IPinballItemToggleCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1)
		{
			PinballItemSyncWeaponGridView pinballItemSyncWeaponGridView = callbackParameter.View as PinballItemSyncWeaponGridView;
			SelectGrid(pinballItemSyncWeaponGridView.GridIndex);
		}
	}

	private void OnClickEquipButton()
	{
		PinballWeaponData pinballWeaponData = CurSelectedWeaponTipData?.WeaponData;
		if (pinballWeaponData != null)
		{
			int roleId = pinballWeaponData.RoleId;
			if (roleId > 0 && roleId != Data?.RoleData.GetId())
			{
				OpenReplaceConfirmView();
			}
			else
			{
				EquipCurSelectedWeapon();
			}
		}
	}

	private void OnClickContrastToggle(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		IsContrastEnabled = (int)state == 1;
		RefreshCurEquipWeaponTipShowState();
	}

	private void OnClickDecomposeButton()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballWeaponDecomposeView);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "WeaponGrid")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			int num = int.Parse(configParams[1]);
			if (num < 0 || num >= GridDataList.Count)
			{
				return null;
			}
			UUIItem val = (WeaponMultiTemplateScrollView?.GetProxyByGridIndex(num) as PinballItemSyncWeaponGridView)?.GetWeaponItemToggleRootUiItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
