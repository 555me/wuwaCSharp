using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsOrganEffectCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsOrganEffectCommand _003C_003E4__this;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsOrganEffectCommand racingBetsOrganEffectCommand = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val5;
				if (num != 0)
				{
					CustomPromise<UniTaskVoid> val = new CustomPromise<UniTaskVoid>();
					UiManager.Instance.OpenView(EUiViewName.RacingBetsTerrainTip, new object[3]
					{
						racingBetsOrganEffectCommand.OrganEffectAction.OrganId,
						racingBetsOrganEffectCommand.OrganEffectAction.DangoId,
						val
					});
					int id = RacingBetsModel.Instance.GetRacingBetsSeasonData().Id;
					int pointTotal = RacingBetsConfig.Instance.GetPointTotal(id);
					int sortId = ((racingBetsOrganEffectCommand.OrganEffectAction.OrganPoint - 1) % pointTotal + pointTotal) % pointTotal + 1;
					int? pointIdBySortId = RacingBetsConfig.Instance.GetPointIdBySortId(id, sortId);
					Nullable organConfig = RacingBetsConfig.Instance.GetOrganConfig(racingBetsOrganEffectCommand.OrganEffectAction.OrganId);
					if (pointIdBySortId.HasValue && organConfig.HasValue)
					{
						RacingBetsOrgan value = organConfig.Value;
						if (!string.IsNullOrEmpty(value.ActiveSceneEffectPath))
						{
							ChessboardPoint? chessboardPoint = ChessModel.Instance.GetChessboardPoint(pointIdBySortId.Value);
							Vector pointLocation = chessboardPoint.GetPointLocation();
							Rotator pointRotator = chessboardPoint.GetPointRotator();
							FRotator val2 = pointRotator.ToUeRotator();
							FVectorDouble val3 = pointLocation.ToUeVector(false);
							FVector val4 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
							FTransformDouble value2 = new FTransformDouble(ref val2, ref val3, ref val4);
							EffectSystem instance = EffectSystem.Instance;
							UWorld? world = GlobalData.World;
							Nullable transform = value2;
							value = organConfig.Value;
							int num2 = instance.SpawnEffect((UObject?)(object)world, in transform, value.ActiveSceneEffectPath, "[RacingBetsOrganEffectCommand]");
							if (num2 != 0)
							{
								RacingBetsModel.Instance.AddDungeonEffectHandle(num2);
							}
						}
					}
					val5 = val.Promise.GetAwaiter();
					if (!val5.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val5;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003COnExecute_003Ed__4>(ref val5, ref this);
						return;
					}
				}
				else
				{
					val5 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val5.GetResult();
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

	private RacingBetsOrganEffect OrganEffectAction;

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.OrganEffect;

	public void Init(RacingBetsOrganEffect organEffectAction)
	{
		OrganEffectAction = organEffectAction;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__4))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string LogInfo()
	{
		return "RacingBetsOrganEffectCommand";
	}
}
