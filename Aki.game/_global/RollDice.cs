using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Module.RacingBets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class RollDice
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RollDice _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UMaterialParameterCollection> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RollDice rollDice = _003C_003E4__this;
			try
			{
				UniTask promise;
				Awaiter val;
				Awaiter<UMaterialParameterCollection> val2;
				UMaterialParameterCollection result;
				switch (num)
				{
				default:
					if (rollDice.Promise != null)
					{
						promise = rollDice.Promise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_0084;
					}
					goto IL_008b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ea;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0179;
					}
					IL_0179:
					val.GetResult();
					break;
					IL_00ea:
					result = val2.GetResult();
					rollDice.DiceMaterialParameterCollection = result;
					rollDice.Promise = new CustomPromise();
					rollDice.UpdateSceneBind();
					rollDice.UpdateDiceParameter();
					rollDice.TickEnd();
					if (rollDice.Promise == null)
					{
						break;
					}
					promise = rollDice.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0179;
					IL_0084:
					val.GetResult();
					goto IL_008b;
					IL_008b:
					val2 = RacingBetsModel.Instance.LoadDiceMaterialParameterCollection().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMaterialParameterCollection>, _003CRun_003Ed__14>(ref val2, ref this);
						return;
					}
					goto IL_00ea;
				}
				rollDice.Promise = null;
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

	private UMaterialParameterCollection DiceMaterialParameterCollection;

	public CustomPromise? Promise;

	private TimerHandle? TimerHandle;

	private readonly float TickMaxTime = 5000f;

	private readonly int AniCount = 10;

	private float TickTime;

	private FName ProcessName;

	public Action? TimerCreate;

	public Action? TimerRemove;

	public IRollDiceParam? Param;

	public BP_DiceOL_C? DiceOutlineBp;

	public ACineCameraActor? DiceCamera;

	private RollDice(IRollDiceParam param)
	{
		Param = param;
	}

	public static RollDice Create(IRollDiceParam param)
	{
		return new RollDice(param);
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__14))]
	public UniTask Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateDiceParameter()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		IRollDiceParam param = Param;
		TimerRemove?.Invoke();
		ProcessName = FNameUtil.GetDynamicFName("Ani_Process").Value;
		UpdateProgress((param?.AniProcess).GetValueOrDefault());
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName("DiceNub").Value, (float)(param?.DicePoints.Length ?? 0));
		int num = param?.AniNum ?? AniCount;
		int num2 = (int)Math.Floor((float)(Random.Shared.NextDouble() * (double)num));
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName("Ani_Num").Value, (float)num2);
		if (param?.DicePoints != null)
		{
			for (int i = 0; i < param.DicePoints.Length; i++)
			{
				int num3 = param.DicePoints[i];
				UpdateDicePoint(num3, i);
			}
		}
	}

	public void UpdateSceneBind()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Param?.BpDiceCase != null)
		{
			DiceOutlineBp = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(Param.BpDiceCase).Value, (ECollectActorType)1) as BP_DiceOL_C;
		}
		if (Param?.DiceCameraCase != null)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(Param.DiceCameraCase).Value, (ECollectActorType)1);
			DiceCamera = (ACineCameraActor?)(object)((actorWithTag is ACineCameraActor) ? actorWithTag : null);
		}
	}

	public void UpdateDicePoint(int num, int index = 0)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName($"DicePoints_{index + 1}").Value, (float)num);
	}

	private void UpdateProgress(float process)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, ProcessName, process);
	}

	private void OnTick(float deltaTime)
	{
		TickTime += deltaTime;
		if (TickTime >= TickMaxTime)
		{
			TickEnd();
			return;
		}
		float process = TickTime / TickMaxTime;
		UpdateProgress(process);
	}

	public void TimerSystemCreate()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void TimerSystemRemove()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public void FlowSystemCreate()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.FlowTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void FlowSystemRemove()
	{
		if (TimerHandle != null)
		{
			TimerSystem.FlowTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void TickEnd()
	{
		TimerRemove?.Invoke();
		CustomPromise? promise = Promise;
		if (promise != null)
		{
			promise.SetResult();
		}
		Promise = null;
	}

	public void TickStart()
	{
		TickTime = 0f;
		TimerCreate?.Invoke();
	}
}
