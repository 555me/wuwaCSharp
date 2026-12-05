using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTokenOverView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class ERoguelikeTokenOverViewDefine
	{
		public const int CaptionItem = 0;

		public const int LoopScrollView = 1;

		public const int LoopScrollItem = 2;

		public const int TxtNum = 3;

		public const int TxtElementCount = 4;

		public const int TexElementIcon = 5;

		public const int TxtEffect = 6;

		public const int TxtDescription = 7;

		public const int UnlockRewardItem = 8;

		public const int TexItemIcon = 9;

		public const int TexItemQuality = 10;

		public const int TxtItemName = 11;

		public const int TokenGridContent = 12;

		public const int TipsItem = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeTokenOverView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected Obj, but got Unknown
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeTokenOverView roguelikeTokenOverView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					SeasonData val = (SeasonData)roguelikeTokenOverView.OpenParam;
					roguelikeTokenOverView.SeasonId = val.SeasonId;
					IEnumerator<RoguelikeToken> enumerator = val.RoguelikeTokenList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoguelikeToken current = enumerator.Current;
							roguelikeTokenOverView.DataMap[current.Id] = current.IsReceive;
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (roguelikeTokenOverView.CommonGridItem == null)
					{
						roguelikeTokenOverView.CommonGridItem = new RogueTokenCommonItemSmallItemGrid();
						roguelikeTokenOverView.CommonGridItem.Initialize(((UActorComponent)roguelikeTokenOverView.GetItem(8)).GetOwner());
					}
					roguelikeTokenOverView.CommonGridItem.SetActive(visibility: false);
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(roguelikeTokenOverView.ProxyCreate, roguelikeTokenOverView.ToggleCallBack, roguelikeTokenOverView.GetCommonData);
					UUILoopScrollViewComponent? loopScrollViewComponent = roguelikeTokenOverView.GetLoopScrollViewComponent(1);
					AActor owner = ((UActorComponent)roguelikeTokenOverView.GetItem(2)).GetOwner();
					roguelikeTokenOverView.LoopScrollView = new LoopScrollView<RoguelikeTokenGrid, RogueTokenData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), roguelikeTokenOverView.CreateLoopScrollItem);
					roguelikeTokenOverView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(roguelikeTokenOverView.GetItem(0), data, roguelikeTokenOverView.OnCloseClick);
					roguelikeTokenOverView.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.RoguelikeTokenOverView);
					int count = roguelikeTokenOverView.TabDataList.Count;
					UniTask val2 = roguelikeTokenOverView.TabComponent.RefreshTabItemByLengthAsync(count);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	public TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	public List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	public Dictionary<long, bool> DataMap = new Dictionary<long, bool>();

	public int SeasonId;

	private RogueTokenCommonItemSmallItemGrid? CommonGridItem;

	public LoopScrollView<RoguelikeTokenGrid, RogueTokenData>? LoopScrollView;

	public RoguelikeTokenGrid? LastSelectGrid;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeSelectToken, (Delegate)new Action<RoguelikeTokenGrid>(RefreshDetail));
		EventSystem.Instance.Add(EEventName.RoguelikeGetTokenReward, (Action)RoguelikeGetTokenReward);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeSelectToken, (Delegate)new Action<RoguelikeTokenGrid>(RefreshDetail));
		EventSystem.Instance.Remove(EEventName.RoguelikeGetTokenReward, (Action)RoguelikeGetTokenReward);
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		IReadOnlyList<RogueToken> allData = RoguelikeConfig.Instance.GetRogueTokenBySeasonId(SeasonId);
		List<RogueTokenData> data = new List<RogueTokenData>();
		int unlockCount = 0;
		Action<EPerkType?> action = (EPerkType? perkType) =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			foreach (RogueToken item2 in allData)
			{
				RogueToken current = item2;
				Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(current.Token);
				if (perkType.HasValue)
				{
					RogueBuffPool value = rogueBuffConfig.Value;
					if (value.PerkType != (int)perkType.Value)
					{
						continue;
					}
				}
				bool? isReceive = (DataMap.TryGetValue(current.Token, out var value2) ? new bool?(value2) : ((bool?)null));
				RogueTokenData item = new RogueTokenData
				{
					IsReceive = isReceive,
					Config = current
				};
				if (isReceive.HasValue)
				{
					unlockCount++;
				}
				data.Add(item);
			}
		};
		switch (index)
		{
		case 0:
			action(null);
			break;
		case 1:
			action(EPerkType.Common);
			break;
		case 2:
			action(EPerkType.CommonRole);
			break;
		}
		GetItem(13).SetUIActive(false);
		LoopScrollView.ReloadData(data);
		LoopScrollView.ScrollToGridIndex(0);
		LoopScrollView.SelectGridProxy(0, fireEvent: true);
		LoopScrollView.RefreshAllGridProxies();
		GetItem(12).SetUIActive(data.Count > 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Roguelike_TokenOverView_Collect", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { unlockCount, data.Count }));
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	protected RoguelikeTokenGrid CreateLoopScrollItem()
	{
		return new RoguelikeTokenGrid();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		TabComponent.SelectToggleByIndex(0);
	}

	protected void OnCloseClick()
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	protected void RefreshDetail(RoguelikeTokenGrid grid)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		if (LastSelectGrid == grid)
		{
			return;
		}
		LastSelectGrid = grid;
		RogueTokenData data = grid.Data;
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		RogueToken value = data.Config.Value;
		Nullable rogueBuffConfig = instance.GetRogueBuffConfig(value.Token);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(11);
		RogueBuffPool value2 = rogueBuffConfig.Value;
		instance2.SetLocalTextNew(text, value2.BuffName);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text2 = GetText(6);
		value2 = rogueBuffConfig.Value;
		string buffDesc = value2.BuffDesc;
		value2 = rogueBuffConfig.Value;
		instance3.SetLocalTextNew(text2, buffDesc, value2.BuffDescParam());
		((UUIItem)GetText(7)).SetUIActive(false);
		value2 = rogueBuffConfig.Value;
		SetTextureByPath(value2.BuffIcon, GetTexture(9));
		RewardConfig instance4 = RewardConfig.Instance;
		value = data.Config.Value;
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(instance4.GetDropPackagePreview(value.DropId));
		TItem data2 = new TItem
		{
			ItemData = new InventoryDefine.GetItemData(list[0].Key, 0),
			Count = list[0].Value
		};
		int num = 10;
		int num2 = 0;
		value2 = rogueBuffConfig.Value;
		foreach (DicIntInt item in value2.BuffElementIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value3 = current.Value;
			num = key;
			num2 = value3;
		}
		((UUIItem)GetTexture(5)).SetUIActive(num < 10);
		((UUIItem)GetText(4)).SetUIActive(num < 10);
		if (num < 10)
		{
			Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(num);
			ElementInfo value4 = elementInfo.Value;
			SetTextureByPath(value4.Icon5, GetTexture(5));
			GetText(4).SetText(num2.ToString(), true);
		}
		CommonGridItem.Refresh(data2);
		CommonGridItem.SetActive(data.IsReceive != true);
		GetItem(13).SetUIActive(true);
	}

	protected void RoguelikeGetTokenReward()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		RogueTokenData data = LastSelectGrid.Data;
		if (!data.IsReceive.HasValue)
		{
			return;
		}
		RoguelikeController instance = RoguelikeController.Instance;
		int seasonId = SeasonId;
		RogueToken value = data.Config.Value;
		UniTaskExtensions.ContinueWith<bool>(instance.RoguelikeTokenReceiveRequest(seasonId, value.Id), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				data.IsReceive = true;
				CommonGridItem.SetActive(data.IsReceive != true);
			}
		}));
	}
}
