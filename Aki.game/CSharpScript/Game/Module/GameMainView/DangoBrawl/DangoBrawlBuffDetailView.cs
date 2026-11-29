using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.GameMainView.DangoBrawl.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GameMainView.DangoBrawl;

public class DangoBrawlBuffDetailView : UiViewBase
{
	private enum EBuffComponent
	{
		TogLayout,
		TogItem,
		BuffScrollView,
		BuffLayout,
		BuffItem,
		BtnReviewSelfBuff,
		TexRoleSelf,
		TxtRoleSelf,
		BtnReviewOpponentBuff,
		TexRoleOpponent,
		TxtRoleOpponent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBuffDetailView _003C_003E4__this;

		private EDangoBrawlBuffType _003CjumpBuffType_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBuffDetailView dangoBrawlBuffDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlBuffDetailView.ViewOpenData = dangoBrawlBuffDetailView.OpenParam as DangoBrawlBuffDetailViewOpenData;
					dangoBrawlBuffDetailView.CurrentSide = dangoBrawlBuffDetailView.ViewOpenData.InitialSide;
					dangoBrawlBuffDetailView.CurrentBuffType = dangoBrawlBuffDetailView.ViewOpenData.JumpBuffType;
					dangoBrawlBuffDetailView.BuffDetailDataList = dangoBrawlBuffDetailView.GetSideBuffList(dangoBrawlBuffDetailView.CurrentSide);
					UUIHorizontalLayout? horizontalLayout = dangoBrawlBuffDetailView.GetHorizontalLayout(0);
					Func<DangoBrawlBattleBuffDetailTogItem> gridProxyCreateFunction = dangoBrawlBuffDetailView.CreateTogItem;
					AActor owner = ((UActorComponent)dangoBrawlBuffDetailView.GetItem(1)).GetOwner();
					dangoBrawlBuffDetailView.TogLayout = new GenericLayout<DangoBrawlBattleBuffDetailTogItem, EDangoBrawlBuffType>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = dangoBrawlBuffDetailView.GetScrollViewWithScrollbar(2);
					Func<DangoBrawlBattleBuffDetailItem> gridProxyCreateFunction2 = () => new DangoBrawlBattleBuffDetailItem();
					AActor owner2 = ((UActorComponent)dangoBrawlBuffDetailView.GetItem(4)).GetOwner();
					dangoBrawlBuffDetailView.BuffScrollView = new GenericScrollViewNew<DangoBrawlBattleBuffDetailItem, DangoBrawlBattleBuffDetailItemData>(scrollViewWithScrollbar, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					dangoBrawlBuffDetailView.RefreshRoleDisplay();
					dangoBrawlBuffDetailView.RefreshSideButtonState();
					_003CjumpBuffType_003E5__2 = dangoBrawlBuffDetailView.ViewOpenData.JumpBuffType;
					UniTask val = UniTask.WhenAll(new UniTask[1] { dangoBrawlBuffDetailView.TogLayout.RefreshByDataAsync(dangoBrawlBuffDetailView.BuffTypeList) });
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
				dangoBrawlBuffDetailView.TogLayout.SelectGridProxy(dangoBrawlBuffDetailView.GetBuffTypeIndex(_003CjumpBuffType_003E5__2));
				dangoBrawlBuffDetailView.RefreshBuffScroll(_003CjumpBuffType_003E5__2, dangoBrawlBuffDetailView.GetTargetScrollIndex(_003CjumpBuffType_003E5__2));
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
	private struct _003CRefreshBuffScrollAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBuffDetailView _003C_003E4__this;

		public List<DangoBrawlBattleBuffDetailItemData> dataList;

		public int scrollIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBuffDetailView dangoBrawlBuffDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlBuffDetailView.BuffScrollView.RefreshByDataAsync(dataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBuffScrollAsync_003Ed__21>(ref val2, ref this);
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
				if (scrollIndex >= 0)
				{
					UUIItem itemByIndex = dangoBrawlBuffDetailView.BuffScrollView.GetItemByIndex(scrollIndex);
					if (itemByIndex != null)
					{
						dangoBrawlBuffDetailView.BuffScrollView.LateScrollTo(itemByIndex);
					}
				}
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

	private readonly EDangoBrawlBuffType[] BuffTypeList = new EDangoBrawlBuffType[2]
	{
		EDangoBrawlBuffType.Buff,
		EDangoBrawlBuffType.DeBuff
	};

	private DangoBrawlBuffDetailViewOpenData? ViewOpenData;

	private EDangoBrawlBuffDetailSide CurrentSide;

	private EDangoBrawlBuffType CurrentBuffType;

	private List<DangoBrawlBattleBuffDetailItemData> BuffDetailDataList = new List<DangoBrawlBattleBuffDetailItemData>();

	private GenericLayout<DangoBrawlBattleBuffDetailTogItem, EDangoBrawlBuffType>? TogLayout;

	private GenericScrollViewNew<DangoBrawlBattleBuffDetailItem, DangoBrawlBattleBuffDetailItemData>? BuffScrollView;

	private int GetBuffTypeIndex(EDangoBrawlBuffType buffType)
	{
		int num = Array.IndexOf(BuffTypeList, buffType);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private List<DangoBrawlBattleBuffDetailItemData> GetSideBuffList(EDangoBrawlBuffDetailSide side)
	{
		return ((side == EDangoBrawlBuffDetailSide.Self) ? ViewOpenData.SelfSide : ViewOpenData.OpponentSide).BuffDetailDataList;
	}

	private List<DangoBrawlBattleBuffDetailItemData> GetBuffDetailDataListByType(EDangoBrawlBuffType buffType)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlBattleBuffDetailItemData> list = new List<DangoBrawlBattleBuffDetailItemData>();
		foreach (DangoBrawlBattleBuffDetailItemData buffDetailData in BuffDetailDataList)
		{
			Nullable buffConfigById = DangoBrawlConfig.Instance.GetBuffConfigById(buffDetailData.BaseData.ConfigId);
			if (!buffConfigById.HasValue)
			{
				continue;
			}
			DangoBrawlBuff value = buffConfigById.Value;
			if (value.BuffType == (int)buffType)
			{
				value = buffConfigById.Value;
				if (value.IsShow)
				{
					list.Add(buffDetailData);
				}
			}
		}
		return list;
	}

	private int GetTargetScrollIndex(EDangoBrawlBuffType buffType)
	{
		return GetBuffDetailDataListByType(buffType).FindIndex((DangoBrawlBattleBuffDetailItemData data) => data.IsSelected);
	}

	public DangoBrawlBuffDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickBtnReviewSelfBuff));
		num++;
		span2[num] = (8, new Action(OnClickBtnReviewOpponentBuff));
		BtnBindInfo = list2;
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

