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

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonOverviewView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonOverviewView wheelTowerSeasonOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012f;
					}
					wheelTowerSeasonOverviewView.CaptionItem = new PopupCaptionItem();
					val2 = wheelTowerSeasonOverviewView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSeasonOverviewView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				wheelTowerSeasonOverviewView.CaptionItem.SetCloseCallBack(wheelTowerSeasonOverviewView.ClickCloseCallback);
				wheelTowerSeasonOverviewView.CaptionItem.SetHelpBtnActive(state: false);
				wheelTowerSeasonOverviewView.SeasonScroll = new GenericScrollViewNew<WheelTowerSeasonOverviewItem, int>(wheelTowerSeasonOverviewView.GetScrollViewWithScrollbar(1), wheelTowerSeasonOverviewView.CreateItem);
				val2 = wheelTowerSeasonOverviewView.RefreshSeasonScrollAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_012f;
				IL_012f:
				val.GetResult();
				int selectedSeasonId = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
				wheelTowerSeasonOverviewView.SetSelectedSeasonId(selectedSeasonId);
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
	private struct _003CRefreshSeasonScrollAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSeasonOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSeasonOverviewView wheelTowerSeasonOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
				IReadOnlyList<NewTowerSeason> allSeasonConfigs = WheelTowerConfig.Instance.GetAllSeasonConfigs();
				int currentSeasonId = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
				List<int> list = new List<int>();
				if (allSeasonConfigs != null)
				{
					List<NewTowerSeason> list2 = new List<NewTowerSeason>(allSeasonConfigs);
					list2.Sort((NewTowerSeason a, NewTowerSeason b) => b.Id.CompareTo(a.Id));
					if (currentSeasonId != 0 && list2.Exists((NewTowerSeason config) => config.Id == currentSeasonId))
					{
						list.Add(currentSeasonId);
					}
					List<NewTowerSeason>.Enumerator enumerator = list2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							NewTowerSeason current = enumerator.Current;
							if (current.Id < currentSeasonId)
							{
								list.Add(current.Id);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				if (wheelTowerSeasonOverviewView.SeasonScroll != null)
				{
					UniTask val2 = wheelTowerSeasonOverviewView.SeasonScroll.RefreshByDataAsync(list, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSeasonScrollAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_015f;
				}
				goto end_IL_000e;
				IL_015f:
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

	private GenericScrollViewNew<WheelTowerSeasonOverviewItem, int>? SeasonScroll;

	private PopupCaptionItem? CaptionItem;

	private int CurrentSelectedSeasonId;

	public WheelTowerSeasonOverviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshSeasonScrollAsync_003Ed__6))]
	private UniTask RefreshSeasonScrollAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSeasonScrollAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSeasonScrollAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetSelectedSeasonId(int seasonId)
	{
		if (CurrentSelectedSeasonId != 0 && CurrentSelectedSeasonId != seasonId)
		{
			SeasonScroll?.GetScrollItemByKey(CurrentSelectedSeasonId)?.SetSelected(selected: false);
		}
		SeasonScroll?.GetScrollItemByKey(seasonId)?.SetSelected(selected: true);
		CurrentSelectedSeasonId = seasonId;
	}

	private WheelTowerSeasonOverviewItem CreateItem()
	{
		WheelTowerSeasonOverviewItem wheelTowerSeasonOverviewItem = new WheelTowerSeasonOverviewItem();
		wheelTowerSeasonOverviewItem.SetClickCallback(OnSeasonItemClick);
		return wheelTowerSeasonOverviewItem;
	}

	private void OnSeasonItemClick(int seasonId)
	{
		int num = WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
		if (seasonId != num)
		{
			SeasonScroll?.GetScrollItemByKey(seasonId)?.SetSelected(selected: false);
		}
		SeasonScroll?.GetScrollItemByKey(num)?.SetSelected(selected: true);
		WheelTowerController.Instance.OpenSeasonMedalView(seasonId);
	}

	private void ClickCloseCallback()
	{
		CloseMe();
	}
}
