using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyDecorationTabView : UiTabViewBase, IMotorcycleDiyTabViewRegister
{
	private class EMotorDecorationScrollViewComponent
	{
		public const int TabContent = 0;

		public const int TabItem = 1;

		public const int LoopScrollView = 2;

		public const int SVContent = 3;

		public const int TogMotoDiyStickerOrDecoTabItem = 4;

		public const int RightLayout = 5;

		public const int TxtDecorationName = 6;

		public const int LockItem = 7;

		public const int TxtCurEquip = 8;

		public const int BtnJump = 9;

		public const int TipsItem = 10;

		public const int TxtTipsName = 11;

		public const int TitleGetItem = 12;

		public const int TxtJump = 13;

		public const int BtnOverview = 14;

		public const int MenuItem = 15;

		public const int SmallTitleItem = 16;

		public const int NormalPanel = 17;

		public const int EditPresetPanel = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyDecorationTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyDecorationTabView motorcycleDiyDecorationTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleDiyDecorationTabView.CurrentSelectDecorationPart = (motorcycleDiyDecorationTabView.ExtraParams as int?).GetValueOrDefault();
					motorcycleDiyDecorationTabView.PartTabComponent = new TabComponent<MotorcycleDiyPartTabItem>(((ULGUIBehaviour)motorcycleDiyDecorationTabView.GetHorizontalLayout(0)).RootUIComp.Get(), motorcycleDiyDecorationTabView.InitDecorationTabItem, motorcycleDiyDecorationTabView.ToggleCallBack, null);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorcycleDiyDecorationTabView.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)motorcycleDiyDecorationTabView.GetItem(4)).GetOwner();
					motorcycleDiyDecorationTabView.DecorationScrollView = new LoopScrollView<MotorcycleDiyStickerDecoItem, MotorcycleDiyStickerDecoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorcycleDiyDecorationTabView.CreateDecorationItem, isAsync: true);
					for (int i = 0; i < MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART.Length; i++)
					{
						int partId = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART[i];
						MotorcycleDiyPartTabItemData item = new MotorcycleDiyPartTabItemData
						{
							OutlookType = EOutlookType.Decoration,
							PartId = partId,
							IsShowLine = (i != MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART.Length - 1)
						};
						motorcycleDiyDecorationTabView.PartTabItemDataList.Add(item);
					}
					UniTask val = motorcycleDiyDecorationTabView.PartTabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(motorcycleDiyDecorationTabView.PartTabItemDataList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				Dictionary<int, MotorcycleDiyPartTabItem> tabItemMap = motorcycleDiyDecorationTabView.PartTabComponent.GetTabItemMap();
				for (int j = 0; j < motorcycleDiyDecorationTabView.PartTabItemDataList.Count; j++)
				{
					MotorcycleDiyPartTabItem motorcycleDiyPartTabItem = tabItemMap[j];
					motorcycleDiyPartTabItem.BindRedDot(ERedDotName.MotorcycleDiyDecorationPartTab, motorcycleDiyDecorationTabView.PartTabItemDataList[j].PartId);
					motorcycleDiyPartTabItem.BindPreviewRedDot(ERedDotName.MotorcycleDiyDecorationPrePartTab, motorcycleDiyDecorationTabView.PartTabItemDataList[j].PartId);
				}
				((ULGUIBehaviour)motorcycleDiyDecorationTabView.GetButton(14)).RootUIComp.Get().SetUIActive(false);
				motorcycleDiyDecorationTabView.GetItem(16).SetUIActive(false);
				motorcycleDiyDecorationTabView.GetItem(15).SetUIActive(true);
				motorcycleDiyDecorationTabView.GetItem(17).SetUIActive(true);
				motorcycleDiyDecorationTabView.GetItem(18).SetUIActive(false);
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

	private TabComponent<MotorcycleDiyPartTabItem>? PartTabComponent;

	private LoopScrollView<MotorcycleDiyStickerDecoItem, MotorcycleDiyStickerDecoItemData>? DecorationScrollView;

	private readonly List<MotorcycleDiyPartTabItemData> PartTabItemDataList = new List<MotorcycleDiyPartTabItemData>();

	private List<MotorcycleDiyStickerDecoItemData> CachedDecorationDataList = new List<MotorcycleDiyStickerDecoItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectDecorationPart;

	private int JumpId;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	public Action<int>? OnTabCameraClick { get; set; }

	public Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBtnJumpClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int index = ((CurrentSelectDecorationPart > 0) ? (CurrentSelectDecorationPart - 1) : 0);
		PartTabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)OnDecorationInfoUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)OnDecorationInfoUpdate);
	}

	private MotorcycleDiyPartTabItem InitDecorationTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleDiyPartTabItem();
	}

	private void ToggleCallBack(int index)
	{
		MotorcycleDiyPartTabItemData motorcycleDiyPartTabItemData = PartTabItemDataList[index];
		CurrentSelectDecorationPart = motorcycleDiyPartTabItemData.PartId;
		RefreshScrollViewByData(motorcycleDiyPartTabItemData.PartId, isNeedRefresh: true);
		OnTabCameraClick?.Invoke(CurrentSelectDecorationPart);
	}

	private MotorcycleDiyStickerDecoItem CreateDecorationItem()
	{
		return new MotorcycleDiyStickerDecoItem
		{
			OnClickToggleBack = OnClickDecoration
		};
	}

	public void RefreshItemScrollView()
	{
		if (DecorationScrollView != null)
		{
			RefreshScrollViewByData(CurrentSelectDecorationPart, isNeedRefresh: true);
		}
	}

	private List<MotorcycleDiyStickerDecoItemData> GetDecorationItemDataList(int partId)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyStickerDecoItemData> list = new List<MotorcycleDiyStickerDecoItemData>();
		MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData = new MotorcycleDiyStickerDecoItemData();
		motorcycleDiyStickerDecoItemData.Part = partId;
		list.Add(motorcycleDiyStickerDecoItemData);
		int? num = MotorcycleDiyModel.Instance.GetEquippedDecorationId(partId);
		MotorDecorations value;
		if (num.HasValue && num.Value > 0)
		{
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(num.Value);
			MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData2 = new MotorcycleDiyStickerDecoItemData();
			motorcycleDiyStickerDecoItemData2.Part = partId;
			motorcycleDiyStickerDecoItemData2.ItemId = num.Value;
			int qualityId;
			if (!motorDecorationConfig.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = motorDecorationConfig.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyStickerDecoItemData2.QualityId = qualityId;
			int sortIndex;
			if (!motorDecorationConfig.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = motorDecorationConfig.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyStickerDecoItemData2.SortIndex = sortIndex;
			list.Add(motorcycleDiyStickerDecoItemData2);
		}
		foreach (int item in MotorcycleDiyModel.Instance.GetCanUseDecorationsIdsInRegion())
		{
			Nullable motorDecorationConfig2 = MotorDiyConfig.Instance.GetMotorDecorationConfig(item);
			if (!motorDecorationConfig2.HasValue)
			{
				continue;
			}
			value = motorDecorationConfig2.Value;
			if (value.PartId == partId)
			{
				EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(item);
				if (decorationState != EOutLookState.IsHide && decorationState != EOutLookState.IsEquipped)
				{
					MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData3 = new MotorcycleDiyStickerDecoItemData();
					motorcycleDiyStickerDecoItemData3.Part = partId;
					motorcycleDiyStickerDecoItemData3.ItemId = item;
					value = motorDecorationConfig2.Value;
					motorcycleDiyStickerDecoItemData3.QualityId = value.QualityId;
					value = motorDecorationConfig2.Value;
					motorcycleDiyStickerDecoItemData3.SortIndex = value.SortIndex;
					list.Add(motorcycleDiyStickerDecoItemData3);
				}
			}
		}
		return list;
	}

	private int GetDecorationSortPriority(MotorcycleDiyStickerDecoItemData data)
	{
		if (data.ItemId == 0)
		{
			return 0;
		}
		EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(data.ItemId);
		if (decorationState == EOutLookState.IsEquipped)
		{
			return 1;
		}
		if (MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(data.ItemId))
		{
			return 2;
		}
		return decorationState switch
		{
			EOutLookState.CanEquipped => 3, 
			EOutLookState.IsLock => 4, 
			EOutLookState.IsBan => 5, 
			_ => 6, 
		};
	}

	private int SortDecorationItemFunc(MotorcycleDiyStickerDecoItemData dataA, MotorcycleDiyStickerDecoItemData dataB)
	{
		int decorationSortPriority = GetDecorationSortPriority(dataA);
		int decorationSortPriority2 = GetDecorationSortPriority(dataB);
		if (decorationSortPriority != decorationSortPriority2)
		{
			return decorationSortPriority - decorationSortPriority2;
		}
		int qualityId = dataA.QualityId;
		int qualityId2 = dataB.QualityId;
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		int sortIndex = dataA.SortIndex;
		return dataB.SortIndex - sortIndex;
	}

	private void RefreshScrollViewByData(int partId, bool isNeedRefresh)
	{
		if (isNeedRefresh)
		{
			MotorcycleDiyModel.Instance.CollectRedDotOnViewOpen(EOutlookType.Decoration, partId);
			List<MotorcycleDiyStickerDecoItemData> decorationDataList = GetDecorationItemDataList(partId);
			decorationDataList.Sort(SortDecorationItemFunc);
			CachedDecorationDataList = decorationDataList;
			DecorationScrollView.RefreshByData(decorationDataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(partId, decorationDataList);
			});
		}
		else
		{
			DecorationScrollView.RefreshByData(CachedDecorationDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(int decorationPart, List<MotorcycleDiyStickerDecoItemData> decorationDataList)
	{
		int gridIndex = 0;
		int selectDecorationId = 0;
		int selectedDecorationId = MotorcycleDiyModel.Instance.GetSelectedDecorationId(decorationPart);
		if (selectedDecorationId != 0)
		{
			selectDecorationId = selectedDecorationId;
		}
		else
		{
			int? num = MotorcycleDiyModel.Instance.GetEquippedDecorationId(decorationPart);
			selectDecorationId = (num.HasValue ? num.Value : 0);
		}
		MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData = decorationDataList.Find((MotorcycleDiyStickerDecoItemData data) => data.ItemId == selectDecorationId);
		if (motorcycleDiyStickerDecoItemData != null)
		{
			gridIndex = decorationDataList.IndexOf(motorcycleDiyStickerDecoItemData);
		}
		if (!DecorationScrollView.IsGridDisplaying(gridIndex))
		{
			DecorationScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		}
		DecorationScrollView.DeselectCurrentGridProxy();
		DecorationScrollView.SelectGridProxy(gridIndex);
	}

	private void OnDecorationInfoUpdate()
	{
		MotorcycleDiyModel.Instance.CollectRedDotOnViewOpen(EOutlookType.Decoration);
		RefreshScrollViewByData(CurrentSelectDecorationPart, isNeedRefresh: false);
	}

	private void OnClickDecoration(int decorationId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(decorationId);
		if (decorationState == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = MotorcycleDiyModel.Instance.GetBanTips(EOutlookType.Decoration, decorationId);
			if (banTips.HasValue)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning01", banTips.Value.Item1, banTips.Value.Item2);
			}
			return;
		}
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		UiViewSequence.StopSequenceByKey("Switch");
		UiViewSequence.PlaySequencePurely("Switch");
		if (decorationId == 0)
		{
			MotorcycleUiModelUtil.Instance.SetEmptyDecoration(GetModelHandle?.Invoke(), CurrentSelectDecorationPart);
		}
		else
		{
			MotorcycleUiModelUtil.Instance.AddDecoration(GetModelHandle?.Invoke(), decorationId);
		}
		bool flag = MotorcycleDiyModel.Instance.IsEquipDefaultDecoration(CurrentSelectDecorationPart);
		bool flag2 = decorationId == 0 && !flag;
		MotorcycleDiyModel.Instance.SetSelectDecorationInfo(CurrentSelectDecorationPart, decorationId);
		if ((decorationState == EOutLookState.CanEquipped) | flag2)
		{
			List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList(checkHasDecoration: true);
			MotorcycleDiyController.Instance.EquipMotorDecorationRequest(selectedDecorationIdList);
		}
		OnSelectItemClick?.Invoke(EOutlookType.Decoration, CurrentSelectDecorationPart, decorationId);
		EventSystem.Instance.Emit(EEventName.MotorDiyInfoRedDotUpdate);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		RefreshScrollViewByData(CurrentSelectDecorationPart, isNeedRefresh: false);
		UUIItem item = GetItem(7);
		UUIItem item2 = GetItem(10);
		UUIItem item3 = GetItem(12);
		UUIText text = GetText(11);
		UUIButtonComponent button = GetButton(9);
		UUIText text2 = GetText(13);
		UUIText text3 = GetText(6);
		UUIText text4 = GetText(8);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		if (decorationId <= 0)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("MotorEmptyDecorationName");
			((UUIItem)text4).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(text3, stringConfig);
			return;
		}
		((UUIItem)text4).SetUIActive(true);
		Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(decorationId);
		if (!motorDecorationConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		MotorDecorations value = motorDecorationConfig.Value;
		instance.SetLocalTextNew(text4, value.SubTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		value = motorDecorationConfig.Value;
		instance2.SetLocalTextNew(text3, value.Title);
		GetItem(7).SetUIActive(decorationState == EOutLookState.IsLock);
		value = motorDecorationConfig.Value;
		int[] itemAccessArray = value.GetItemAccessArray();
		if (itemAccessArray == null || itemAccessArray.Length == 0)
		{
			return;
		}
		int num = itemAccessArray[0];
		if (num != 0)
		{
			Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(num);
			if (accessPathConfig.HasValue)
			{
				JumpId = num;
				AccessPath value2 = accessPathConfig.Value;
				ESkipName skipName = (ESkipName)value2.SkipName;
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(skipName != ESkipName.NoSkip && decorationState == EOutLookState.IsLock);
				item3.SetUIActive(decorationState == EOutLookState.IsLock);
				item2.SetUIActive(skipName == ESkipName.NoSkip && decorationState == EOutLookState.IsLock);
				LguiUtil instance3 = LguiUtil.Instance;
				value2 = accessPathConfig.Value;
				instance3.SetLocalTextNew(text, value2.Description);
				LguiUtil instance4 = LguiUtil.Instance;
				value2 = accessPathConfig.Value;
				instance4.SetLocalTextNew(text2, value2.Description);
			}
		}
	}

	private void OnBtnJumpClick()
	{
		if (JumpId > 0)
		{
			SkipTaskManager.RunByConfigId(JumpId);
		}
	}
}
