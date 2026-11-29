using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchIncomeDetailView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponentDefine
	{
		public const int CloseButton = 0;

		public const int CoinTexture = 1;

		public const int IncomeCoin = 2;

		public const int IncomeScrollView = 3;

		public const int IncomeItem = 4;

		public const int DropDown = 5;

		public const int OrderToggle = 6;

		public const int CheckToggle = 7;

		public const int CheckToggleText = 8;

		public const int RightInfoRoot = 9;

		public const int MaskButton = 10;

		public const int EmptyPanel = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchIncomeDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchIncomeDetailView floroRanchIncomeDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchIncomeDetailView.SelectStateCallback = floroRanchIncomeDetailView.OpenParam as Action<int>;
					floroRanchIncomeDetailView.SelectTipData = new FloroRanchTipData();
					floroRanchIncomeDetailView.IncomeScrollView = new GenericScrollViewNew<FloroRanchIncomeItem, IFloroRanchDetailData>(floroRanchIncomeDetailView.GetScrollViewWithScrollbar(3), floroRanchIncomeDetailView.CreateIncomeItem);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = floroRanchIncomeDetailView.GetItem(9);
					floroRanchIncomeDetailView.SubTipInfoItem = new FloroRanchTerrainTipItem();
					list.Add(floroRanchIncomeDetailView.SubTipInfoItem.CreateByResourceIdAsync("PnlMapInfo", item));
					floroRanchIncomeDetailView.MainTipInfoItem = new FloroRanchCommonTipItem();
					list.Add(floroRanchIncomeDetailView.MainTipInfoItem.CreateByResourceIdAsync("PnlCardItemInfo", item));
					floroRanchIncomeDetailView.DropDownList = new CommonDropDown<TableTextArgNew, FloroRanchFilterType>(floroRanchIncomeDetailView.GetItem(5), floroRanchIncomeDetailView.CreateDropDownItem, floroRanchIncomeDetailView.CreateTitleItem);
					list.Add(floroRanchIncomeDetailView.DropDownList.Init());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				floroRanchIncomeDetailView.MainTipLevelSequencePlayer = new LevelSequencePlayer(floroRanchIncomeDetailView.MainTipInfoItem.GetRootItem());
				floroRanchIncomeDetailView.MainTipLevelSequencePlayer.BindSequenceCloseEvent(floroRanchIncomeDetailView.MainTipSequenceFinishEvent);
				floroRanchIncomeDetailView.SubTipLevelSequencePlayer = new LevelSequencePlayer(floroRanchIncomeDetailView.SubTipInfoItem.GetRootItem());
				floroRanchIncomeDetailView.SubTipLevelSequencePlayer.BindSequenceCloseEvent(floroRanchIncomeDetailView.SubTipSequenceFinishEvent);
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

	private GenericScrollViewNew<FloroRanchIncomeItem, IFloroRanchDetailData>? IncomeScrollView;

	private readonly List<FloroRanchIncomeItem> IncomeItemList = new List<FloroRanchIncomeItem>();

	private CommonDropDown<TableTextArgNew, FloroRanchFilterType> DropDownList;

	private FloroRanchFilterType CurrentFilterData;

	private bool IsShowNotPresentCard;

	private bool IsAscending = true;

	private List<IFloroRanchDetailData> DataList = new List<IFloroRanchDetailData>();

	private int IncomeItemSelectIndex = -1;

	private FloroRanchTipData SelectTipData;

	private FloroRanchCommonTipItem? MainTipInfoItem;

	private FloroRanchTerrainTipItem? SubTipInfoItem;

	private LevelSequencePlayer? MainTipLevelSequencePlayer;

	private LevelSequencePlayer? SubTipLevelSequencePlayer;

	private Action<int>? SelectStateCallback;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseButtonClick));
		num++;
		span2[num] = (7, new Action<EToggleState>(OnToggleCheckClick));
		num++;
		span2[num] = (6, new Action<EToggleState>(OnToggleOrderClick));
		num++;
		span2[num] = (10, new Action(OnCloseButtonClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private OneTextDropDownItem CreateDropDownItem(UUIItem uiItem, FloroRanchFilterType type)
	{
		return new OneTextDropDownItem(uiItem);
	}

	private OneTextTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new OneTextTitleItem(uiItem);
	}

	protected override void OnBeforeShow()
	{
		FloroRanchGamePlayModel.Instance.RefreshLastIncomeEntityList();
		IsShowNotPresentCard = false;
		IsAscending = true;
		GetText(2).SetText(FloroRanchModel.Instance.GetCoinText(FloroRanchGamePlayModel.Instance.GetLastDayIncome()), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "Farm_ShowAllAnimal", new _003C_003Ez__ReadOnlySingleElementList<object>(FloroRanchGamePlayModel.Instance.OwnCardEntityCount));
		SetTextureByPath(FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Coin).GetSmallIcon(), GetTexture(1));
		RefreshScrollViewInfo();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFloroRanchCardEntityCountChange, (Action)OnFloroRanchCardEntityCountChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFloroRanchCardEntityCountChange, (Action)OnFloroRanchCardEntityCountChange);
	}

	protected override void OnStart()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FloroRanchFilterType> floroRanchFilterTypeConfigList = FloroRanchConfig.Instance.GetFloroRanchFilterTypeConfigList();
		if (floroRanchFilterTypeConfigList.Count <= 0)
		{
			DropDownList.SetUiActive(visibility: false);
			return;
		}
		CurrentFilterData = floroRanchFilterTypeConfigList[0];
		DropDownList.InitScroll(floroRanchFilterTypeConfigList, GetDropDownText);
		DropDownList.SetShowType(ECommonDropDownShowType.Up);
		DropDownList.SetOnSelectCall(OnSelectFilter);
	}

	private FloroRanchIncomeItem CreateIncomeItem()
	{
		FloroRanchIncomeItem floroRanchIncomeItem = new FloroRanchIncomeItem();
		floroRanchIncomeItem.BindClickCallBack(OnIncomeItemClick);
		floroRanchIncomeItem.SetSelectState(isSelect: false);
		IncomeItemList.Add(floroRanchIncomeItem);
		return floroRanchIncomeItem;
	}

	private void OnIncomeItemClick(int gridIndex, FloroRanchEntityBase floroRanchEntity)
	{
		OnItemSelect(gridIndex);
		FloroRanchEntityDataComponent floroRanchEntityDataComponent = floroRanchEntity.CheckGetComponent<FloroRanchEntityDataComponent>();
		int point = floroRanchEntityDataComponent.Point;
		bool flag = floroRanchEntityDataComponent.IsValid && point != -1;
		if (flag)
		{
			ShowTips(floroRanchEntity);
		}
		else
		{
			if (point == -1)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Farm_AnimalBehind");
			}
			HideRightInfoTip();
		}
		if (!flag || floroRanchEntity.EntityType == EFloroRanchEntityType.Toy)
		{
			SelectStateCallback?.Invoke(-1);
		}
		else if ((floroRanchEntityDataComponent?.IsValid ?? false) & flag)
		{
			SelectStateCallback?.Invoke(point);
		}
		else
		{
			SelectStateCallback?.Invoke(0);
		}
	}

	private void OnItemSelect(int gridIndex)
	{
		RefreshIncomeItemToggleState(isSelected: false, IncomeItemSelectIndex);
		if (gridIndex < 0 || gridIndex >= DataList.Count || gridIndex == IncomeItemSelectIndex)
		{
			IncomeItemSelectIndex = -1;
		}
		else
		{
			IncomeItemSelectIndex = gridIndex;
		}
		RefreshIncomeItemToggleState(isSelected: true, gridIndex);
	}

	private void CancelItemSelect()
	{
		OnItemSelect(-1);
		HideRightInfoTip();
		SelectStateCallback?.Invoke(-1);
	}

	private void SetTipType(FloroRanchEntityBase floroRanchEntity)
	{
		EFloroRanchEntityType entityType = floroRanchEntity.EntityType;
		int point = floroRanchEntity.CheckGetComponent<FloroRanchEntityDataComponent>().Point;
		switch (entityType)
		{
		case EFloroRanchEntityType.Card:
		{
			FloroRanchEntityBase subEntityData = null;
			if (point != -1)
			{
				subEntityData = FloroRanchGamePlayModel.Instance.GetTerrainEntityByPoint(point);
			}
			SelectTipData.ChangeTipInfo(EFloroRanchTipType.Terrain, floroRanchEntity, subEntityData);
			break;
		}
		case EFloroRanchEntityType.Terrain:
		{
			FloroRanchEntityBase mainEntityData = null;
			if (point != -1)
			{
				mainEntityData = FloroRanchGamePlayModel.Instance.GetCardEntityByPoint(point);
			}
			SelectTipData.ChangeTipInfo(EFloroRanchTipType.Terrain, mainEntityData, floroRanchEntity);
			break;
		}
		case EFloroRanchEntityType.Toy:
			SelectTipData.ChangeTipInfo(EFloroRanchTipType.Toy, floroRanchEntity, null);
			break;
		default:
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "SetTipType Invalid entity type:", new ReadOnlySpan<(string, object)>(("entityType", (object)entityType)));
			break;
		}
	}

	private void ShowTips(FloroRanchEntityBase floroRanchEntity)
	{
		SetTipType(floroRanchEntity);
		FloroRanchEntityBase lastMainEntityData = SelectTipData.LastMainEntityData;
		FloroRanchEntityBase lastSubEntityData = SelectTipData.LastSubEntityData;
		FloroRanchEntityBase? mainEntityData = SelectTipData.MainEntityData;
		FloroRanchEntityBase subEntityData = SelectTipData.SubEntityData;
		EFloroRanchTipType lastTipType = SelectTipData.LastTipType;
		EFloroRanchTipType tipType = SelectTipData.TipType;
		bool playAnim = lastTipType == EFloroRanchTipType.None || tipType == EFloroRanchTipType.None;
		if (mainEntityData != null)
		{
			ShowMainTip(playAnim);
		}
		else if (lastMainEntityData != null)
		{
			HideMainTip(playAnim);
		}
		if (subEntityData != null)
		{
			ShowSubTip(playAnim);
		}
		else if (lastSubEntityData != null)
		{
			HideSubTip(playAnim);
		}
	}

	private void StopSequenceIfPlaying(LevelSequencePlayer player, string sequenceName)
	{
		if (player.IsPlayingSequence(sequenceName))
		{
			player.StopSequenceByKey(sequenceName);
		}
	}

	private void HideSubTip(bool playAnim = true)
	{
		StopSequenceIfPlaying(SubTipLevelSequencePlayer, "Start");
		SubTipLevelSequencePlayer.PlayLevelSequenceByName("Close");
		if (!playAnim)
		{
			SubTipLevelSequencePlayer.EndSequenceLastFrame("Close");
			SubTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void HideMainTip(bool playAnim = true)
	{
		StopSequenceIfPlaying(MainTipLevelSequencePlayer, "Start");
		MainTipLevelSequencePlayer.PlayLevelSequenceByName("Close");
		if (!playAnim)
		{
			MainTipLevelSequencePlayer.EndSequenceLastFrame("Close");
			MainTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void ShowSubTip(bool playAnim = true)
	{
		FloroRanchEntityBase subEntityData = SelectTipData.SubEntityData;
		SubTipInfoItem.RefreshInfoTipByEntity(subEntityData);
		bool flag = SelectTipData.MainEntityData != null;
		SetSubTipHeight(flag ? 240 : 380);
		StopSequenceIfPlaying(SubTipLevelSequencePlayer, "Close");
		SubTipLevelSequencePlayer.PlayLevelSequenceByName("Start");
		if (!playAnim)
		{
			SubTipLevelSequencePlayer.EndSequenceLastFrame("Start");
		}
	}

	private void ShowMainTip(bool playAnim = true)
	{
		FloroRanchEntityBase mainEntityData = SelectTipData.MainEntityData;
		MainTipInfoItem?.RefreshInfoTipByParam(new FloroRanchCommonTipParam
		{
			TipType = EFloroRanchCommonTipType.Entity,
			EntityData = mainEntityData,
			RemoveCallback = OnSellClick,
			CurrencyData = null
		});
		StopSequenceIfPlaying(MainTipLevelSequencePlayer, "Close");
		MainTipLevelSequencePlayer.PlayLevelSequenceByName("Start");
		if (!playAnim)
		{
			MainTipLevelSequencePlayer.EndSequenceLastFrame("Start");
		}
	}

	private void HideRightInfoTip()
	{
		SelectTipData.ChangeTipInfo(EFloroRanchTipType.None, null, null);
		HideMainTip();
		HideSubTip();
	}

	private void SetSubTipHeight(int height)
	{
		UUIItem val = SubTipInfoItem?.GetRootItem();
		if (val != null)
		{
			val.SetHeight((float)height);
		}
	}

	private void OnSellClick(FloroRanchEntityBase floroRanchEntity)
	{
		RefreshIncomeItemToggleState(isSelected: false, IncomeItemSelectIndex);
		RefreshScrollViewInfo();
		SubTipInfoItem.GetRootItem().SetUIActive(false);
		MainTipInfoItem.GetRootItem().SetUIActive(false);
		SelectStateCallback?.Invoke(-1);
	}

	private void RefreshIncomeItemToggleState(bool isSelected, int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < IncomeItemList.Count)
		{
			IncomeItemList[gridIndex].SetSelectState(isSelected);
		}
	}

	private void RefreshScrollViewInfo()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DataList = FloroRanchGamePlayModel.Instance.GetLastIncomeEntityList(CurrentFilterData, IsAscending, IsShowNotPresentCard);
		IncomeScrollView.RefreshByData(DataList);
		GetItem(11).SetUIActive(DataList.Count <= 0);
	}

	private void OnSelectFilter(int index, FloroRanchFilterType data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentFilterData = data;
		RefreshScrollViewInfo();
		CancelItemSelect();
	}

	private TableTextArgNew GetDropDownText(FloroRanchFilterType data)
	{
		return new TableTextArgNew(data.Name);
	}

	private void OnToggleCheckClick(EToggleState _)
	{
		IsShowNotPresentCard = !IsShowNotPresentCard;
		RefreshScrollViewInfo();
		CancelItemSelect();
	}

	private void OnToggleOrderClick(EToggleState _)
	{
		IsAscending = !IsAscending;
		RefreshScrollViewInfo();
		CancelItemSelect();
	}

	private void OnCloseButtonClick()
	{
		SelectStateCallback?.Invoke(-1);
		CancelItemSelect();
		CloseMe();
	}

	private void MainTipSequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			MainTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void SubTipSequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SubTipInfoItem?.SetUiActive(visibility: false);
		}
	}

	private void OnFloroRanchCardEntityCountChange()
	{
		int ownCardEntityCount = FloroRanchGamePlayModel.Instance.OwnCardEntityCount;
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "Farm_ShowAllAnimal", new _003C_003Ez__ReadOnlySingleElementList<object>(ownCardEntityCount));
	}
}
