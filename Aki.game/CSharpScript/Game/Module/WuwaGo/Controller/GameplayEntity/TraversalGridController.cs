using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class TraversalGridController : GameplayEntityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecuteAction_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__6>(ref val, ref this);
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

	private WuWaGoGrid? GridRef;

	public TraversalGridController(WuWaGoGameplayEntityBase entity, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode)
		: base(entity, gameData, gameMode)
	{
	}

	protected override bool OnCreate()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (!base.OnCreate())
		{
			return false;
		}
		if ((int)Entity.EntityType != 9)
		{
			GridRef = GameData.GetGridById(Entity.StandGridId);
			GridRef?.AddOccupiedUnitChangedListener(OnOccupiedChanged);
			int num = GridRef?.OccupiedUnitId ?? 0;
			if (num != 0)
			{
				HandleOccupiedChanged(num);
			}
		}
		return true;
	}

	protected override void OnDestroy()
	{
		GridRef?.RemoveOccupiedUnitChangedListener(OnOccupiedChanged);
		GridRef = null;
		base.OnDestroy();
	}

	private void HandleOccupiedChanged(int unitId)
	{
		int? num = GameData.MainControlRole?.Id;
		if (num.HasValue && unitId == num.Value && Entity.SetState(EGameplayEntityState.Activated))
		{
			GridRef?.RemoveOccupiedUnitChangedListener(OnOccupiedChanged);
			GridRef = null;
		}
	}

	private void OnOccupiedChanged(WuWaGoGrid grid, int prevUnitId, int currentUnitId)
	{
		HandleOccupiedChanged(currentUnitId);
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__6))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
