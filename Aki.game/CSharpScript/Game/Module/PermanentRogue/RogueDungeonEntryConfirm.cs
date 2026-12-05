using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueDungeonEntryConfirm : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueDungeonEntryConfirm _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueDungeonEntryConfirm rogueDungeonEntryConfirm = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = rogueDungeonEntryConfirm.GetItem(0);
					rogueDungeonEntryConfirm.PanelLock = new FunctionalPanelConditionLock();
					list.Add(rogueDungeonEntryConfirm.PanelLock.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = rogueDungeonEntryConfirm.GetItem(1);
					rogueDungeonEntryConfirm.FunctionButton = new ActivityButtonItem();
					rogueDungeonEntryConfirm.FunctionButton.SetExtraFunction(rogueDungeonEntryConfirm.ExtraButtonFunction);
					list.Add(rogueDungeonEntryConfirm.FunctionButton.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	protected int DungeonId;

	public ActivityButtonItem? FunctionButton;

	public FunctionalPanelConditionLock? PanelLock;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExtraButtonFunction()
	{
		EventSystem.Instance.Emit(EEventName.RogueResEnterInstClicked);
		(ActivityManager.GetActivityController((ActivityType)45) as ActivityPermanentRogueController).RequestEnterDungeon(DungeonId);
		ActivityPermanentRogueModel.Instance.SetCurrentSelectedInst(DungeonId);
	}

	public void SetLockTextByTextId(string textId, params string[] args)
	{
		PanelLock.SetTextByTextId(textId, args);
	}

	public void SetLockSpriteVisible(bool bVisible)
	{
		PanelLock.SetSpriteVisible(bVisible);
	}

	public void SetPanelConditionVisible(bool bVisible)
	{
		GetItem(0).SetUIActive(bVisible);
	}

	public void SetLockConditionButtonVisible(bool bVisible)
	{
		PanelLock.SetButtonVisible(bVisible);
	}

	public void Refresh(int dungeonId)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		DungeonId = dungeonId;
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		bool flag = instance.CheckInstanceUnlock(dungeonId);
		SetPanelConditionVisible(!flag);
		SetLockSpriteVisible(!flag);
		if (!flag)
		{
			string unlockTextIdById = instance.GetUnlockTextIdById(dungeonId);
			int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(dungeonId);
			if (unlockCondition[0] == 1)
			{
				SetLockTextByTextId(unlockTextIdById ?? "", unlockCondition[1].ToString());
			}
			else if (unlockCondition[0] == 4)
			{
				Nullable config = InstanceDungeonConfig.Instance.GetConfig(dungeonId);
				if (config.HasValue)
				{
					string textId = unlockTextIdById ?? "";
					string[] array = new string[1];
					InstanceDungeon value = config.Value;
					array[0] = value.MapName;
					SetLockTextByTextId(textId, array);
				}
			}
		}
		FunctionButton?.SetUiActive(flag);
	}
}
