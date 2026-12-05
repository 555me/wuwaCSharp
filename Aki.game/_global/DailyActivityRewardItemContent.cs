using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal class DailyActivityRewardItemContent : GridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayRewardAnimAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityRewardItemContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityRewardItemContent dailyActivityRewardItemContent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyActivityRewardItemContent.LevelSequencePlayer.PlaySequenceAsync("Revieved", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRewardAnimAsync_003Ed__11>(ref val2, ref this);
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

	private int RewardId;

	public EDailyActiveState? DailyActiveState;

	private LevelSequencePlayer? LevelSequencePlayer;

	public Action? RewardRequestDelegate;

	public DailyActivityDefine.IActivityRewardPanelDataAdapter? DataAdapter;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUINiagara)),
			(7, typeof(UUINiagara)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(ClickRewardButton)) };
	}

	protected override void OnStart()
	{
		((UUIItem)GetUiNiagara(6)).SetAlpha(0f);
		((UUIItem)GetUiNiagara(7)).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public override void Refresh(int rewardId, bool isSelected, int gridIndex)
	{
		RewardId = rewardId;
		(DataAdapter ?? new DailyActivityRewardAdapter()).GoalMap.TryGetValue(RewardId, out DailyActivityDefine.IActivityGoalData value);
		if (value != null)
		{
			SetRewardGoalValue(value.Goal);
			if (DailyActiveState != value.State)
			{
				RefreshRewardState(value.State, !DailyActiveState.HasValue);
			}
			else if (DailyActiveState == EDailyActiveState.FinishedAndTaken)
			{
				((UUIItem)GetUiNiagara(7)).SetUIActive(false);
			}
			RefreshShowItem(gridIndex);
		}
	}

	private void RefreshShowItem(int gridIndex)
	{
		IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> goalMap = (DataAdapter ?? new DailyActivityRewardAdapter()).GoalMap;
		bool flag = gridIndex == goalMap.Count - 1;
		UUIItem item = GetItem(9);
		UUIItem? item2 = GetItem(10);
		item.SetUIActive(!flag);
		item2.SetUIActive(flag);
	}

	public void RefreshSelf()
	{
		Refresh(RewardId, isSelected: false, 0);
	}

	[AsyncStateMachine(typeof(_003CPlayRewardAnimAsync_003Ed__11))]
	public UniTask PlayRewardAnimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRewardAnimAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRewardAnimAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRewardGoalValue(int value)
	{
		GetText(0).SetText(value.ToString(), true);
	}

	public void RefreshRewardState(EDailyActiveState state, bool isInit)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		List<UUISprite> list = new List<UUISprite>
		{
			GetSprite(4),
			GetSprite(2),
			GetSprite(3)
		};
		for (int i = 0; i < list.Count; i++)
		{
			((UUIItem)list[i]).SetUIActive(i + 1 == (int)state);
		}
		GetItem(8).SetUIActive(state == EDailyActiveState.FinishedAndNotTaken);
		((UUIItem)GetUiNiagara(6)).SetAlpha((float)((state == EDailyActiveState.FinishedAndNotTaken) ? 1 : 0));
		UUINiagara uiNiagara = GetUiNiagara(7);
		if (state == EDailyActiveState.FinishedAndTaken && !isInit)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
			uiNiagara.ActivateSystem(true);
		}
		else
		{
			((UUIItem)uiNiagara).SetUIActive(false);
			((UActorComponent)uiNiagara).Deactivate();
		}
		if (state == EDailyActiveState.FinishedAndNotTaken && !isInit)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Activate");
		}
		FColor color = FColor.FromHex((state == EDailyActiveState.Unfinished) ? "00000033" : "F3EAAB1E");
		((UUIItem)GetSprite(5)).SetColor(color);
		UUIText? text = GetText(0);
		bool flag = state != EDailyActiveState.Unfinished;
		Nullable val = ((UUIItem)GetText(0)).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
		DailyActiveState = state;
	}

	private void ClickRewardButton()
	{
		EDailyActiveState? dailyActiveState = DailyActiveState;
		if (dailyActiveState.HasValue)
		{
			switch (dailyActiveState.GetValueOrDefault())
			{
			case EDailyActiveState.Unfinished:
				RefreshRewardPopup(isClaimed: false);
				break;
			case EDailyActiveState.FinishedAndNotTaken:
				RewardRequestDelegate?.Invoke();
				break;
			case EDailyActiveState.FinishedAndTaken:
				RefreshRewardPopup(isClaimed: true);
				break;
			}
		}
	}

	private void RefreshRewardPopup(bool isClaimed)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> rewardById = (DataAdapter ?? new DailyActivityRewardAdapter()).GetRewardById(RewardId);
		List<DailyActivityDefine.RewardTuple> list = new List<DailyActivityDefine.RewardTuple>();
		foreach (TItem item2 in rewardById)
		{
			DailyActivityDefine.RewardTuple item = new DailyActivityDefine.RewardTuple
			{
				Id = item2.ItemData.ItemId,
				Num = item2.Count,
				Received = isClaimed,
				IsDoubleRewardVisible = DailyActivityModel.Instance.ShouldShowLivenessRewardDoubleTag(item2.ItemData.ItemId)
			};
			list.Add(item);
		}
		RewardPopupData rewardData = new RewardPopupData
		{
			RewardLists = list,
			MountItem = ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get(),
			PosBias = new FVector(0f, 30f, 0f)
		};
		DailyActivityModel.Instance.RewardData = rewardData;
		EventSystem.Instance.Emit(EEventName.RefreshActivityRewardPopUp);
	}
}
