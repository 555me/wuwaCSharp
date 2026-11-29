using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityTurntableQuestItem : UiPanelBase
{
	private class EQuestComponents
	{
		public const int Title = 0;

		public const int Txt = 1;

		public const int ItemGrid = 2;

		public const int Button = 3;

		public const int RedDot = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableQuestItem _003C_003E4__this;

		private ActivitySmallItemGrid _003CrewardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableQuestItem activityTurntableQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CrewardItem_003E5__2 = new ActivitySmallItemGrid();
					UniTask val = _003CrewardItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)activityTurntableQuestItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				activityTurntableQuestItem.RewardItemGrid = _003CrewardItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrewardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrewardItem_003E5__2 = null;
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

	private int QuestId;

	private int ActivityId;

	private ActivitySmallItemGrid? RewardItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickedQuestJump));
		BtnBindInfo = list2;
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

	public void Refresh(bool isFinished, TItem reward, int questId, int activityId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ItemGridData data = new ItemGridData
		{
			Item = reward,
			HasClaimed = isFinished
		};
		RewardItemGrid.Refresh(data);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(!isFinished);
		QuestId = questId;
		ActivityId = activityId;
	}

	public void SetTitle(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId, args);
	}

	public void SetTxtById(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetTxt(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetRedDot(bool bVisible)
	{
		GetItem(4).SetUIActive(bVisible);
	}

	private void OnClickedQuestJump()
	{
		if (QuestId != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, QuestId);
			GetTurntableData()?.ReadCurrentUnlockQuest();
		}
	}

	private ActivityTurntableData? GetTurntableData()
	{
		if (ActivityId != 0)
		{
			return ActivityModel.Instance.GetActivityById(ActivityId) as ActivityTurntableData;
		}
		return null;
	}
}