	protected override void OnBeforeShow()
	{
		ChildPopView?.SetTitleByTextIdAndArg("DangoBrawlBattleUIText_035");
	}

	private DangoBrawlBattleBuffDetailTogItem CreateTogItem()
	{
		return new DangoBrawlBattleBuffDetailTogItem
		{
			OnClickType = OnClickBuffType
		};
	}

	private void RefreshRoleDisplay()
	{
		DangoBrawlBuffSideDetailData selfSide = ViewOpenData.SelfSide;
		DangoBrawlBuffSideDetailData opponentSide = ViewOpenData.OpponentSide;
		if (!string.IsNullOrEmpty(selfSide.RoleIcon))
		{
			SetTextureByPath(selfSide.RoleIcon, GetTexture(6));
		}
		if (!string.IsNullOrEmpty(selfSide.RoleNameKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), selfSide.RoleNameKey);
		}
		if (!string.IsNullOrEmpty(opponentSide.RoleIcon))
		{
			SetTextureByPath(opponentSide.RoleIcon, GetTexture(9));
		}
		if (!string.IsNullOrEmpty(opponentSide.RoleNameKey))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), opponentSide.RoleNameKey);
		}
	}

	private void RefreshSideButtonState()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurrentSide == EDangoBrawlBuffDetailSide.Self;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		UUIButtonComponent? button2 = GetButton(8);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
	}

	private void SwitchSide(EDangoBrawlBuffDetailSide side)
	{
		if (CurrentSide != side)
		{
			CurrentSide = side;
			BuffDetailDataList = GetSideBuffList(side);
			RefreshSideButtonState();
			RefreshBuffScroll(CurrentBuffType, GetTargetScrollIndex(CurrentBuffType));
		}
	}

	private void RefreshBuffScroll(EDangoBrawlBuffType buffType, int scrollIndex = -1)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		List<DangoBrawlBattleBuffDetailItemData> buffDetailDataListByType = GetBuffDetailDataListByType(buffType);
		UniTaskExtensions.Forget(RefreshBuffScrollAsync(buffDetailDataListByType, scrollIndex));
	}

	[AsyncStateMachine(typeof(_003CRefreshBuffScrollAsync_003Ed__21))]
	private UniTask RefreshBuffScrollAsync(List<DangoBrawlBattleBuffDetailItemData> dataList, int scrollIndex = -1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBuffScrollAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj.scrollIndex = scrollIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBuffScrollAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBuffType(EDangoBrawlBuffType buffType)
	{
		CurrentBuffType = buffType;
		TogLayout?.SelectGridProxy(GetBuffTypeIndex(buffType));
		RefreshBuffScroll(buffType, GetTargetScrollIndex(buffType));
	}

	private void OnClickBtnReviewSelfBuff()
	{
		UiViewSequence?.PlaySequence("Switch_Blue");
		SwitchSide(EDangoBrawlBuffDetailSide.Self);
	}

	private void OnClickBtnReviewOpponentBuff()
	{
		UiViewSequence?.PlaySequence("Switch_Red");
		SwitchSide(EDangoBrawlBuffDetailSide.Opponent);
	}
}
