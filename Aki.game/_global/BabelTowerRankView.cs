using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BabelTowerRankView(UiViewInfo info) : UiViewBase(info), IExtraUiPopFrameType
{
	private class EComponent
	{
		public const int DropDownItem = 0;

		public const int TogTabItem = 1;

		public const int LoopViewRank = 2;

		public const int ItemRank = 3;

		public const int ItemMyRank = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDropDown_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerRankView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerRankView babelTowerRankView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					babelTowerRankView.RankDropDown = new CommonDropDown<TableTextArgNew, int>(babelTowerRankView.GetItem(0), (UUIItem uiItem, int data) => new OneTextDropDownItem(uiItem), (UUIItem uiItem) => new OneTextTitleItem(uiItem));
					babelTowerRankView.RankDropDown.SetOnSelectCall(babelTowerRankView.OnDropDownSelect);
					babelTowerRankView.RankDropDown.SetShowType(ECommonDropDownShowType.Down);
					UniTask val = babelTowerRankView.RankDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDropDown_003Ed__20>(ref val2, ref this);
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
				List<int> list = babelTowerRankView.BabelTowerData?.GetAllRankLevelIds() ?? new List<int>();
				int val3 = list.IndexOf(babelTowerRankView.CurrentRankType);
				babelTowerRankView.RankDropDown.InitScroll(list, babelTowerRankView.GetLevelTextId, Math.Max(0, val3));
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
	private struct _003COnBeforeStartAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BabelTowerRankView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BabelTowerRankView babelTowerRankView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem? item;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				UUIItem item2;
				switch (num)
				{
				default:
				{
					int? num2 = babelTowerRankView.OpenParam as int?;
					if (num2.HasValue)
					{
						babelTowerRankView.CurrentRankType = num2.Value;
					}
					babelTowerRankView.BabelTowerData = BabelTowerController.Instance.GetBabelTowerData();
					val2 = BabelTowerController.Instance.RequestRankDataList(babelTowerRankView.BabelTowerData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020f;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_020f:
					val.GetResult();
					item = babelTowerRankView.GetItem(3);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					loopScrollViewComponent = babelTowerRankView.GetLoopScrollViewComponent(2);
					owner = ((UActorComponent)babelTowerRankView.GetItem(3)).GetOwner();
					babelTowerRankView.RankScrollView = new LoopScrollView<BabelTowerRankItem, BabelTowerRankItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), babelTowerRankView.CreateItem);
					val2 = babelTowerRankView.InitDropDown();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					break;
					IL_0167:
					babelTowerRankView.ShowAnonymous = !babelTowerRankView.BabelTowerData.GetSelfShowName();
					babelTowerRankView.TogTabItemIns?.SetToggleState((EToggleState)(babelTowerRankView.ShowAnonymous ? 1 : 0));
					babelTowerRankView.MyRankItem = new BabelTowerRankItem();
					val2 = babelTowerRankView.MyRankItem.CreateThenShowByActorAsync(((UActorComponent)babelTowerRankView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_020f;
					IL_0149:
					val.GetResult();
					babelTowerRankView.TogTabItemIns.OnToggleStateChange = babelTowerRankView.OnToggleTabClick;
					goto IL_0167;
					IL_00c1:
					val.GetResult();
					item2 = babelTowerRankView.GetItem(1);
					if (item2 != null)
					{
						babelTowerRankView.TogTabItemIns = new TogTabItemSubComponent();
						val2 = babelTowerRankView.TogTabItemIns.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_0149;
					}
					goto IL_0167;
				}
				val.GetResult();
				babelTowerRankView.RefreshRankListByType();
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

	private const int TOTAL_RANK_LEVEL_ID = -1;

	private BabelTowerData? BabelTowerData;

	private LoopScrollView<BabelTowerRankItem, BabelTowerRankItemData>? RankScrollView;

	private BabelTowerRankItem? MyRankItem;

	private bool ShowAnonymous;

	private readonly List<BabelTowerRankItemData> RankListData = new List<BabelTowerRankItemData>();

	private readonly BabelTowerRankItemData MyRankItemData = new BabelTowerRankItemData();

	private CommonDropDown<TableTextArgNew, int>? RankDropDown;

	private int CurrentRankType = -1;

	private TogTabItemSubComponent? TogTabItemIns;

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param = null)
	{
		return EUiBehaviourPopType.BabelTowerRank;
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnViewOpen);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnViewOpen);
	}

	private void OnViewOpen(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.PersonalRootView)
		{
			UiManager.Instance.CloseView(EUiViewName.BabelTowerRankView);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void OnToggleTabClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (ShowAnonymous = (int)state == 1);
		BabelTowerData.SetSelfShowName(!ShowAnonymous);
		UniTaskExtensions.Forget(BabelTowerController.Instance.SetShowNameRequestAsync(BabelTowerData.Id, !ShowAnonymous));
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelRanking_Anonymousopen");
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BabelRanking_Anonymousstop");
		}
		RefreshRankListOnly();
	}

	protected override void OnBeforeShow()
	{
		int? num = OpenParam as int?;
		if (num.HasValue)
		{
			CurrentRankType = num.Value;
		}
		if (TogTabItemIns != null && BabelTowerData != null)
		{
			bool flag = (ShowAnonymous = !BabelTowerData.GetSelfShowName());
			TogTabItemIns.SetToggleState((EToggleState)(flag ? 1 : 0));
		}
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

	[AsyncStateMachine(typeof(_003CInitDropDown_003Ed__20))]
	private UniTask InitDropDown()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDropDown_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDropDown_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TableTextArgNew GetLevelTextId(int levelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (levelId == -1)
		{
			return new TableTextArgNew("BabelRanking_guanqia");
		}
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		return new TableTextArgNew(babelTowerLevelConfig.NameText);
	}

	private void OnDropDownSelect(int index, int levelId)
	{
		CurrentRankType = levelId;
		RefreshRankListByType();
	}

	private void RefreshRankListByType()
	{
		RebuildRankListData();
		RefreshMyRankItem();
		RefreshScrollView();
	}

	private void RefreshRankListOnly()
	{
		RebuildRankListData();
		RefreshScrollView();
	}

	private BabelTowerRankItemData? TryAppendRankItem(List<BabelTowerRankItemData> list, PublicBabelTowerInfo protoData, bool isMyRank)
	{
		BabelTowerRankItemData babelTowerRankItemData = new BabelTowerRankItemData();
		babelTowerRankItemData.IsMyRank = isMyRank;
		if (!BabelTowerController.Instance.ConvertProtoToRankData(protoData, babelTowerRankItemData, CurrentRankType))
		{
			return null;
		}
		list.Add(babelTowerRankItemData);
		return babelTowerRankItemData;
	}

	private void RebuildRankListData()
	{
		List<BabelTowerRankItemData> rankListData = RankListData;
		rankListData.Clear();
		foreach (PublicBabelTowerInfo item in BabelTowerData?.GetRawFriendData() ?? new List<PublicBabelTowerInfo>())
		{
			TryAppendRankItem(rankListData, item, isMyRank: false);
		}
		PublicBabelTowerInfo val = BabelTowerData?.GetRawSelfData();
		if (val != null)
		{
			TryAppendRankItem(rankListData, val, isMyRank: true);
		}
		rankListData.Sort((BabelTowerRankItemData a, BabelTowerRankItemData b) =>
		{
			if (a.PassStar != b.PassStar)
			{
				return b.PassStar - a.PassStar;
			}
			return (a.PassTime != b.PassTime) ? (a.PassTime - b.PassTime) : (a.PlayerId - b.PlayerId);
		});
		for (int num = 0; num < rankListData.Count; num++)
		{
			rankListData[num].Ranking = num + 1;
		}
	}

	private void RefreshMyRankItem()
	{
		if (MyRankItem != null)
		{
			int num = RankListData.FindIndex((BabelTowerRankItemData d) => d.IsMyRank);
			if (num < 0)
			{
				MyRankItem.ShowLockState();
				return;
			}
			MyRankItemData.CopyFrom(RankListData[num]);
			MyRankItemData.ShowName = true;
			MyRankItem.Refresh(MyRankItemData, isSelected: false, num);
		}
	}

	private void RefreshScrollView()
	{
		bool flag = RankListData.Count > 0;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		RankScrollView.SetTargetRootComponentActive(flag);
		if (flag)
		{
			RankScrollView.RefreshByData(RankListData);
		}
	}

	private BabelTowerRankItem CreateItem()
	{
		return new BabelTowerRankItem();
	}
}
