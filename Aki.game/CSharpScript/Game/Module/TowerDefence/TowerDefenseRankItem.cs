using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankItem : GridProxyAbstract<TowerDefenseRankItemData>
{
	private class EComponentDefine
	{
		public const int RankBg = 0;

		public const int RankTopThreeNum = 1;

		public const int RankOtherNum = 2;

		public const int RankNoneItem = 3;

		public const int Name = 4;

		public const int OnlineNameLayout = 5;

		public const int OnlineNameItem = 6;

		public const int TimeScore = 7;

		public const int RankGridLayout = 8;

		public const int RankGridItem = 9;

		public const int RankGridEmptyItem = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshPlayerName_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankItem towerDefenseRankItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				bool isOnline = towerDefenseRankItem.RankItemData.IsOnline;
				UUIText text = towerDefenseRankItem.GetText(4);
				((UUIItem)text).SetUIActive(!isOnline);
				UUIItem? rootUiItem = towerDefenseRankItem.OnlineNameLayout.GetRootUiItem();
				if (rootUiItem != null)
				{
					rootUiItem.SetUIActive(isOnline);
				}
				if (isOnline)
				{
					UniTask val2 = towerDefenseRankItem.OnlineNameLayout.RefreshByDataAsync(towerDefenseRankItem.RankItemData.GetPlayerNameList());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPlayerName_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				if (towerDefenseRankItem.RankItemData.IsSelf && towerDefenseRankItem.IsShowInBottom)
				{
					string text2 = PlayerInfoModel.Instance.GetAccountName() ?? string.Empty;
					text.SetText(text2, true);
				}
				else
				{
					string playerName = towerDefenseRankItem.RankItemData.GetPlayerNameList()[0].PlayerName;
					if (StringUtils.IsBlank(playerName))
					{
						LguiUtil.Instance.SetLocalTextNew(text, "OnlineGymnasium_AnonymityName");
					}
					else
					{
						text.SetText(playerName, true);
					}
				}
				goto end_IL_000e;
				IL_00c2:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRankGrid_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseRankItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseRankItem towerDefenseRankItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseRankItem.GetItem(10).SetUIActive(false);
					UUIItem? rootUiItem = towerDefenseRankItem.RankGridLayout.GetRootUiItem();
					if (rootUiItem != null)
					{
						rootUiItem.SetUIActive(true);
					}
					UniTask val = towerDefenseRankItem.RankGridLayout.RefreshByDataAsync(towerDefenseRankItem.RankItemData.RoleDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRankGrid_003Ed__18>(ref val2, ref this);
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

	protected TowerDefenseRankViewModel ParentModel;

	private readonly bool IsShowInBottom;

	private GenericLayout<OnlineItem, ITowerDefenseRankPlayerName> OnlineNameLayout;

	private GenericLayout<RankGridItem, TowerDefenseRankRoleData> RankGridLayout;

	private TowerDefenseRankItemData RankItemData;

	public TowerDefenseRankItem(bool isShowInBottom)
	{
		IsShowInBottom = isShowInBottom;
	}

	protected override void OnRegisterComponent()
	{
		ParentModel = OpenParam as TowerDefenseRankViewModel;
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUILayoutBase));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUILayoutBase));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitOnlineNameLayout();
		InitRankGridLayout();
	}

	private void InitOnlineNameLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(5);
		Func<OnlineItem> gridProxyCreateFunction = InitOnlineItem;
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		OnlineNameLayout = new GenericLayout<OnlineItem, ITowerDefenseRankPlayerName>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void InitRankGridLayout()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(8);
		Func<RankGridItem> gridProxyCreateFunction = InitRankGridItem;
		AActor owner = ((UActorComponent)GetItem(9)).GetOwner();
		RankGridLayout = new GenericLayout<RankGridItem, TowerDefenseRankRoleData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private OnlineItem InitOnlineItem()
	{
		return new OnlineItem(IsShowInBottom);
	}

	private RankGridItem InitRankGridItem()
	{
		return new RankGridItem();
	}

	private void RefreshEmpty()
	{
		((UUIItem)GetText(1)).SetUIActive(false);
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		UUIItem? rootUiItem = OnlineNameLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(false);
		}
		string text = PlayerInfoModel.Instance.GetAccountName() ?? string.Empty;
		GetText(4).SetText(text, true);
		((UUIItem)GetText(4)).SetUIActive(true);
		((UUIItem)GetText(7)).SetUIActive(false);
		UUIItem? rootUiItem2 = RankGridLayout.GetRootUiItem();
		if (rootUiItem2 != null)
		{
			rootUiItem2.SetUIActive(false);
		}
		GetItem(10).SetUIActive(true);
		RefreshRankBg();
	}

	private void RefreshRankBg()
	{
		bool flag = !IsShowInBottom || RankItemData.IsTopThree;
		((UUIItem)GetTexture(0)).SetUIActive(flag);
		if (flag)
		{
			string rankBg = RankItemData.RankBg;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(rankBg);
			SetTextureByPath(resourcePath, GetTexture(0));
		}
	}

	private void RefreshRankNum()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		bool isTopThree = RankItemData.IsTopThree;
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		((UUIItem)text).SetUIActive(isTopThree);
		((UUIItem)text2).SetUIActive(!isTopThree && RankItemData.IsInRank);
		GetItem(3).SetUIActive(!RankItemData.IsInRank);
		if (isTopThree)
		{
			text.SetText(RankItemData.Rank.ToString(), true);
			text.outlineColor = FColor.FromHex(RankItemData.TopThreeNumColor);
		}
		else if (RankItemData.IsInRank)
		{
			text2.SetText(RankItemData.Rank.ToString(), true);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerName_003Ed__16))]
	public UniTask RefreshPlayerName()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPlayerName_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPlayerName_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTimeScore()
	{
		((UUIItem)GetText(7)).SetUIActive(true);
		string text = (RankItemData.IsDifficult ? TimeUtil.Instance.GetTimeDataFormat(RankItemData.PassScore) : RankItemData.PassScore.ToString());
		GetText(7).SetText(text, true);
	}

	[AsyncStateMachine(typeof(_003CRefreshRankGrid_003Ed__18))]
	private UniTask RefreshRankGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRankGrid_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRankGrid_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(TowerDefenseRankItemData data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		RankItemData = data;
		if (data.IsEmpty)
		{
			RefreshEmpty();
			return;
		}
		RefreshRankBg();
		RefreshRankNum();
		RefreshPlayerName();
		RefreshTimeScore();
		RefreshRankGrid();
	}

	public bool IsSelfItem()
	{
		return RankItemData.IsSelfInData;
	}
}
