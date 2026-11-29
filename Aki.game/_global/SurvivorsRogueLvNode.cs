using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRogueLvNode : GridProxyAbstract<ISurvivorsLvNodeData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayImportantNodeAnim_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueLvNode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueLvNode survivorsRogueLvNode = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRogueLvNode.SetAnimOn(bOn: true);
					UniTask val = survivorsRogueLvNode.LevelSequencePlayer.PlaySequenceAsync("LevelUp", new CustomPromise<bool>(), blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayImportantNodeAnim_003Ed__15>(ref val2, ref this);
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

	private const string SEQ_LIGHT = "Start";

	private const string SEQ_CLOSE = "Close";

	private const string SEQ_EVOLVE = "LevelUp";

	protected LevelSequencePlayer? LevelSequencePlayer;

	private bool AnimState;

	public ISurvivorsLvNodeData Data { get; set; }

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
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(ISurvivorsLvNodeData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshType(data.IsImportant);
		RefreshState(data.State);
	}

	private void RefreshType(bool isImportant)
	{
		GetItem(0).SetUIActive(isImportant);
		GetItem(4).SetUIActive(!isImportant);
	}

	public void RefreshState(ESurvivorsLvState state)
	{
		bool uIActive = state == ESurvivorsLvState.Activated;
		bool flag = state == ESurvivorsLvState.Highlight;
		GetItem(2).SetUIActive(flag);
		GetItem(3).SetUIActive(uIActive);
		GetItem(6).SetUIActive(flag);
		GetItem(7).SetUIActive(uIActive);
		SetAnimOn(flag);
	}

	public void SetAnimOn(bool bOn)
	{
		if (bOn != AnimState)
		{
			AnimState = bOn;
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("Start"))
			{
				LevelSequencePlayer.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
			}
			LevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
			if (levelSequencePlayer2 != null && levelSequencePlayer2.IsPlayingSequence("Close"))
			{
				LevelSequencePlayer.StopSequenceByKey("Close", needEvent: false, toLastFrame: true);
			}
			LevelSequencePlayer.PlayLevelSequenceByName(bOn ? "Start" : "Close");
		}
	}

	[AsyncStateMachine(typeof(_003CPlayImportantNodeAnim_003Ed__15))]
	public UniTask PlayImportantNodeAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayImportantNodeAnim_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayImportantNodeAnim_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override object GetKey(ISurvivorsLvNodeData data, int displayIndex)
	{
		return data.Lv;
	}
}
