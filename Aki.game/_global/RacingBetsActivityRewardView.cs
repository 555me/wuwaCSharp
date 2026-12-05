using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsActivityRewardView : UiViewBase
{
	private class EComponent
	{
		public const int CloseBtn = 0;

		public const int TogLayout = 1;

		public const int RewardLayout = 2;

		public const int ContentItem = 3;

		public const int TimeText = 4;

		public const int MaskButton = 5;

		public const int TitleText = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsActivityRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsActivityRewardView racingBetsActivityRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				}
				racingBetsActivityRewardView.GroupDataList = racingBetsActivityRewardView.OpenParam as List<RacingBetsGroupRewardData>;
				UniTask val2;
				if (racingBetsActivityRewardView.GroupDataList != null && racingBetsActivityRewardView.GroupDataList.Count > 0)
				{
					racingBetsActivityRewardView.RewardLayout = new GenericLayout<RacingBetsActivityRewardItem, RacingBetsRewardData>((UUILayoutBase)(object)racingBetsActivityRewardView.GetVerticalLayout(2), racingBetsActivityRewardView.RewardItemProxyCreate);
					racingBetsActivityRewardView.TabLayout = new GenericLayout<RacingBetsRewardTabItem, RacingBetsGroupRewardData>((UUILayoutBase)(object)racingBetsActivityRewardView.GetHorizontalLayout(1), racingBetsActivityRewardView.TabItemProxyCreate);
					val2 = racingBetsActivityRewardView.TabLayout.RefreshByDataAsync(racingBetsActivityRewardView.GroupDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0119;
				}
				Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsActivityRewardView invalid OpenParam", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01b4:
				val.GetResult();
				((UUIItem)racingBetsActivityRewardView.GetText(4)).SetUIActive(false);
				goto end_IL_000e;
				IL_0119:
				val.GetResult();
				racingBetsActivityRewardView.TabLayout.SelectGridProxy(0);
				racingBetsActivityRewardView.CurGroupRewardData = racingBetsActivityRewardView.GroupDataList[0];
				List<RacingBetsRewardData> rewardDataList = racingBetsActivityRewardView.CurGroupRewardData.GetRewardDataList();
				val2 = racingBetsActivityRewardView.RewardLayout.RefreshByDataAsync(rewardDataList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_01b4;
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

	private RacingBetsGroupRewardData? CurGroupRewardData;

	private List<RacingBetsGroupRewardData> GroupDataList;

	private GenericLayout<RacingBetsRewardTabItem, RacingBetsGroupRewardData> TabLayout;

	private GenericLayout<RacingBetsActivityRewardItem, RacingBetsRewardData> RewardLayout;

	public RacingBetsActivityRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickCloseBtn)),
			(5, new Action(OnClickCloseBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshView);
		EventSystem.Instance.Add<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshView);
		EventSystem.Instance.Remove<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, RefreshView);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshView()
	{
		RefreshView(null);
	}

	private void RefreshView(RacingBetsSeasonData data)
	{
		if (CurGroupRewardData == null)
		{
			return;
		}
		foreach (RacingBetsRewardTabItem layoutItem in TabLayout.GetLayoutItemList())
		{
			layoutItem.RefreshItem();
		}
		List<RacingBetsRewardData> rewardDataList = CurGroupRewardData.GetRewardDataList();
		RewardLayout.RefreshByData(rewardDataList);
	}

	private RacingBetsActivityRewardItem RewardItemProxyCreate()
	{
		return new RacingBetsActivityRewardItem();
	}

	private RacingBetsRewardTabItem TabItemProxyCreate()
	{
		RacingBetsRewardTabItem racingBetsRewardTabItem = new RacingBetsRewardTabItem();
		racingBetsRewardTabItem.BindClickToggleCallBack(OnClickTabToggle);
		return racingBetsRewardTabItem;
	}

	private void OnClickTabToggle(RacingBetsGroupRewardData groupData)
	{
		if (CurGroupRewardData != groupData)
		{
			CurGroupRewardData = groupData;
			int gridIndex = GroupDataList.FindIndex((RacingBetsGroupRewardData data) => data == groupData);
			TabLayout.SelectGridProxy(gridIndex);
			List<RacingBetsRewardData> rewardDataList = groupData.GetRewardDataList();
			RewardLayout.RefreshByData(rewardDataList);
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
