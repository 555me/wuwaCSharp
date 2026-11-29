using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.MapRogue;

public abstract class MapRogueOp
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartExecuteAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueOp _003C_003E4__this;

		public MapRogueGameInfo gameInfo;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueOp mapRogueOp = _003C_003E4__this;
			try
			{
				UniTask promise;
				Awaiter val;
				switch (num)
				{
				default:
					if (mapRogueOp.ExecuteInMapView && gameInfo.ViewOpenPromise != null && gameInfo.ViewOpenPromise.IsPending)
					{
						promise = gameInfo.ViewOpenPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartExecuteAsync_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_00ab;
					}
					goto IL_00b2;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ab;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c1;
					}
					IL_00b2:
					if (!mapRogueOp.ExecuteAfterMapViewShow)
					{
						break;
					}
					if (gameInfo.ViewShowPromise != null && gameInfo.ViewShowPromise.IsPending)
					{
						promise = gameInfo.ViewShowPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartExecuteAsync_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					goto IL_0144;
					IL_01c1:
					val.GetResult();
					break;
					IL_013d:
					val.GetResult();
					goto IL_0144;
					IL_0144:
					if (gameInfo.ViewLoadPromise == null || !gameInfo.ViewLoadPromise.IsPending)
					{
						break;
					}
					promise = gameInfo.ViewLoadPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartExecuteAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_01c1;
					IL_00ab:
					val.GetResult();
					goto IL_00b2;
				}
				mapRogueOp.CurrentStep = 0;
				mapRogueOp.OnStartExecute(gameInfo);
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

	public int IncId = -1;

	public RogueResOpData Data;

	public bool ExecuteInMapView = true;

	public bool ExecuteAfterMapViewShow;

	protected int CurrentStep = -1;

	public int OpExecuteClientId;

	public ERogueOpPriority Priority = ERogueOpPriority.Normal;

	public abstract int StepSize { get; set; }

	public RogueResOpType Type
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Data.RogueResOpType;
		}
	}

	public bool IsFinished => CurrentStep > StepSize;

	public bool IsStartExecute => CurrentStep >= 0;

	public void Update(RogueResOpData data, MapRogueGameInfo gameInfo)
	{
		Data = data;
		IncId = Data.IncId;
		OnUpdate(gameInfo);
	}

	public override string ToString()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		return $"IncId:{IncId} Type:{Data.RogueResOpType} Step:{CurrentStep}";
	}

	public void BattleStateUpdate(bool inBattle, MapRogueGameInfo gameInfo)
	{
		OnBattleStateUpdate(inBattle, gameInfo);
	}

	public void StartExecute(MapRogueGameInfo gameInfo)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (OnBeforeStartExecuteCheck(gameInfo) && CurrentStep == -1)
		{
			StartExecuteAsync(gameInfo);
		}
	}

	[AsyncStateMachine(typeof(_003CStartExecuteAsync_003Ed__20))]
	private UniTask StartExecuteAsync(MapRogueGameInfo gameInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartExecuteAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameInfo = gameInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartExecuteAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Execute(MapRogueGameInfo gameInfo, Action<bool>? callback = null)
	{
		if (!IsFinished)
		{
			CurrentStep++;
			if (CurrentStep > StepSize)
			{
				Finish(gameInfo, callback);
				return;
			}
			OnExecute(gameInfo);
			callback?.Invoke(obj: true);
		}
	}

	public void Delete(MapRogueGameInfo gameInfo)
	{
		OnDelete(gameInfo);
	}

	private void Finish(MapRogueGameInfo gameInfo, Action<bool>? callback = null)
	{
		OnFinish(gameInfo);
		ExecuteOp(callback);
	}

	protected void ExecuteOp(Action<bool>? callback = null)
	{
		MapRogueController.Instance.RequestExecuteOp(IncId, OpExecuteClientId, callback);
	}

	protected void ExecuteOpMultiSelect(List<int> ids, Action<bool>? callback = null)
	{
		MapRogueController.Instance.RequestExecuteOpMultiSelect(IncId, ids, callback);
	}

	protected virtual void OnUpdate(MapRogueGameInfo gameInfo)
	{
	}

	protected virtual void OnBattleStateUpdate(bool inBattle, MapRogueGameInfo gameInfo)
	{
	}

	protected virtual void OnStartExecute(MapRogueGameInfo gameInfo)
	{
	}

	protected virtual void OnExecute(MapRogueGameInfo gameInfo)
	{
	}

	protected virtual void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected virtual void OnDelete(MapRogueGameInfo gameInfo)
	{
	}

	protected virtual bool OnBeforeStartExecuteCheck(MapRogueGameInfo gameInfo)
	{
		return true;
	}
}
