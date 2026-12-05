using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoFriendTabView : UiTabViewBase
{
	private class EComponent
	{
		public const int Root = 0;

		public const int RoleBackground = 1;

		public const int RoleHeadScroll = 2;

		public const int RoleHeadTemplate = 3;

		public const int RoleTexture = 4;

		public const int LikeItemScroll = 5;

		public const int LikeItemTemplate = 6;

		public const int RoleName = 7;

		public const int ConditionAcquaintance = 8;

		public const int ConditionFamiliar = 9;

		public const int ConditionClose = 10;

		public const int ConditionBestFriend = 11;

		public const int PnlLike = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolInfoFriendTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolInfoFriendTabView solarSchoolInfoFriendTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = solarSchoolInfoFriendTabView.GetScrollViewWithScrollbar(2);
					Func<SolarSchoolInfoFriendHeadItem> gridProxyCreateFunction = solarSchoolInfoFriendTabView.CreateRoleHeadItem;
					AActor owner = ((UActorComponent)solarSchoolInfoFriendTabView.GetItem(3)).GetOwner();
					solarSchoolInfoFriendTabView.RoleHeadScroll = new GenericScrollViewNew<SolarSchoolInfoFriendHeadItem, SolarSchoolRoleData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = solarSchoolInfoFriendTabView.GetScrollViewWithScrollbar(5);
					Func<SolarSchoolInfoFriendLikeItem> gridProxyCreateFunction2 = () => new SolarSchoolInfoFriendLikeItem();
					AActor owner2 = ((UActorComponent)solarSchoolInfoFriendTabView.GetItem(6)).GetOwner();
					solarSchoolInfoFriendTabView.LikeItemScroll = new GenericScrollViewNew<SolarSchoolInfoFriendLikeItem, SolarSchoolItem>(scrollViewWithScrollbar2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					List<UniTask> list = new List<UniTask>();
					for (int num2 = 8; num2 <= 11; num2++)
					{
						SolarSchoolInfoFriendConditionItem solarSchoolInfoFriendConditionItem = new SolarSchoolInfoFriendConditionItem();
						solarSchoolInfoFriendTabView.ConditionItems.Add(solarSchoolInfoFriendConditionItem);
						list.Add(solarSchoolInfoFriendConditionItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolInfoFriendTabView.GetItem(num2)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				solarSchoolInfoFriendTabView.ApplyOpenParam();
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
	private struct _003CRefreshRoleListAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolInfoFriendTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolInfoFriendTabView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.BuildRoleDataList();
					UniTask val = CS_0024_003C_003E8__locals12.RoleHeadScroll.RefreshByDataAsync(CS_0024_003C_003E8__locals12.RoleDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleListAsync_003Ed__11>(ref val2, ref this);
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
				if (CS_0024_003C_003E8__locals12.RoleDataList.Count == 0)
				{
					CS_0024_003C_003E8__locals12.ClearRoleDetail();
				}
				else
				{
					int num2 = CS_0024_003C_003E8__locals12.RoleDataList.FindIndex((SolarSchoolRoleData data) => data.RoleId == CS_0024_003C_003E8__locals12.SelectedRoleId);
					if (num2 < 0)
					{
						num2 = 0;
					}
					CS_0024_003C_003E8__locals12.RoleHeadScroll.SelectGridProxy(num2);
					UUIItem itemByIndex = CS_0024_003C_003E8__locals12.RoleHeadScroll.GetItemByIndex(num2);
					if (itemByIndex != null)
					{
						CS_0024_003C_003E8__locals12.RoleHeadScroll.ScrollTo(itemByIndex);
					}
					CS_0024_003C_003E8__locals12.RefreshRoleDetail(CS_0024_003C_003E8__locals12.RoleDataList[num2]);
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

	private readonly List<SolarSchoolRoleData> RoleDataList = new List<SolarSchoolRoleData>();

	private readonly List<SolarSchoolInfoFriendConditionItem> ConditionItems = new List<SolarSchoolInfoFriendConditionItem>();

	private GenericScrollViewNew<SolarSchoolInfoFriendHeadItem, SolarSchoolRoleData>? RoleHeadScroll;

	private GenericScrollViewNew<SolarSchoolInfoFriendLikeItem, SolarSchoolItem>? LikeItemScroll;

	private int SelectedRoleId;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshRoleListAsync());
		UiViewSequence?.PlaySequence("Start");
	}

	private void ApplyOpenParam()
	{
		if (ExtraParams is SolarSchoolInfoOverviewViewParam { TargetRoleId: >0 } solarSchoolInfoOverviewViewParam)
		{
			SelectedRoleId = solarSchoolInfoOverviewViewParam.TargetRoleId;
		}
	}

	private SolarSchoolInfoFriendHeadItem CreateRoleHeadItem()
	{
		return new SolarSchoolInfoFriendHeadItem
		{
			ClickCallback = OnSelectRole
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleListAsync_003Ed__11))]
	private UniTask RefreshRoleListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleListAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleListAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BuildRoleDataList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		RoleDataList.Clear();
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (!instance.IsInGamePlay)
		{
			return;
		}
		foreach (SolarSchoolRoleData role in instance.FriendData.Roles)
		{
			if (!role.IsUnlocked)
			{
				SolarSchoolRole config = role.Config;
				if (!config.IsSpecial)
				{
					continue;
				}
			}
			RoleDataList.Add(role);
		}
		RoleDataList.Sort((SolarSchoolRoleData left, SolarSchoolRoleData right) => left.RoleId.CompareTo(right.RoleId));
	}

	private void OnSelectRole(SolarSchoolRoleData data)
	{
		RefreshRoleDetail(data);
		UiViewSequence?.PlayOrReplaySequenceByName("Switch");
	}

	private void RefreshRoleDetail(SolarSchoolRoleData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		SelectedRoleId = data.RoleId;
		UUIText? text = GetText(7);
		SolarSchoolRole config;
		if (text != null)
		{
			config = data.Config;
			text.ShowTextNew(config.Name ?? string.Empty);
		}
		int num;
		if (!data.IsUnlocked)
		{
			config = data.Config;
			if (!config.IsSpecial)
			{
				num = 0;
				goto IL_0069;
			}
		}
		config = data.Config;
		num = ((!string.IsNullOrEmpty(config.Spine)) ? 1 : 0);
		goto IL_0069;
		IL_0069:
		bool flag = (byte)num != 0;
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		if (flag)
		{
			config = data.Config;
			SetTextureByPath(config.Spine, GetTexture(4));
			config = data.Config;
			SetTextureByPath(config.GrayIcon, GetTexture(1));
		}
		RefreshLikeItems(data);
		RefreshConditions(data);
	}

	private void RefreshLikeItems(SolarSchoolRoleData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolItem> list = new List<SolarSchoolItem>();
		if (!data.IsUnlocked)
		{
			SolarSchoolRole config = data.Config;
			if (!config.IsSpecial)
			{
				LikeItemScroll?.RefreshByData(list);
				UUIItem? item = GetItem(12);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				return;
			}
		}
		foreach (SolarSchoolItem item3 in SolarSchoolConfig.Instance.GetItemListByActivityId(SolarSchoolGamePlayModel.Instance.ActivityId))
		{
			SolarSchoolItem current = item3;
			if (NoLinq.Contains<int>(current.GetFavorRoleListBytes(), data.RoleId))
			{
				list.Add(current);
			}
		}
		list.Sort((SolarSchoolItem left, SolarSchoolItem right) => left.SortId.CompareTo(right.SortId));
		LikeItemScroll?.RefreshByData(list);
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(list.Count > 0);
		}
	}

	private void ClearRoleDetail()
	{
		SelectedRoleId = 0;
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		LikeItemScroll?.RefreshByData(new List<SolarSchoolItem>());
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		foreach (SolarSchoolInfoFriendConditionItem conditionItem in ConditionItems)
		{
			conditionItem.Clear();
		}
	}

	private void RefreshConditions(SolarSchoolRoleData data)
	{
		bool flag = SolarSchoolGamePlayModel.Instance.IsFavorLevelUpPending(data.RoleId);
		for (int i = 0; i < ConditionItems.Count; i++)
		{
			int favorLevel = i + 1;
			SolarSchoolRoleFavorLevelData favorLevelData = data.GetFavorLevelData(favorLevel);
			if (favorLevelData == null)
			{
				ConditionItems[i].Clear();
				continue;
			}
			bool showAffinityRedPoint = flag && favorLevelData.IsCurrentLevel();
			ConditionItems[i].Refresh(favorLevelData, showAffinityRedPoint);
		}
	}
}
