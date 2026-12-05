using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CheckInRewardCard : ActivitySubViewBase
{
	private enum EComponents
	{
		Uiltem_Commonhongdian_Prefab,
		BtnReward1,
		BtnReward2,
		TxtTime,
		TxtReward,
		BtnWelfare37Card,
		PnlNor,
		PnlReceive,
		PnlFinish,
		PnlFinishBgMask
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CheckInRewardCard _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CheckInRewardCard checkInRewardCard = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					checkInRewardCard.CheckInRewardItems = new CheckInRewardItem[checkInRewardCard.BtnComponentIds.Length];
					List<UniTask> list = new List<UniTask>(checkInRewardCard.BtnComponentIds.Length);
					for (int i = 0; i < checkInRewardCard.BtnComponentIds.Length; i++)
					{
						UUIButtonComponent? button = checkInRewardCard.GetButton(checkInRewardCard.BtnComponentIds[i]);
						AActor val = ((button != null) ? ((UActorComponent)button).GetOwner() : null);
						if (val == null)
						{
							Log.Instance.Error((ELogModule)199, (ELogAuthor)113, "[ActivitySubViewCheckInReward] 签到按钮组件缺失", new ReadOnlySpan<(string, object)>(("ComponentId", (object)checkInRewardCard.BtnComponentIds[i])));
							continue;
						}
						CheckInRewardItem checkInRewardItem = new CheckInRewardItem();
						checkInRewardCard.CheckInRewardItems[i] = checkInRewardItem;
						CheckInRewardItem obj = checkInRewardCard.CheckInRewardItems[i];
						obj.OnClickAction = (Action)Delegate.Combine(obj.OnClickAction, new Action(checkInRewardCard.OnClickedButton));
						list.Add(checkInRewardItem.CreateThenShowByActorAsync(val));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val3, ref this);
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

	private TimePointRewardData? Data;

	private CheckInRewardItem[]? CheckInRewardItems;

	public Action OnClickAction;

	private string ItemTexture1Hor = "";

	private string ItemTexture1Nor = "";

	private string ItemTexture2Hor = "";

	private string ItemTexture2Nor = "";

	private readonly int[] BtnComponentIds = new int[2] { 1, 2 };

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickedButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
	}

	public void Refresh(TimePointRewardData data)
	{
		Data = data;
		RefreshItem();
		RefreshTxtTime();
		RefreshLockedAndReceived();
	}

	private void RefreshItem()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable timePointRewardById = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(Data.Id);
		int num = 0;
		TimePointRewardActivity value = timePointRewardById.Value;
		foreach (IntPair item in value.RewardsIter())
		{
			IntPair current = item;
			CheckInRewardItems[num++].Refresh(Data, current.Item1, current.Item2);
		}
	}

	private void RefreshTxtTime()
	{
		int currentCheckInCount = Data.CurrentCheckInCount;
		int conditionCount = Data.ConditionCount;
		string text = "";
		text = ((currentCheckInCount >= conditionCount) ? $"<color={"#ffffff"}>{conditionCount}</color>/{conditionCount}" : $"<color={"#bcbcbc"}>{currentCheckInCount}</color>/{conditionCount}");
		GetText(3).SetText(text, true);
	}

	private void RefreshLockedAndReceived()
	{
		ETimePointRewardState? eTimePointRewardState = Data?.RewardState;
		if (!eTimePointRewardState.HasValue)
		{
			return;
		}
		switch (eTimePointRewardState.GetValueOrDefault())
		{
		case ETimePointRewardState.Lock:
		{
			UUIItem? item11 = GetItem(6);
			if (item11 != null)
			{
				item11.SetUIActive(true);
			}
			UUIItem? item12 = GetItem(7);
			if (item12 != null)
			{
				item12.SetUIActive(false);
			}
			UUIItem? item13 = GetItem(8);
			if (item13 != null)
			{
				item13.SetUIActive(false);
			}
			UUIItem? item14 = GetItem(9);
			if (item14 != null)
			{
				item14.SetUIActive(false);
			}
			UUIItem? item15 = GetItem(0);
			if (item15 != null)
			{
				item15.SetUIActive(false);
			}
			CheckInRewardItems[0].SetTextIcon(ItemTexture1Nor);
			CheckInRewardItems[1].SetTextIcon(ItemTexture2Nor);
			UUIButtonComponent? button3 = GetButton(5);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "SecretText1");
			break;
		}
		case ETimePointRewardState.UnlockAndUnClaimed:
		{
			UUIItem? item6 = GetItem(6);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			UUIItem? item7 = GetItem(7);
			if (item7 != null)
			{
				item7.SetUIActive(true);
			}
			UUIItem? item8 = GetItem(8);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			UUIItem? item9 = GetItem(9);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
			UUIItem? item10 = GetItem(0);
			if (item10 != null)
			{
				item10.SetUIActive(true);
			}
			CheckInRewardItems[0].SetTextIcon(ItemTexture1Hor);
			CheckInRewardItems[1].SetTextIcon(ItemTexture2Hor);
			UUIButtonComponent? button2 = GetButton(5);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "SecretText2");
			break;
		}
		case ETimePointRewardState.UnlockAndClaimed:
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIItem? item3 = GetItem(8);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(9);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			UUIItem? item5 = GetItem(0);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			CheckInRewardItems[0].SetTextIcon(ItemTexture1Nor);
			CheckInRewardItems[1].SetTextIcon(ItemTexture2Nor);
			UUIButtonComponent? button = GetButton(5);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "SecretText3");
			break;
		}
		}
	}

	public void SetItemTexturePath(int cardIndex = 0)
	{
		if (cardIndex == 0)
		{
			ItemTexture1Hor = "T_Welfare37Icon01Hor";
			ItemTexture1Nor = "T_Welfare37Icon01Nor";
			ItemTexture2Hor = "T_Welfare37Icon02Hor";
			ItemTexture2Nor = "T_Welfare37Icon02Nor";
		}
		else
		{
			ItemTexture1Hor = "T_Welfare37Icon01Hor";
			ItemTexture1Nor = "T_Welfare37Icon01Nor";
			ItemTexture2Hor = "T_Welfare37Icon03Hor";
			ItemTexture2Nor = "T_Welfare37Icon03Nor";
		}
	}

	private void OnClickedButton()
	{
		TimePointRewardData? data = Data;
		if (data != null && data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			OnClickAction?.Invoke();
		}
	}
}
