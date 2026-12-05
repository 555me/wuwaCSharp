using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Giant.View;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant;

public class GiantSystemCollectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantSystemCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantSystemCollectView giantSystemCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					giantSystemCollectView.LockTip = new GiantLockTipItem();
					UniTask val = giantSystemCollectView.LockTip.Init(giantSystemCollectView.GetItem(28));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				giantSystemCollectView.LockTip.SetHelpCallback(giantSystemCollectView.OnClickLockHelp);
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

	private GiantEcoNetType EcoType;

	private int IncId;

	private int LastTopQuality = -1;

	private int DisplayLevel = 1;

	private GenericLayout<GiantCollectItemGrid, GiantCollectItemData>? ItemLayout;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private PopupCaptionItem? Caption;

	private GiantLockTipItem? LockTip;

	private GiantBarTween? BarTween;

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (20, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (25, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (26, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (27, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickBtnPre));
		num++;
		span2[num] = (5, new Action(OnClickBtnNext));
		num++;
		span2[num] = (26, new Action(OnClickBtnGoto));
		num++;
		span2[num] = (27, new Action(OnClickBtnSubmit));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IGiantSystemCollectOpenParam giantSystemCollectOpenParam = OpenParam as IGiantSystemCollectOpenParam;
		EcoType = giantSystemCollectOpenParam.EcoType;
		IncId = giantSystemCollectOpenParam.IncId;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(24);
		object obj;
		if (scrollViewWithScrollbar == null)
		{
			obj = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent();
			obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UUILayoutBase val = (UUILayoutBase)((obj is UUILayoutBase) ? obj : null);
		if (val != null)
		{
			ItemLayout = new GenericLayout<GiantCollectItemGrid, GiantCollectItemData>(val, () => new GiantCollectItemGrid());
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(19);
		object obj2;
		if (scrollViewWithScrollbar2 == null)
		{
			obj2 = null;
		}
		else
		{
			AUIBaseActor content2 = ((UUIScrollViewComponent)scrollViewWithScrollbar2).GetContent();
			obj2 = ((content2 != null) ? ((AActor)content2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
		}
		UUILayoutBase val2 = (UUILayoutBase)((obj2 is UUILayoutBase) ? obj2 : null);
		if (val2 != null)
		{
			RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>(val2, () => new CommonItemSmallItemGrid
			{
				ShowReceivedCallBack = (TItem data) => DisplayLevel < GetDisplayLevelFromStage()
			});
		}
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		Caption.SetHelpBtnActive(state: false);
		BarTween = new GiantBarTween(GetSprite(7), GetSprite(6));
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		BarTween?.Destroy();
		BarTween = null;
		GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(LastTopQuality, IncId);
	}

	private void Refresh()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		IGiantEcoDisplayConfig config = GiantDefine.EcoDisplayConfigs[EcoType];
		GiantEcoNetStatus ecoStatus = GiantModel.Instance.GetEcoStatus(EcoType);
		DisplayLevel = GetDisplayLevelFromStage();
		RefreshStateVisibility(ecoStatus);
		RefreshIcon(config, ecoStatus);
		RefreshTextAndColor(config, ecoStatus);
		RefreshProgress();
		RefreshItemList(ecoStatus);
		RefreshLevelBrowse();
		RefreshRewardList();
		RefreshSubmitBtnState();
	}

	private void RefreshStateVisibility(GiantEcoNetStatus status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)status == 0;
		bool flag2 = (int)status == 3;
		bool flag3 = !flag2;
		if (flag)
		{
			LockTip?.SetTipText(GiantConfig.GetEcoLockHintText(EcoType));
		}
		UUIItem? item = GetItem(28);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(29);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
		UUIItem? item3 = GetItem(21);
		if (item3 != null)
		{
			item3.SetUIActive(flag3);
		}
		UUIButtonComponent? button = GetButton(22);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIButtonComponent? button2 = GetButton(27);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag3 && !flag);
			}
		}
		UUIItem? item4 = GetItem(18);
		if (item4 != null)
		{
			item4.SetUIActive(!flag2);
		}
	}

	private void RefreshIcon(IGiantEcoDisplayConfig config, GiantEcoNetStatus status)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(config.IconSpriteNormal);
		TrySetSpriteByPath(resourcePath, GetSprite(2), setSize: false);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(config.IconSpriteActive);
		TrySetSpriteByPath(resourcePath2, GetSprite(1), setSize: false);
	}

	private void RefreshTextAndColor(IGiantEcoDisplayConfig config, GiantEcoNetStatus status)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(config.OutlineColorHex);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(GiantConfig.ResolveLocalTextOrKey(config.MindsetNameKey), true);
		}
		SetTextOutline(3, color);
		RefreshLevelDesc();
		RefreshFeatureActivation();
	}

	private void RefreshLevelDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelUnlock = GiantConfig.GetLevelUnlock(EcoType, DisplayLevel);
		int displayLevelFromStage = GetDisplayLevelFromStage();
		int num;
		object obj;
		GiantLevelUnlock valueOrDefault;
		if (DisplayLevel >= displayLevelFromStage)
		{
			num = ((displayLevelFromStage >= GetMaxLevel()) ? 1 : 0);
			if (num == 0)
			{
				if (!levelUnlock.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = levelUnlock.GetValueOrDefault();
					obj = valueOrDefault.PreUnlockDesc;
				}
				goto IL_006e;
			}
		}
		else
		{
			num = 1;
		}
		if (!levelUnlock.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = levelUnlock.GetValueOrDefault();
			obj = valueOrDefault.PostUnlockDesc1;
		}
		goto IL_006e;
		IL_006e:
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		object obj2;
		if (num == 0)
		{
			obj2 = "";
		}
		else if (!levelUnlock.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = levelUnlock.GetValueOrDefault();
			obj2 = valueOrDefault.PostUnlockDesc2;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string text2 = (string)obj2;
		bool flag = text != "";
		bool flag2 = text2 != "";
		UUIText? text3 = GetText(13);
		if (text3 != null)
		{
			text3.SetText(flag ? GiantConfig.ResolveLocalTextOrKey(text) : "", true);
		}
		UUISprite? sprite = GetSprite(12);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUIText? text4 = GetText(17);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(flag2);
		}
		UUISprite? sprite2 = GetSprite(16);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag2);
		}
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (flag2)
		{
			UUIText? text5 = GetText(17);
			if (text5 != null)
			{
				text5.SetText(GiantConfig.ResolveLocalTextOrKey(text2), true);
			}
		}
		RefreshTitles();
	}

	private void RefreshTitles()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DisplayLevel >= GetMaxLevel();
		string textKey = (flag ? GiantConfig.GetTextKeyTraitTitleMax() : GiantConfig.GetTextKeyTraitTitleUpgrade());
		UUIText? text = GetText(32);
		if (text != null)
		{
			text.SetText(GiantConfig.ResolveLocalTextOrKey(textKey), true);
		}
		string text2 = (flag ? GiantConfig.GetRewardTitleOfferingText(EcoType) : GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTextKeyRewardTitleUpgrade()));
		UUIText? text3 = GetText(30);
		if (text3 != null)
		{
			text3.SetText(text2, true);
		}
	}

	private void RefreshFeatureActivation()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		int displayLevelFromStage = GetDisplayLevelFromStage();
		bool flag = DisplayLevel < displayLevelFromStage || displayLevelFromStage >= GetMaxLevel();
		UUISprite sprite = GetSprite(12);
		UUISprite sprite2 = GetSprite(16);
		UUIText text = GetText(13);
		UUIText text2 = GetText(17);
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		if (sprite2 != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag3, ref val);
		}
		if (text != null)
		{
			bool flag4 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag4, ref val);
		}
		if (text2 != null)
		{
			bool flag5 = flag;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag5, ref val);
		}
	}

	private void SetTextOutline(int name, FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(name);
		if (text != null)
		{
			text.SetFontOutlineColor(color);
		}
	}

	private void RefreshItemList(GiantEcoNetStatus status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)status == 3;
		bool flag2 = !flag;
		if (flag)
		{
			UUIText? text = GetText(10);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(24);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag2);
			}
		}
		if (!flag2)
		{
			ItemLayout?.RefreshByData(Array.Empty<GiantCollectItemData>());
		}
		else
		{
			RefreshItemGrids();
		}
	}

	private void RefreshItemGrids()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		bool value = (int)GiantModel.Instance.GetEcoStatus(EcoType) == 3;
		int[] ecoItemIds = GiantConfig.GetEcoItemIds(EcoType);
		List<GiantCollectItemData> list = new List<GiantCollectItemData>();
		int[] array = ecoItemIds;
		foreach (int itemId in array)
		{
			list.Add(new GiantCollectItemData
			{
				ItemId = itemId,
				IsLocked = IsItemLocked(itemId),
				IsDelivered = value,
				OnClick = OnClickItem
			});
		}
		ItemLayout?.RefreshByData(list);
	}

	private void RefreshRewardList()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (RewardLayout == null)
		{
			return;
		}
		Nullable deliveryReward = GiantConfig.GetDeliveryReward(EcoType);
		if (!deliveryReward.HasValue)
		{
			RewardLayout.RefreshByData(Array.Empty<TItem>());
			return;
		}
		GiantDeliveryReward value = deliveryReward.Value;
		RewardConfig instance = RewardConfig.Instance;
		int maxLevel = GetMaxLevel();
		if (DisplayLevel >= maxLevel)
		{
			List<TItem> dropPackagePreviewItemListByIdList = instance.GetDropPackagePreviewItemListByIdList(new List<int> { value.MaxLevelDropId });
			RewardLayout.RefreshByData(dropPackagePreviewItemListByIdList);
		}
		else
		{
			int[] array = value.GetDropIdsArray() ?? Array.Empty<int>();
			int? num = ((DisplayLevel - 1 < array.Length) ? new int?(array[DisplayLevel - 1]) : ((int?)null));
			List<TItem> dropPackagePreviewItemListByIdList2 = instance.GetDropPackagePreviewItemListByIdList(new List<int> { num ?? value.MaxLevelDropId });
			RewardLayout.RefreshByData(dropPackagePreviewItemListByIdList2);
		}
	}

	private int GetMaxLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int num = GiantConfig.GetEcoGoals(EcoType).Length;
		if (num <= 0)
		{
			return 1;
		}
		return num + 1;
	}

	private int GetDisplayLevelFromStage()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetDisplayLevelByValue((int)GiantModel.Instance.GetStableValue(EcoType));
	}

	private IGiantLevelSpan GetLevelSpan(int displayLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int[] ecoGoals = GiantConfig.GetEcoGoals(EcoType);
		if (displayLevel >= GetMaxLevel())
		{
			int num = ((ecoGoals.Length != 0) ? ecoGoals[^1] : 0);
			int num2 = GiantConfig.GetMaxStableValue(EcoType) - num;
			return new GiantLevelSpan
			{
				Start = num,
				Span = ((num2 > 0) ? num2 : 0)
			};
		}
		int num3 = ((displayLevel - 1 < ecoGoals.Length) ? ecoGoals[displayLevel - 1] : ((ecoGoals.Length != 0) ? ecoGoals[^1] : 0));
		int num4 = ((displayLevel > 1) ? ((displayLevel - 2 < ecoGoals.Length) ? ecoGoals[displayLevel - 2] : 0) : 0);
		int num5 = ((num3 - num4 > 0) ? (num3 - num4) : num3);
		return new GiantLevelSpan
		{
			Start = num4,
			Span = num5
		};
	}

	private void ApplyBarFill(double currentInLevel, double addedValue, double span, bool animatePreview)
	{
		UUISprite sprite = GetSprite(7);
		bool flag = span <= 0.0;
		UUIItem? item = GetItem(31);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
		bool flag2 = addedValue > 0.0;
		if (flag)
		{
			if (sprite != null)
			{
				sprite.SetFillAmount(1f);
			}
			SetPreviewFill(flag2 ? 1 : 0, animatePreview);
			return;
		}
		double num = Math.Max(0.0, Math.Min(currentInLevel / span, 1.0));
		double target = (flag2 ? Math.Max(0.0, Math.Min((currentInLevel + addedValue) / span, 1.0)) : 0.0);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)num);
		}
		SetPreviewFill(target, animatePreview);
	}

	private void SetPreviewFill(double target, bool animate)
	{
		UUISprite sprite = GetSprite(6);
		if (sprite != null)
		{
			if (animate && BarTween != null)
			{
				BarTween.PlayPreview(sprite, target, GiantDefine.YellowPreviewTime);
				return;
			}
			BarTween?.KillPreview();
			sprite.SetFillAmount((float)target);
		}
	}

	private void RefreshValueAddText(int addedValue)
	{
		UUIText text = GetText(9);
		if (addedValue > 0)
		{
			if (text != null)
			{
				text.SetText("+" + addedValue, true);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshProgress()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int displayLevelFromStage = GetDisplayLevelFromStage();
		IGiantLevelSpan levelSpan = GetLevelSpan(displayLevelFromStage);
		double num = GiantModel.Instance.GetStableValue(EcoType) - levelSpan.Start;
		double value = Math.Max(0.0, Math.Min(num, levelSpan.Span));
		bool flag = levelSpan.Span <= 0.0;
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"Lv.{displayLevelFromStage}", true);
		}
		UUIText? text2 = GetText(10);
		if (text2 != null)
		{
			text2.SetText(flag ? "MAX" : $"{value}/{levelSpan.Span}", true);
		}
		RefreshValueAddText(0);
		ApplyBarFill(num, 0.0, levelSpan.Span, animatePreview: false);
	}

	private void RefreshBrowseProgress()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int displayLevel = DisplayLevel;
		IGiantLevelSpan levelSpan = GetLevelSpan(displayLevel);
		double num = GiantModel.Instance.GetStableValue(EcoType) - levelSpan.Start;
		double value = Math.Max(0.0, Math.Min(num, levelSpan.Span));
		bool flag = levelSpan.Span <= 0.0;
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText($"Lv.{displayLevel}", true);
		}
		UUIText? text2 = GetText(10);
		if (text2 != null)
		{
			text2.SetText(flag ? "MAX" : $"{value}/{levelSpan.Span}", true);
		}
		RefreshValueAddText(0);
		ApplyBarFill(num, 0.0, levelSpan.Span, animatePreview: false);
	}

	private bool IsEcoWholeLocked()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		return (int)GiantModel.Instance.GetEcoStatus(EcoType) == 0;
	}

	private bool IsItemLocked(int itemId)
	{
		if (!IsEcoWholeLocked())
		{
			return GiantModel.Instance.GetItemLocked(itemId);
		}
		return true;
	}

	private void OnClickLockHelp()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GiantController.Instance.OpenUnlockConditionView(EcoType);
	}

	private void OnClickItem(int itemId)
	{
		if (IsEcoWholeLocked())
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyPreMainlineWholeLock()));
		}
		else if (IsItemLocked(itemId))
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyHighQualityLock()));
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(itemId);
		}
	}

	private IReadOnlyDictionary<int, int> CollectAllDeliverable()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (IsEcoWholeLocked())
		{
			return dictionary;
		}
		InventoryModel instance = InventoryModel.Instance;
		bool flag = (int)GiantModel.Instance.GetEcoStatus(EcoType) == 2;
		int maxDeliveryCount = GiantConfig.GetMaxDeliveryCount(EcoType);
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		int[] ecoItemIds = GiantConfig.GetEcoItemIds(EcoType);
		foreach (int num in ecoItemIds)
		{
			if (IsItemLocked(num))
			{
				continue;
			}
			int itemCountByConfigId = instance.GetItemCountByConfigId(num);
			if (itemCountByConfigId <= 0)
			{
				continue;
			}
			int num2 = itemCountByConfigId;
			if (!flag)
			{
				int itemQuality = GiantConfig.GetItemQuality(num);
				int num3 = (dictionary2.TryGetValue(itemQuality, out var value) ? value : maxDeliveryCount);
				num2 = Math.Min(itemCountByConfigId, num3);
				if (num2 <= 0)
				{
					continue;
				}
				dictionary2[itemQuality] = num3 - num2;
			}
			dictionary[num] = num2;
		}
		return dictionary;
	}

	private bool HasAnyDeliverable()
	{
		return CollectAllDeliverable().Count > 0;
	}

	private void RefreshSubmitBtnState()
	{
		UUIButtonComponent? button = GetButton(27);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(HasAnyDeliverable());
		}
	}

	private int GetDisplayLevelByValue(int value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GiantConfig.GetEcoLevelByValue(EcoType, value);
	}

	private void OnClickBtnPre()
	{
		SwitchLevel(-1);
	}

	private void OnClickBtnNext()
	{
		SwitchLevel(1);
	}

	private void SwitchLevel(int delta)
	{
		int num = DisplayLevel + delta;
		if (num >= 1 && num <= GetBrowseCap())
		{
			DisplayLevel = num;
			PlayOrReplaySequence("Switch");
			RefreshLevelBrowse();
			RefreshBrowseProgress();
			RefreshLevelDesc();
			RefreshFeatureActivation();
			RefreshRewardList();
		}
	}

	private int GetBrowseCap()
	{
		return GetMaxLevel();
	}

	private void RefreshLevelBrowse()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		int browseCap = GetBrowseCap();
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(DisplayLevel > 1);
			}
		}
		UUIButtonComponent? button2 = GetButton(5);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(DisplayLevel < browseCap);
			}
		}
	}

	private void OnClickBtnGoto()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GiantSystemQuestOpenParam param = new GiantSystemQuestOpenParam
		{
			EcoType = EcoType,
			GuideOnly = true
		};
		UiManager.Instance.OpenView(EUiViewName.GiantSystemQuestView, param);
	}

	private void OnClickBtnSubmit()
	{
		if (IsEcoWholeLocked())
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyPreMainlineWholeLock()));
			return;
		}
		IReadOnlyDictionary<int, int> readOnlyDictionary = CollectAllDeliverable();
		if (readOnlyDictionary.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyNoDeliverableItem()));
		}
		else
		{
			SubmitSelected(readOnlyDictionary);
		}
	}

	private void SubmitSelected(IReadOnlyDictionary<int, int> itemInfos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GiantModel.Instance.GetEcoStatus(EcoType) == 2)
		{
			GiantController.Instance.SendGiantMaxLevelDeliveryItemRequest(EcoType, itemInfos, OnDeliveryResponse);
		}
		else
		{
			GiantController.Instance.SendGiantDeliveryItemRequest(EcoType, itemInfos, OnDeliveryResponse);
		}
	}

	private void OnDeliveryResponse(GiantDeliveryItemResponse? response)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		OnDeliveryResponse((response == null) ? ((Nullable)null) : new Nullable(response.ErrorCode), (response != null) ? response.TopQuality : 0);
	}

	private void OnDeliveryResponse(GiantMaxLevelDeliveryItemResponse? response)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		OnDeliveryResponse((response == null) ? ((Nullable)null) : new Nullable(response.ErrorCode), (response != null) ? response.TopQuality : 0);
	}

	private void OnDeliveryResponse(Nullable errorCode, int topQuality)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (BarTween != null && errorCode.HasValue && errorCode == (Nullable)0)
		{
			LastTopQuality = topQuality;
			GiantModel.Instance.SetPendingPicEco(EcoType);
			CloseMe();
		}
	}
}
