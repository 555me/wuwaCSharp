using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityInstanceEntranceInfoItem : UiPanelBase
{
	private enum EComponent
	{
		TopItem,
		BottomItem,
		ButtonItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceInfoItem activityInstanceEntranceInfoItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					activityInstanceEntranceInfoItem.InstanceDungeonRightTitleItem = new InstanceDungeonRightTitleItem();
					list.Add(activityInstanceEntranceInfoItem.InstanceDungeonRightTitleItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_RightTitle", activityInstanceEntranceInfoItem.GetItem(0)));
					activityInstanceEntranceInfoItem.InstanceDungeonStartButtonItem = new InstanceDungeonStartButtonItem();
					list.Add(activityInstanceEntranceInfoItem.InstanceDungeonStartButtonItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_StartButton", activityInstanceEntranceInfoItem.GetItem(2)));
					activityInstanceEntranceInfoItem.InstanceDungeonLockItem = new InstanceDungeonLockItem();
					list.Add(activityInstanceEntranceInfoItem.InstanceDungeonLockItem.CreateByResourceIdAsync("UiItem_InstanceDungeon_Lock", activityInstanceEntranceInfoItem.GetItem(2)));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDropDownItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceData data;

		public ActivityInstanceEntranceInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceInfoItem CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				}
				UniTask val2;
				if (data != null && data.GetActivityEntranceDropDownData() != null)
				{
					if (CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItemPromise == null)
					{
						CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItemPromise = new CustomPromise();
						CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItem = new ActivityInstanceEntranceDropDownItem();
						val2 = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_DropItem", CS_0024_003C_003E8__locals10.GetItem(1)), (Action)(() =>
						{
							CustomPromise? activityInstanceEntranceDropDownItemPromise = CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItemPromise;
							if (activityInstanceEntranceDropDownItemPromise != null)
							{
								activityInstanceEntranceDropDownItemPromise.SetResult();
							}
						}));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDropDownItem_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_00e2;
					}
					goto IL_00e9;
				}
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItem?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00e9:
				val2 = CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItemPromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDropDownItem_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0142;
				IL_0142:
				val.GetResult();
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItem.SetActive(visibility: true);
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceDropDownItem.RefreshView(data, data.GetActivityEntranceDropDownData());
				goto end_IL_000e;
				IL_00e2:
				val.GetResult();
				goto IL_00e9;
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
	private struct _003CRefreshMonsterTipsItem_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceData data;

		public ActivityInstanceEntranceInfoItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceInfoItem CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				}
				UniTask val2;
				if (data != null && data.GetActivityEntranceMonsterPreviewData() != null)
				{
					if (CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItemPromise == null)
					{
						CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItemPromise = new CustomPromise();
						CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItem = new ActivityInstanceEntranceMonsterTipsItem();
						val2 = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_Buff", CS_0024_003C_003E8__locals10.GetItem(0)), (Action)(() =>
						{
							CustomPromise? activityInstanceEntranceMonsterTipsItemPromise = CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItemPromise;
							if (activityInstanceEntranceMonsterTipsItemPromise != null)
							{
								activityInstanceEntranceMonsterTipsItemPromise.SetResult();
							}
						}));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMonsterTipsItem_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_00e2;
					}
					goto IL_00e9;
				}
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItem?.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00e9:
				val2 = CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItemPromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMonsterTipsItem_003Ed__18>(ref val, ref this);
					return;
				}
				goto IL_0142;
				IL_0142:
				val.GetResult();
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItem.SetActive(visibility: true);
				CS_0024_003C_003E8__locals10.ActivityInstanceEntranceMonsterTipsItem.RefreshView(data);
				goto end_IL_000e;
				IL_00e2:
				val.GetResult();
				goto IL_00e9;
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
	private struct _003CRefreshRecommendLevelItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityInstanceEntranceData data;

		public ActivityInstanceEntranceInfoItem _003C_003E4__this;

		private int? _003CrecommendLevel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected Obj, but got Unknown
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityInstanceEntranceInfoItem CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0129;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0190;
				}
				UniTask val2;
				if (data == null)
				{
					CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItem?.SetUiActive(visibility: false);
				}
				else
				{
					_003CrecommendLevel_003E5__2 = data.GetActivityEntranceSelectItemData().GetCurrentSelectData()?.GetRecommendLevel();
					if (_003CrecommendLevel_003E5__2.HasValue && _003CrecommendLevel_003E5__2.Value > 0)
					{
						if (CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItemPromise == null)
						{
							CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItemPromise = new CustomPromise();
							CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItem = new InstanceDungeonRecommendLevelItem();
							val2 = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_RecommenLevel", CS_0024_003C_003E8__locals10.GetItem(1)), (Action)(() =>
							{
								CustomPromise? instanceDungeonRecommendLevelItemPromise = CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItemPromise;
								if (instanceDungeonRecommendLevelItemPromise != null)
								{
									instanceDungeonRecommendLevelItemPromise.SetResult();
								}
							}));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRecommendLevelItem_003Ed__17>(ref val, ref this);
								return;
							}
							goto IL_0129;
						}
						goto IL_0130;
					}
				}
				goto end_IL_000e;
				IL_0190:
				val.GetResult();
				TowerDefenseRecommendLevel level = new TowerDefenseRecommendLevel
				{
					TextId = "RecommendLevel",
					Level = _003CrecommendLevel_003E5__2.Value
				};
				CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItem.SetActive(visibility: true);
				CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItem.RefreshItem(level);
				goto end_IL_000e;
				IL_0130:
				val2 = CS_0024_003C_003E8__locals10.InstanceDungeonRecommendLevelItemPromise.Promise;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRecommendLevelItem_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_0190;
				IL_0129:
				val.GetResult();
				goto IL_0130;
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

	private InstanceDungeonRightTitleItem? InstanceDungeonRightTitleItem;

	private InstanceDungeonStartButtonItem? InstanceDungeonStartButtonItem;

	private InstanceDungeonLockItem? InstanceDungeonLockItem;

	private InstanceDungeonRecommendLevelItem? InstanceDungeonRecommendLevelItem;

	private ActivityInstanceEntranceDropDownItem? ActivityInstanceEntranceDropDownItem;

	private ActivityInstanceEntranceMonsterTipsItem? ActivityInstanceEntranceMonsterTipsItem;

	private CustomPromise? ActivityInstanceEntranceDropDownItemPromise;

	private CustomPromise? InstanceDungeonRecommendLevelItemPromise;

	private CustomPromise? ActivityInstanceEntranceMonsterTipsItemPromise;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshView(ActivityInstanceEntranceData? data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		RefreshTitleItem(data);
		RefreshStartItem(data);
		RefreshLockItem(data);
		UniTaskExtensions.Forget(RefreshRecommendLevelItem(data));
		UniTaskExtensions.Forget(RefreshDropDownItem(data));
		UniTaskExtensions.Forget(RefreshMonsterTipsItem(data));
	}

	private void RefreshTitleItem(ActivityInstanceEntranceData? data)
	{
		if (data == null || data.GetActivityEntranceDescInfoData() == null)
		{
			InstanceDungeonRightTitleItem?.SetUiActive(visibility: false);
			return;
		}
		InstanceDungeonRightTitleItem?.SetUiActive(visibility: true);
		ActivityEntranceDescInfoData activityEntranceDescInfoData = data.GetActivityEntranceDescInfoData();
		int valueOrDefault = (data.GetActivityEntranceSelectItemData()?.GetCurrentSelectData()?.GetSelectDataIndex()).GetValueOrDefault();
		InstanceDungeonRightTitleItem?.RefreshName(activityEntranceDescInfoData.GetName(valueOrDefault));
		InstanceDungeonRightTitleItem?.RefreshDesc(activityEntranceDescInfoData.GetDesc(valueOrDefault));
		InstanceDungeonRightTitleItem?.UpdateInstanceDungeonRecommendElementItem(activityEntranceDescInfoData.GetRecommendElement(valueOrDefault));
	}

	private void RefreshStartItem(ActivityInstanceEntranceData? data)
	{
		if (data == null)
		{
			InstanceDungeonStartButtonItem.SetUiActive(visibility: false);
			return;
		}
		InstanceDungeonStartButtonItem.SetUiActive(visibility: true);
		InstanceDungeonStartButtonItem.RefreshItem((InstOnlineType)1);
		InstanceDungeonModel.Instance.InstanceContinue = false;
		InstanceDungeonStartButtonItem.OnClickBtnSoloCallBack = callback;
		bool lockState = data.GetActivityEntranceSelectItemData().GetCurrentSelectData().GetLockState();
		InstanceDungeonStartButtonItem?.SetActive(!lockState);
		void callback()
		{
			ActivityEntranceItemData currentSelectData = data.GetActivityEntranceSelectItemData().GetCurrentSelectData();
			if (currentSelectData != null)
			{
				data.GetClickConfirmCallBack()?.Invoke(currentSelectData.GetSelectDataIndex());
			}
		}
	}

	private void RefreshLockItem(ActivityInstanceEntranceData? data)
	{
		if (data == null)
		{
			InstanceDungeonLockItem.SetUiActive(visibility: false);
			return;
		}
		bool lockState = data.GetActivityEntranceSelectItemData().GetCurrentSelectData().GetLockState();
		InstanceDungeonLockItem.SetUiActive(lockState);
		string text = ((!lockState) ? "" : data.GetActivityEntranceSelectItemData().GetCurrentSelectData()?.GetUnLockDesc());
		if (lockState && text != "")
		{
			InstanceDungeonLockItem.SetLockText(text);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDropDownItem_003Ed__16))]
	public UniTask RefreshDropDownItem(ActivityInstanceEntranceData? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDropDownItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDropDownItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRecommendLevelItem_003Ed__17))]
	public UniTask RefreshRecommendLevelItem(ActivityInstanceEntranceData? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRecommendLevelItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRecommendLevelItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMonsterTipsItem_003Ed__18))]
	public UniTask RefreshMonsterTipsItem(ActivityInstanceEntranceData? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMonsterTipsItem_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMonsterTipsItem_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
