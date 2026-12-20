using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyEditDecorationTabView : UiTabViewBase, IMotorcycleDiyEditTabViewRegister, IMotorcycleDiyTabViewRegister
{
	private class EMotorDecorationTabViewComponent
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
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditDecorationTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditDecorationTabView motorcycleDiyEditDecorationTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleDiyEditDecorationTabView.PartTabComponent = new TabComponent<MotorcycleDiyEditPartTabItem>(((ULGUIBehaviour)motorcycleDiyEditDecorationTabView.GetHorizontalLayout(0)).RootUIComp.Get(), motorcycleDiyEditDecorationTabView.InitDecorationTabItem, motorcycleDiyEditDecorationTabView.ToggleCallBack, null);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorcycleDiyEditDecorationTabView.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)motorcycleDiyEditDecorationTabView.GetItem(4)).GetOwner();
					motorcycleDiyEditDecorationTabView.DecorationScrollView = new LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorcycleDiyEditDecorationTabView.CreateDecorationItem, isAsync: true);
					motorcycleDiyEditDecorationTabView.EditPresetPanel = new MotorcycleDiyEditPresetPanel();
					for (int i = 0; i < MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART.Length; i++)
					{
						int partId = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART[i];
						MotorcycleDiyPartTabItemData item = new MotorcycleDiyPartTabItemData
						{
							OutlookType = EOutlookType.Decoration,
							PartId = partId,
							IsShowLine = (i != MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART.Length - 1)
						};
						motorcycleDiyEditDecorationTabView.PartTabItemDataList.Add(item);
					}
					UniTask[] array = new UniTask[2];
					MotorcycleDiyEditPresetPanel? editPresetPanel = motorcycleDiyEditDecorationTabView.EditPresetPanel;
					AActor owner2 = ((UActorComponent)motorcycleDiyEditDecorationTabView.GetItem(18)).GetOwner();
					array[0] = editPresetPanel.CreateThenShowByActorAsync((owner2 is AUIBaseActor) ? owner2 : null);
					array[1] = motorcycleDiyEditDecorationTabView.PartTabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(motorcycleDiyEditDecorationTabView.PartTabItemDataList));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val2, ref this);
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
				((ULGUIBehaviour)motorcycleDiyEditDecorationTabView.GetButton(14)).RootUIComp.Get().SetUIActive(false);
				motorcycleDiyEditDecorationTabView.GetItem(17).SetUIActive(true);
				motorcycleDiyEditDecorationTabView.EditPresetPanel.SetUiActive(visibility: false);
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

	private TabComponent<MotorcycleDiyEditPartTabItem>? PartTabComponent;

	private LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>? DecorationScrollView;

	private readonly List<MotorcycleDiyPartTabItemData> PartTabItemDataList = new List<MotorcycleDiyPartTabItemData>();

	private List<MotorcycleDiyEditStickerDecoItemData> CachedDecorationDataList = new List<MotorcycleDiyEditStickerDecoItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectDecorationPart;

	private MotorcycleDiyEditPresetPanel? EditPresetPanel;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	public Action<int>? OnTabCameraClick { get; set; }

	public Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	public Func<MotorcycleDiyPresetData?>? GetLocalPresetData { get; set; }

	public Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		CurrentSelectDecorationPart = (ExtraParams as int?).GetValueOrDefault();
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

	private MotorcycleDiyEditPartTabItem InitDecorationTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleDiyEditPartTabItem();
	}

	private void ToggleCallBack(int index)
	{
		MotorcycleDiyPartTabItemData motorcycleDiyPartTabItemData = PartTabItemDataList[index];
		CurrentSelectDecorationPart = motorcycleDiyPartTabItemData.PartId;
		RefreshScrollViewByData(motorcycleDiyPartTabItemData.PartId, isNeedRefresh: true);
		OnTabCameraClick?.Invoke(CurrentSelectDecorationPart);
	}

	private MotorcycleDiyEditStickerDecoItem CreateDecorationItem()
	{
		return new MotorcycleDiyEditStickerDecoItem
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

	private void RefreshDecorationPreviewRedDots()
	{
		MotorcycleDiyPresetData motorcycleDiyPresetData = GetLocalPresetData?.Invoke();
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		Dictionary<int, MotorcycleDiyEditPartTabItem> tabItemMap = PartTabComponent.GetTabItemMap();
		bool arg = false;
		foreach (KeyValuePair<int, MotorcycleDiyEditPartTabItem> item in tabItemMap)
		{
			int key = item.Key;
			MotorcycleDiyEditPartTabItem value = item.Value;
			int partId = PartTabItemDataList[key].PartId;
			if (motorcycleDiyPresetData == null)
			{
				value.SetPresetRedDotVisible(isVisible: false);
				continue;
			}
			int num = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART, partId);
			int num2 = ((num >= 0 && num < motorcycleDiyPresetData.DecorateIds.Length) ? motorcycleDiyPresetData.DecorateIds[num] : 0);
			bool flag = instance.GetSelectedDecorationId(partId) != num2;
			value.SetPresetRedDotVisible(flag);
			if (flag)
			{
				arg = true;
			}
		}
		OnEditPresetChanged?.Invoke(EOutlookType.Decoration, arg);
	}

	private List<MotorcycleDiyEditStickerDecoItemData> GetDecorationItemDataList(int partId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditStickerDecoItemData> list = new List<MotorcycleDiyEditStickerDecoItemData>();
		MotorcycleDiyEditStickerDecoItemData item = new MotorcycleDiyEditStickerDecoItemData
		{
			Part = partId,
			ItemId = 0,
			IsSticker = false
		};
		list.Add(item);
		foreach (int item2 in MotorcycleDiyModel.Instance.GetCanUseDecorationsIdsInRegion())
		{
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(item2);
			if (!motorDecorationConfig.HasValue)
			{
				continue;
			}
			MotorDecorations value = motorDecorationConfig.Value;
			if (value.PartId == partId)
			{
				EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(item2);
				bool flag = MotorcycleDiyModel.Instance.HasDecoration(item2);
				if ((decorationState != EOutLookState.IsHide) & flag)
				{
					MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData
					{
						Part = partId,
						ItemId = item2
					};
					value = motorDecorationConfig.Value;
					motorcycleDiyEditStickerDecoItemData.QualityId = value.QualityId;
					value = motorDecorationConfig.Value;
					motorcycleDiyEditStickerDecoItemData.SortIndex = value.SortIndex;
					motorcycleDiyEditStickerDecoItemData.IsSticker = false;
					list.Add(motorcycleDiyEditStickerDecoItemData);
				}
			}
		}
		return list;
	}

	private int SortDecorationItemFunc(MotorcycleDiyEditStickerDecoItemData dataA, MotorcycleDiyEditStickerDecoItemData dataB)
	{
		EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(dataA.ItemId);
		EOutLookState decorationState2 = MotorcycleDiyModel.Instance.GetDecorationState(dataB.ItemId);
		if (decorationState != decorationState2)
		{
			return decorationState - decorationState2;
		}
		if (dataA.QualityId != dataB.QualityId)
		{
			return dataB.QualityId - dataA.QualityId;
		}
		return dataB.SortIndex - dataA.SortIndex;
	}

	private void RefreshScrollViewByData(int partId, bool isNeedRefresh)
	{
		if (isNeedRefresh)
		{
			List<MotorcycleDiyEditStickerDecoItemData> decorationDataList = GetDecorationItemDataList(partId);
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

	private void AutoSelectGridByDataList(int decorationPart, List<MotorcycleDiyEditStickerDecoItemData> decorationDataList)
	{
		int gridIndex = 0;
		int selectDecorationId = 0;
		int selectedDecorationId = MotorcycleDiyModel.Instance.GetSelectedDecorationId(decorationPart);
		if (selectedDecorationId != 0)
		{
			selectDecorationId = selectedDecorationId;
		}
		MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = decorationDataList.Find((MotorcycleDiyEditStickerDecoItemData data) => data.ItemId == selectDecorationId);
		if (motorcycleDiyEditStickerDecoItemData != null)
		{
			gridIndex = decorationDataList.IndexOf(motorcycleDiyEditStickerDecoItemData);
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
		RefreshScrollViewByData(CurrentSelectDecorationPart, isNeedRefresh: false);
	}

	private void OnClickDecoration(int decorationId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		if (instance.GetDecorationState(decorationId) == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = instance.GetBanTips(EOutlookType.Decoration, decorationId);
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
		if (decorationId == 0)
		{
			MotorcycleUiModelUtil.Instance.SetEmptyDecoration(GetModelHandle?.Invoke(), CurrentSelectDecorationPart);
		}
		else
		{
			MotorcycleUiModelUtil.Instance.AddDecoration(GetModelHandle?.Invoke(), decorationId);
		}
		instance.SetSelectDecorationInfo(CurrentSelectDecorationPart, decorationId);
		RefreshDecorationPreviewRedDots();
		OnSelectItemClick?.Invoke(EOutlookType.Decoration, CurrentSelectDecorationPart, decorationId);
		RefreshScrollViewByData(CurrentSelectDecorationPart, isNeedRefresh: false);
		UUIItem item = GetItem(7);
		UUIItem item2 = GetItem(10);
		UUIItem item3 = GetItem(12);
		UUIButtonComponent? button = GetButton(9);
		UUIText text = GetText(6);
		UUIText text2 = GetText(8);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		if (decorationId <= 0)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("MotorEmptyDecorationName");
			((UUIItem)text2).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(text, stringConfig);
			return;
		}
		((UUIItem)text2).SetUIActive(true);
		Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(decorationId);
		if (motorDecorationConfig.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			MotorDecorations value = motorDecorationConfig.Value;
			instance2.SetLocalTextNew(text2, value.SubTitle);
			LguiUtil instance3 = LguiUtil.Instance;
			value = motorDecorationConfig.Value;
			instance3.SetLocalTextNew(text, value.Title);
		}
	}
}
