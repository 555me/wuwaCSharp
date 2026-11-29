using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryItemCollectView : UiViewBase
{
	private enum EHonamiStoryItemCollectComponent
	{
		SvItemInfo,
		TogItem,
		PnlTxtTitle,
		TxtInfoTitle,
		TxtInfo,
		BtnReward,
		ItemCaption,
		TxtProgress,
		ItemLock,
		TexItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryItemCollectView honamiStoryItemCollectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				}
				honamiStoryItemCollectView.CaptionItem = new PopupCaptionItem();
				honamiStoryItemCollectView.CaptionItem.SetHelpCallBack(honamiStoryItemCollectView.OnClickHelpBtn);
				honamiStoryItemCollectView.CaptionItem.SetCloseCallBack(honamiStoryItemCollectView.OnClickCloseBtn);
				honamiStoryItemCollectView.ActData = HonamiStoryModel.Instance.GetActivityData();
				UniTask val2;
				if (honamiStoryItemCollectView.ActData != null)
				{
					honamiStoryItemCollectView.RewardBtn = new HonamiStoryItemCollectRewardBtn();
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = honamiStoryItemCollectView.GetScrollViewWithScrollbar(0);
					Func<HonamiStoryItemCollectItemView> gridProxyCreateFunction = honamiStoryItemCollectView.InitCollectItem;
					AActor owner = ((UActorComponent)honamiStoryItemCollectView.GetExtendToggle(1)).GetOwner();
					honamiStoryItemCollectView.PnlCollectItemList = new GenericScrollViewNew<HonamiStoryItemCollectItemView, HonamiStoryItemCollectionData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						honamiStoryItemCollectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemCollectView.GetItem(6)).GetOwner()),
						honamiStoryItemCollectView.RewardBtn.CreateThenShowByActorAsync(((UActorComponent)honamiStoryItemCollectView.GetItem(5)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				honamiStoryItemCollectView.CloseMe();
				goto end_IL_000e;
				IL_01cc:
				val.GetResult();
				honamiStoryItemCollectView.RefreshProgressTxt();
				honamiStoryItemCollectView.OnClickItem(0, honamiStoryItemCollectView.GetSortDataList()[0]);
				goto end_IL_000e;
				IL_014f:
				val.GetResult();
				if (honamiStoryItemCollectView.ActData.GetItemCollectionDataList().Count > 0)
				{
					val2 = honamiStoryItemCollectView.PnlCollectItemList.RefreshByDataAsync(honamiStoryItemCollectView.GetSortDataList(), playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01cc;
				}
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

	private HonamiStoryActivityData? ActData;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<HonamiStoryItemCollectItemView, HonamiStoryItemCollectionData> PnlCollectItemList;

	private HonamiStoryItemCollectionData? CurSelectItemData;

	private HonamiStoryItemCollectRewardBtn? RewardBtn;

	public HonamiStoryItemCollectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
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

	private HonamiStoryItemCollectItemView InitCollectItem()
	{
		return new HonamiStoryItemCollectItemView
		{
			OnClickToggleBack = OnClickItem,
			CanToggleChange = CanToggleChange
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryItemCollectGetReward, (Action)RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryItemCollectGetReward, (Action)RefreshView);
	}

	private void RefreshView()
	{
		RefreshProgressTxt();
		List<HonamiStoryItemCollectionData> sortDataList = GetSortDataList();
		PnlCollectItemList.GetGenericLayout().DeselectCurrentGridProxy();
		PnlCollectItemList.RefreshByData(sortDataList);
		OnClickItem(0, sortDataList[0]);
	}

	private void RefreshProgressTxt()
	{
		string text = GetUnLockItemNum().ToString();
		string text2 = ActData.GetItemCollectionDataList().Count.ToString();
		GetText(7).SetText(text + "/" + text2, true);
	}

	private int GetUnLockItemNum()
	{
		int num = 0;
		foreach (HonamiStoryItemCollectionData itemCollectionData in ActData.GetItemCollectionDataList())
		{
			if (itemCollectionData.State != EHonamiStoryCollectState.Unfinished)
			{
				num++;
			}
		}
		return num;
	}

	private List<HonamiStoryItemCollectionData> GetSortDataList()
	{
		if (ActData == null)
		{
			return new List<HonamiStoryItemCollectionData>();
		}
		Dictionary<EHonamiStoryCollectState, int> statePriority = new Dictionary<EHonamiStoryCollectState, int>
		{
			{
				EHonamiStoryCollectState.Finished,
				1
			},
			{
				EHonamiStoryCollectState.GotReward,
				2
			},
			{
				EHonamiStoryCollectState.Unfinished,
				3
			}
		};
		List<HonamiStoryItemCollectionData> list = new List<HonamiStoryItemCollectionData>(ActData.GetItemCollectionDataList());
		list.Sort((HonamiStoryItemCollectionData a, HonamiStoryItemCollectionData b) => statePriority[a.State] - statePriority[b.State]);
		return list;
	}

	private void OnClickItem(int gridIndex, HonamiStoryItemCollectionData data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		CurSelectItemData = data;
		PnlCollectItemList.SelectGridProxy(gridIndex);
		HonamiStoryItemCollection getConfig = data.GetConfig;
		SetTextureByPath(getConfig.Icon, GetTexture(9));
		UUITexture? texture = GetTexture(9);
		bool flag = data.State == EHonamiStoryCollectState.Unfinished;
		Nullable val = ((UUIItem)GetTexture(9)).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		GetItem(8).SetUIActive(data.State == EHonamiStoryCollectState.Unfinished);
		if (CurSelectItemData.State != EHonamiStoryCollectState.Unfinished)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), CurSelectItemData.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), CurSelectItemData.Desc);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), CurSelectItemData.Desc);
		}
		bool uIActive = CurSelectItemData.State != EHonamiStoryCollectState.Unfinished;
		GetItem(2).SetUIActive(uIActive);
		((UUIItem)GetText(4)).SetUIActive(uIActive);
		RewardBtn.RefreshView(CurSelectItemData);
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != PnlCollectItemList.GetSelectedIndex();
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(442);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
