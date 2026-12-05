using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato.View.AttrSelect;
using CSharpScript.Game.Module.Kurotato.View.Components;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Shop;

public class KurotatoShopMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildComp
	{
		public const int CommonPopupPanel = 0;

		public const int TipItem = 1;

		public const int PanelWave = 2;

		public const int TextWaveNum = 3;

		public const int HorizontalLayoutCard = 4;

		public const int CardItem = 5;

		public const int ButtonRefresh = 6;

		public const int TextRefreshNum = 7;

		public const int TextRefreshDiscount = 8;

		public const int ButtonGo = 9;

		public const int PanelTipGoNormal = 10;

		public const int PanelTipGoBoss = 11;

		public const int TextBtnGoTip = 12;

		public const int HorizontalLayoutItem = 13;

		public const int ItemBase = 14;

		public const int PanelTipSpecial = 15;

		public const int PanelTipGoElite = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePopupPanel_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoShopMainView kurotatoShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoShopMainView.CommonPopupPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoShopMainView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePopupPanel_003Ed__9>(ref val2, ref this);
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
				kurotatoShopMainView.CommonPopupPanel.SetCloseCb(() =>
				{
					UiManager.Instance.OpenView(EUiViewName.KurotatoPauseView);
				});
				kurotatoShopMainView.CommonPopupPanel.SetHelpButtonCallBack(() =>
				{
					int helpIdShop = KurotatoConfig.Instance.GetHelpIdShop();
					HelpController.Instance.OpenHelpById(helpIdShop);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoShopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoShopMainView kurotatoShopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoShopMainView.CreateItemSelectLayout();
					kurotatoShopMainView.CreateItemLayout();
					UniTask val = UniTask.WhenAll(new UniTask[1] { kurotatoShopMainView.CreatePopupPanel() });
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

	private readonly KurotatoCommonPopupPanel CommonPopupPanel = new KurotatoCommonPopupPanel();

	private GenericLayout<KurotatoShopSelectCard, IKurotatoShopSelectCardData>? ItemSelectLayout;

	private GenericLayout<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>? WeaponLayout;

	private bool PendingShopRefreshAnim;

	private IKurotatoComposeHighlight ComposeHighlight = new KurotatoComposeHighlight
	{
		UpgradeSelectionIds = new HashSet<int>(),
		ArrowIncIds = new HashSet<int>(),
		BagPairArrowIncIds = new HashSet<int>()
	};

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickRefresh));
		num++;
		span2[num] = (9, new Action(OnClickGo));
		BtnBindInfo = list2;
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

	[AsyncStateMachine(typeof(_003CCreatePopupPanel_003Ed__9))]
	private UniTask CreatePopupPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePopupPanel_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePopupPanel_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateItemSelectLayout()
	{
		ItemSelectLayout = new GenericLayout<KurotatoShopSelectCard, IKurotatoShopSelectCardData>((UUILayoutBase)(object)GetHorizontalLayout(4), () =>
		{
			KurotatoShopSelectCard kurotatoShopSelectCard = new KurotatoShopSelectCard();
			kurotatoShopSelectCard.SetConfirmCb(OnClickSelectConfirm);
			kurotatoShopSelectCard.SetBuildTagClickCb(OnClickBuildTag);
			kurotatoShopSelectCard.SetAttrPreviewCb(OnCardAttrPreview);
			return kurotatoShopSelectCard;
		});
	}

	private void CreateItemLayout()
	{
		WeaponLayout = new GenericLayout<KurotatoWeaponSmallItemGrid, IKurotatoSmallItemGridData>((UUILayoutBase)(object)GetHorizontalLayout(13), () =>
		{
			KurotatoWeaponSmallItemGrid kurotatoWeaponSmallItemGrid = new KurotatoWeaponSmallItemGrid(needComposeFx: true);
			kurotatoWeaponSmallItemGrid.BindCallback(OnClickWeaponGrid);
			return kurotatoWeaponSmallItemGrid;
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.KurotatoOnShopDataChanged, (Action)OnUpgradeRewardChanged);
		EventSystem.Instance.Add(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Add<int>(EEventName.KurotatoOnWeaponRefined, OnWeaponRefined);
		EventSystem.Instance.Add<int, bool>(EEventName.KurotatoOnItemUpdate, OnItemUpdate);
		EventSystem.Instance.Add(EEventName.KurotatoOnNextWaveTypeUpdate, (Action)OnNextWaveTypeUpdate);
		KurotatoModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(EKurotatoSystemVarType.Gold.ToEnumString(), OnCurrencyUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.KurotatoOnShopDataChanged, (Action)OnUpgradeRewardChanged);
		EventSystem.Instance.Remove(EEventName.KurotatoOnWeaponUpdate, (Action)OnUpdateWeapon);
		EventSystem.Instance.Remove<int>(EEventName.KurotatoOnWeaponRefined, OnWeaponRefined);
		EventSystem.Instance.Remove<int, bool>(EEventName.KurotatoOnItemUpdate, OnItemUpdate);
		EventSystem.Instance.Remove(EEventName.KurotatoOnNextWaveTypeUpdate, (Action)OnNextWaveTypeUpdate);
		KurotatoModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(EKurotatoSystemVarType.Gold.ToEnumString(), OnCurrencyUpdate);
	}

	protected override void OnStart()
	{
		PendingShopRefreshAnim = true;
		RefreshWave();
		CommonPopupPanel.SetTitleLocalText("Kurotato_Shop_Title");
	}

	protected override void OnBeforeShow()
	{
		CommonPopupPanel.HideAttrChangeFx();
		OnUpgradeRewardChanged();
	}

	private void RefreshSelectLayout()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		List<KurotatoShopProductPbData> shopData = instance.GetShopData();
		List<IKurotatoShopSelectCardData> list = new List<IKurotatoShopSelectCardData>();
		foreach (KurotatoShopProductPbData item in shopData)
		{
			EKurotatoCardType eKurotatoCardType = ((item.ItemData != null) ? EKurotatoCardType.Item : EKurotatoCardType.Weapon);
			int num = ((eKurotatoCardType == EKurotatoCardType.Item) ? item.ItemData.ItemId : item.WeaponData.WeaponId);
			list.Add(new KurotatoShopSelectCardData
			{
				Id = num,
				SelectionId = item.SelectionId,
				OriginalCost = item.OriginalCost,
				Cost = item.Cost,
				CardType = eKurotatoCardType,
				HasBuy = item.IsBought,
				IsRecommend = ((eKurotatoCardType == EKurotatoCardType.Item) ? instance.IsRecommendItem(num) : instance.IsRecommendWeapon(num)),
				IsLock = item.IsLocked
			});
		}
		if (IsSelectDataSame(list))
		{
			return;
		}
		CommonPopupPanel.ClearAttrPreview();
		foreach (KurotatoShopSelectCard item2 in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			item2.CloseBuildInfo();
			item2.ClearAttrPreviewSelection();
		}
		bool flag = list.Count > 0;
		ItemSelectLayout.RefreshByData(list, () =>
		{
			RefreshCardsComposeState();
		}, PendingShopRefreshAnim & flag);
		if (flag)
		{
			PendingShopRefreshAnim = false;
			RefreshWeaponLayout();
		}
	}

	private bool IsSelectDataSame(List<IKurotatoShopSelectCardData> newData)
	{
		IReadOnlyList<IKurotatoShopSelectCardData> datas = ItemSelectLayout.GetDatas();
		if (datas.Count != newData.Count)
		{
			return false;
		}
		for (int i = 0; i < newData.Count; i++)
		{
			IKurotatoShopSelectCardData kurotatoShopSelectCardData = datas[i];
			IKurotatoShopSelectCardData kurotatoShopSelectCardData2 = newData[i];
			if (kurotatoShopSelectCardData.Id != kurotatoShopSelectCardData2.Id || kurotatoShopSelectCardData.SelectionId != kurotatoShopSelectCardData2.SelectionId || kurotatoShopSelectCardData.OriginalCost != kurotatoShopSelectCardData2.OriginalCost || kurotatoShopSelectCardData.Cost != kurotatoShopSelectCardData2.Cost || kurotatoShopSelectCardData.CardType != kurotatoShopSelectCardData2.CardType || kurotatoShopSelectCardData.HasBuy != kurotatoShopSelectCardData2.HasBuy || kurotatoShopSelectCardData.IsRecommend != kurotatoShopSelectCardData2.IsRecommend || kurotatoShopSelectCardData.IsLock != kurotatoShopSelectCardData2.IsLock)
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshWave()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		UUIText text = GetText(3);
		if (instance.GetIsSpecialWave())
		{
			text.ShowTextNew("Kurotato_Special_Boss");
			return;
		}
		text.SetText($"{instance.BattleData.GetBatch()}/{instance.BattleData.GetMaxBatch()}", true);
	}

	private void RefreshRefreshInfo()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		int refreshCost = instance.GetRefreshCost();
		UUIText text = GetText(7);
		text.SetText($"{refreshCost}", true);
		((UUIItem)GetText(8)).SetUIActive(false);
		bool flag = instance.BattleData.GetCurrencyCount() < refreshCost;
		((UUISelectableComponent)GetButton(6)).SetSelfInteractive(!flag);
		bool flag2 = flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}

	private void RefreshWeaponLayout(int? composeIncId = null)
	{
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		ComposeHighlight = KurotatoModel.Instance.GetComposeHighlight();
		HashSet<int> arrowIncIds = ComposeHighlight.ArrowIncIds;
		List<IKurotatoSmallItemGridData> list = new List<IKurotatoSmallItemGridData>();
		foreach (IKurotatoWeaponData item in holdWeaponData)
		{
			list.Add(new KurotatoSmallItemGridData
			{
				Type = EKurotatoCardType.Weapon,
				Id = item.WeaponId,
				IncId = item.IncId,
				Count = 1,
				PlayComposeFx = (composeIncId.HasValue && item.IncId == composeIncId.Value),
				ShowArrow = arrowIncIds.Contains(item.IncId)
			});
		}
		if (composeIncId.HasValue || !IsWeaponDataSame(list))
		{
			WeaponLayout.RefreshByData(list);
		}
	}

	private bool IsWeaponDataSame(List<IKurotatoSmallItemGridData> newData)
	{
		IReadOnlyList<IKurotatoSmallItemGridData> datas = WeaponLayout.GetDatas();
		if (datas.Count != newData.Count)
		{
			return false;
		}
		for (int i = 0; i < newData.Count; i++)
		{
			if (datas[i].Id != newData[i].Id || datas[i].IncId != newData[i].IncId || datas[i].ShowArrow != newData[i].ShowArrow)
			{
				return false;
			}
		}
		return true;
	}

	private void RefreshWaveTip()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		KurotatoConfig instance2 = KurotatoConfig.Instance;
		int curLevelId = instance.GetCurLevelId();
		int batch = instance.BattleData.GetBatch();
		List<KurotatoWave> list = instance2.GetWaveByLevelId(curLevelId) ?? new List<KurotatoWave>();
		int nextWaveNum = instance.GetNextWaveNum();
		int num = ((nextWaveNum != 0) ? nextWaveNum : (batch + 1));
		Nullable val = null;
		foreach (KurotatoWave item in list)
		{
			KurotatoWave current = item;
			if (current.Wave == num)
			{
				val = current;
				break;
			}
		}
		bool flag = val.HasValue && instance2.WaveHasRiskType(val.Value, EKurotatoRiskType.BOSS);
		bool isNextWaveSpecial = instance.GetIsNextWaveSpecial();
		int num2 = 0;
		foreach (KurotatoWave item2 in list)
		{
			KurotatoWave current2 = item2;
			if (current2.Wave >= num && current2.IsPowerWave)
			{
				num2 = current2.Wave;
				break;
			}
		}
		bool flag2 = num2 == num;
		bool flag3 = num2 > num;
		GetItem(15).SetUIActive(isNextWaveSpecial);
		GetItem(11).SetUIActive(!isNextWaveSpecial & flag);
		GetItem(16).SetUIActive((!isNextWaveSpecial && !flag) & flag2);
		GetItem(10).SetUIActive((!isNextWaveSpecial && !flag && !flag2) & flag3);
		if (flag3)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "PrefabTextItem_3621275509_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num2.ToString()));
		}
	}

	private void OnClickSelectConfirm(int selectionId)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		List<KurotatoShopProductPbData> shopData = KurotatoModel.Instance.GetShopData();
		bool flag = false;
		for (int i = 0; i < shopData.Count; i++)
		{
			if (shopData[i].SelectionId == selectionId && shopData[i].IsBought)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		KurotatoShopProductPbData val = null;
		for (int j = 0; j < shopData.Count; j++)
		{
			if (shopData[j].SelectionId == selectionId)
			{
				val = shopData[j];
				break;
			}
		}
		if (((val != null) ? val.ItemData : null) != null && IsShopItemQuantityMax(val.ItemData.ItemId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Item_Quantity_Max");
			return;
		}
		if (((val != null) ? val.WeaponData : null) != null)
		{
			List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
			Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
			int num;
			if (!activityConfig.HasValue)
			{
				num = holdWeaponData.Count;
			}
			else
			{
				KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
				num = valueOrDefault.WeaponCount;
			}
			int num2 = num;
			int weaponId = val.WeaponData.WeaponId;
			if (holdWeaponData.Count >= num2 && !KurotatoModel.Instance.CanComposeWeapon(weaponId))
			{
				string textId = (CanComposeAnyHoldWeapon() ? "Kurotato_Weapon_CouldSynthesis" : "Kurotato_Weapon_Quantity_Max");
				ScrollingTipsController.Instance.ShowTipsByTextId(textId);
				return;
			}
		}
		UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoShopProductSelect(selectionId));
	}

	private bool IsShopItemQuantityMax(int itemId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(itemId);
		if (!itemConfigByItemId.HasValue)
		{
			return false;
		}
		int holdItemCount = KurotatoModel.Instance.GetHoldItemCount(itemId);
		KurotatoItem value = itemConfigByItemId.Value;
		return holdItemCount >= value.MaxStackCount;
	}

	private bool CanComposeAnyHoldWeapon()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		for (int i = 0; i < holdWeaponData.Count; i++)
		{
			Nullable weaponConfigByWeaponId = instance.GetWeaponConfigByWeaponId(holdWeaponData[i].WeaponId);
			if (!weaponConfigByWeaponId.HasValue)
			{
				continue;
			}
			KurotatoWeapon value = weaponConfigByWeaponId.Value;
			int maxQualityByGroupId = instance.GetMaxQualityByGroupId(value.GroupId);
			value = weaponConfigByWeaponId.Value;
			if (value.Quality >= maxQualityByGroupId)
			{
				continue;
			}
			for (int j = i + 1; j < holdWeaponData.Count; j++)
			{
				Nullable weaponConfigByWeaponId2 = instance.GetWeaponConfigByWeaponId(holdWeaponData[j].WeaponId);
				if (!weaponConfigByWeaponId2.HasValue)
				{
					continue;
				}
				value = weaponConfigByWeaponId2.Value;
				int groupId = value.GroupId;
				value = weaponConfigByWeaponId.Value;
				if (groupId == value.GroupId)
				{
					value = weaponConfigByWeaponId2.Value;
					int quality = value.Quality;
					value = weaponConfigByWeaponId.Value;
					if (quality == value.Quality)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void OnUpgradeRewardChanged()
	{
		RefreshSelectLayout();
		RefreshRefreshInfo();
		RefreshWaveTip();
	}

	private void OnUpdateWeapon()
	{
		RefreshWeaponLayout();
		RefreshSelectLayout();
		RefreshCardsComposeState();
		RefreshCardsBuildTagLevel();
	}

	private void OnWeaponRefined(int newWeaponIncId)
	{
		RefreshWeaponLayout(newWeaponIncId);
		RefreshCardsComposeState();
	}

	private void OnItemUpdate(int itemId, bool bIsAdd)
	{
		RefreshWaveTip();
		foreach (KurotatoShopSelectCard item in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			item.RefreshHoldNum();
		}
	}

	private void OnNextWaveTypeUpdate()
	{
		RefreshWaveTip();
	}

	private void RefreshCardsComposeState()
	{
		HashSet<int> upgradeSelectionIds = ComposeHighlight.UpgradeSelectionIds;
		foreach (KurotatoShopSelectCard item in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			item.SetComposeUpgradeVisible(upgradeSelectionIds.Contains(item.GetSelectionId()));
		}
	}

	private void RefreshCardsBuildTagLevel()
	{
		foreach (KurotatoShopSelectCard item in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			item.RefreshBuildTagLevel();
		}
	}

	private void OnCurrencyUpdate(VarDefinePb? lastVarDefine, VarDefinePb newVarDefine)
	{
		foreach (KurotatoShopSelectCard item in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			item.RefreshCurrencyState();
		}
		RefreshRefreshInfo();
	}

	private void OnClickRefresh()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		List<KurotatoShopProductPbData> shopData = instance.GetShopData();
		bool flag = shopData.Count > 0;
		for (int i = 0; i < shopData.Count; i++)
		{
			if (shopData[i].IsBought || !shopData[i].IsLocked)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_KurotatoShopReflashFail_Text");
			return;
		}
		if (instance.BattleData.GetCurrencyCount() < instance.GetRefreshCost())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Kurotato_Insufficient_Gold_Coins");
			return;
		}
		PendingShopRefreshAnim = true;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(KurotatoController.Instance.RequestKurotatoShopRewardRefresh(), (Action<bool>)((bool success) =>
		{
			if (!success)
			{
				PendingShopRefreshAnim = false;
			}
		})));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2)
		{
			return null;
		}
		string text = configParams[0];
		if (!int.TryParse(configParams[1], out var result))
		{
			return null;
		}
		int num = result - 1;
		if (num < 0)
		{
			return null;
		}
		switch (text)
		{
		case "WeaponSlot":
		{
			UUIItem val = (WeaponLayout?.GetLayoutItemByIndex(num))?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "ShopCard":
		case "ShopCardLock":
		case "ShopCardDes":
		{
			KurotatoShopSelectCard kurotatoShopSelectCard = ItemSelectLayout?.GetLayoutItemByIndex(num);
			if (kurotatoShopSelectCard == null)
			{
				return null;
			}
			if (text == "ShopCard")
			{
				UUIItem rootItem = kurotatoShopSelectCard.GetRootItem();
				if (rootItem == null)
				{
					return null;
				}
				return new UUIItem[2] { rootItem, rootItem };
			}
			return kurotatoShopSelectCard.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		case "ShopRecommend":
			return GetNthRecommendCard(num)?.GetGuideUiItemAndUiItemForShowEx(configParams);
		case "ShopBuildTag":
			return GetNthBuildTagCard(num)?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}

	private KurotatoShopSelectCard? GetNthRecommendCard(int idx)
	{
		List<KurotatoShopSelectCard> list = ItemSelectLayout?.GetLayoutItemList();
		if (list == null)
		{
			return null;
		}
		int num = 0;
		foreach (KurotatoShopSelectCard item in list)
		{
			if (item.IsRecommend())
			{
				if (num == idx)
				{
					return item;
				}
				num++;
			}
		}
		return null;
	}

	private KurotatoShopSelectCard? GetNthBuildTagCard(int idx)
	{
		List<KurotatoShopSelectCard> list = ItemSelectLayout?.GetLayoutItemList();
		if (list == null)
		{
			return null;
		}
		int num = 0;
		foreach (KurotatoShopSelectCard item in list)
		{
			if (item.HasBuildTag())
			{
				if (num == idx)
				{
					return item;
				}
				num++;
			}
		}
		return null;
	}

	private bool HasAvailableShopItem()
	{
		KurotatoModel instance = KurotatoModel.Instance;
		int currencyCount = instance.BattleData.GetCurrencyCount();
		List<KurotatoShopProductPbData> shopData = instance.GetShopData();
		for (int i = 0; i < shopData.Count; i++)
		{
			if (!shopData[i].IsBought && currencyCount >= shopData[i].Cost)
			{
				return true;
			}
		}
		return false;
	}

	private void OpenNotBuyConfirm(bool isEndLess)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KurotatoNotBuyConfirm);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "Text_ItemRecycleConfirmToggle_text";
		confirmBoxDataNew.SetToggleFunction(OnToggleNotBuyConfirm);
		Action value = () =>
		{
			KurotatoModel.Instance.HideShopNotBuyConfirmBox = false;
		};
		confirmBoxDataNew.FunctionMap[0] = value;
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoEndShopStep(isEndLess));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickGo()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (KurotatoModel.Instance.HideShopNotBuyConfirmBox || !HasAvailableShopItem())
		{
			UniTaskExtensions.Forget<bool>(KurotatoController.Instance.RequestKurotatoEndShopStep(isEndLess: false));
		}
		else
		{
			OpenNotBuyConfirm(isEndLess: false);
		}
	}

	private void OnToggleNotBuyConfirm(bool isSelectedOn)
	{
		KurotatoModel.Instance.HideShopNotBuyConfirmBox = isSelectedOn;
	}

	private void OnClickWeaponGrid(IKurotatoSmallItemGridData data, EToggleState state, int gridIndex)
	{
		WeaponLayout.GetLayoutItemByIndex(gridIndex)?.SetSelected(bSelected: false);
		List<IKurotatoWeaponData> holdWeaponData = KurotatoModel.Instance.GetHoldWeaponData();
		List<KurotatoCardTip> list = new List<KurotatoCardTip>();
		foreach (IKurotatoWeaponData item in holdWeaponData)
		{
			list.Add(new KurotatoCardTip
			{
				CardType = EKurotatoCardType.Weapon,
				SelectId = item.IncId
			});
		}
		List<int> list2 = new List<int>();
		foreach (IKurotatoWeaponData item2 in holdWeaponData)
		{
			list2.Add(item2.SellPrice);
		}
		int index = 0;
		for (int i = 0; i < holdWeaponData.Count; i++)
		{
			if (holdWeaponData[i].IncId == data.IncId)
			{
				index = i;
				break;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.KurotatoPopupItemDetailView, new KurotatoPopupItemDetailOpenParam
		{
			Index = index,
			CardData = list,
			Price = list2
		}, (bool success, int viewId) =>
		{
			if (success)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnClickBuildTag(int selectionId, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			return;
		}
		foreach (KurotatoShopSelectCard layoutItem in ItemSelectLayout.GetLayoutItemList())
		{
			if (layoutItem.GetSelectionId() != selectionId)
			{
				layoutItem.ClearBuildTagSelection();
			}
		}
	}

	private void OnCardAttrPreview(int selectionId, bool active, IReadOnlyList<IKurotatoAttrPreviewDelta> deltas)
	{
		if (!active)
		{
			CommonPopupPanel.ClearAttrPreview();
			return;
		}
		CommonPopupPanel.ShowAttrPreview(deltas);
		foreach (KurotatoShopSelectCard item in ItemSelectLayout?.GetLayoutItemList() ?? new List<KurotatoShopSelectCard>())
		{
			if (item.GetSelectionId() != selectionId)
			{
				item.ClearAttrPreviewSelection();
			}
		}
	}
}
