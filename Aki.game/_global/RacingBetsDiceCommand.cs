using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class RacingBetsDiceCommand : RacingBetsCommandBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDiceCommand _003C_003E4__this;

		private Awaiter<UMaterialParameterCollection> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDiceCommand racingBetsDiceCommand = _003C_003E4__this;
			try
			{
				Awaiter<UMaterialParameterCollection> val2;
				Awaiter val;
				UniTask val3;
				UMaterialParameterCollection result;
				switch (num)
				{
				default:
					val2 = RacingBetsModel.Instance.LoadDiceMaterialParameterCollection().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMaterialParameterCollection>, _003COnExecute_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_0080;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f6:
					val.GetResult();
					val3 = racingBetsDiceCommand.PlayFreeCameraBlend();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0158;
					IL_0080:
					result = val2.GetResult();
					racingBetsDiceCommand.DiceMaterialParameterCollection = result;
					racingBetsDiceCommand.InitDiceParameter(racingBetsDiceCommand.DangoDiceList);
					val3 = racingBetsDiceCommand.PlayDiceOrderAnim();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00f6;
					IL_0158:
					val.GetResult();
					val3 = racingBetsDiceCommand.PlayDiceAnim();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__12>(ref val, ref this);
						return;
					}
					break;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayDiceAnim_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDiceCommand _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDiceCommand racingBetsDiceCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				if (!racingBetsDiceCommand.IsAborted)
				{
					CustomPromise val2 = new CustomPromise();
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoExposure 0", (APlayerController)null);
					BP_DiceOL_C? diceOutlineBp = racingBetsDiceCommand.DiceOutlineBp;
					if (diceOutlineBp != null)
					{
						((AActor)diceOutlineBp).SetActorHiddenInGame(false);
					}
					EventSystem.Instance.Emit<int, CustomPromise>(EEventName.OnRacingBetsDiceAnim, racingBetsDiceCommand.DangoDiceList.Count, val2);
					UniTask promise = val2.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDiceAnim_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				}
				goto end_IL_000e;
				IL_00ba:
				val.GetResult();
				BP_DiceOL_C? diceOutlineBp2 = racingBetsDiceCommand.DiceOutlineBp;
				if (diceOutlineBp2 != null)
				{
					((AActor)diceOutlineBp2).SetActorHiddenInGame(true);
				}
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoExposure 1", (APlayerController)null);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayDiceOrderAnim_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDiceCommand _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected Obj, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDiceCommand racingBetsDiceCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (!racingBetsDiceCommand.IsAborted)
				{
					CustomPromise val2 = new CustomPromise();
					EventSystem.Instance.Emit<int, IReadOnlyList<DangoIdToDiceNum>, CustomPromise>(EEventName.OnRacingBetsDangoOrderRefresh, racingBetsDiceCommand.Round, racingBetsDiceCommand.DangoDiceList, val2);
					UniTask promise = val2.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDiceOrderAnim_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0096;
				}
				goto end_IL_000e;
				IL_0096:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayFreeCameraBlend_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsDiceCommand _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsDiceCommand racingBetsDiceCommand = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_016c;
				}
				if (!racingBetsDiceCommand.IsAborted)
				{
					AudioSystem.Instance.PostEvent("play_ui_fx_spl_rsnt_weapon_cam_in");
					float num2 = UGameplayStatics.GetGlobalTimeDilation((UObject)(object)GlobalData.World);
					if (num2 == 0f)
					{
						num2 = 1f;
					}
					float num3 = 1f / num2;
					if (racingBetsDiceCommand.DiceCamera != null)
					{
						Vector location = racingBetsDiceCommand.Location;
						FVectorDouble val2 = ((AActor)racingBetsDiceCommand.DiceCamera).D_K2_GetActorLocation();
						location.FromUeVector(ref val2);
						Rotator rotator = racingBetsDiceCommand.Rotator;
						FRotator val3 = ((AActor)racingBetsDiceCommand.DiceCamera).K2_GetActorRotation();
						rotator.FromUeRotator(ref val3);
					}
					float fov = ((racingBetsDiceCommand.DiceCamera != null) ? racingBetsDiceCommand.GetDynamicFov(racingBetsDiceCommand.DiceCamera.GetCineCameraComponent()) : 0f);
					CameraController.Instance.MainModel.FreeCamera?.LogicComponent?.ApplyCameraBlend(racingBetsDiceCommand.Location, racingBetsDiceCommand.Rotator, 0f, num3, DangoGlobalModel.Instance.Config?.BeforeMoveCameraCurve, fov);
					UniTask val4 = TimerSystem.FlowTimeInstance.Wait((float)(int)(num3 * (float)TimeUtil.Instance.InverseMillisecond), (Stat)null);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFreeCameraBlend_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_016c;
				}
				goto end_IL_000e;
				IL_016c:
				val.GetResult();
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

	private int Round;

	private List<DangoIdToDiceNum> DangoDiceList;

	private UMaterialParameterCollection? DiceMaterialParameterCollection;

	private BP_DiceOL_C? DiceOutlineBp;

	private ACineCameraActor? DiceCamera;

	private FName ProcessName;

	protected readonly Vector Location = Vector.Create();

	protected readonly Rotator Rotator = Rotator.Create();

	private readonly Regex DiceColorRegex = new Regex("R=([\\d.]+),G=([\\d.]+),B=([\\d.]+),A=([\\d.]+)");

	public override ERacingBetsCommandType CommandType => ERacingBetsCommandType.Dice;

	public void Init(int round, List<DangoIdToDiceNum> dangoDiceList)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Round = round;
		DangoDiceList = dangoDiceList;
		DiceOutlineBp = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("DiceBp").Value, (ECollectActorType)1) as BP_DiceOL_C;
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("DiceCamera").Value, (ECollectActorType)1);
		DiceCamera = (ACineCameraActor?)(object)((actorWithTag is ACineCameraActor) ? actorWithTag : null);
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__12))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDiceParameter(List<DangoIdToDiceNum> dangoDiceList)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		ProcessName = FNameUtil.GetDynamicFName("Ani_Process").Value;
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, ProcessName, 0f);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName("DiceNub").Value, (float)dangoDiceList.Count);
		int num = Random.Shared.Next(RacingBetsDefine.RacingBetsDiceIndexList.Length);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName("Ani_Num").Value, (float)RacingBetsDefine.RacingBetsDiceIndexList[num]);
		for (int i = 0; i < dangoDiceList.Count; i++)
		{
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance), DiceMaterialParameterCollection, FNameUtil.GetDynamicFName($"DicePoints_{i + 1}").Value, (float)dangoDiceList[i].Num);
			Nullable val = DangoConfig.Instance?.GetDiceById(dangoDiceList[i].DiceId);
			if (val.HasValue)
			{
				Dice value = val.Value;
				Nullable val2 = ParseLineColorString(value.DiceColor);
				if (val2.HasValue)
				{
					UWorld world = UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance);
					UMaterialParameterCollection? diceMaterialParameterCollection = DiceMaterialParameterCollection;
					FName value2 = FNameUtil.GetDynamicFName($"DiceColor_{i + 1}").Value;
					FLinearColor value3 = val2.Value;
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world, diceMaterialParameterCollection, value2, ref value3);
				}
				value = val.Value;
				Nullable val3 = ParseLineColorString(value.DiceNumColor);
				if (val3.HasValue)
				{
					UWorld world2 = UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance);
					UMaterialParameterCollection? diceMaterialParameterCollection2 = DiceMaterialParameterCollection;
					FName value4 = FNameUtil.GetDynamicFName($"NumColor_{i + 1}").Value;
					FLinearColor value3 = val3.Value;
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world2, diceMaterialParameterCollection2, value4, ref value3);
				}
				value = val.Value;
				Nullable val4 = ParseLineColorString(value.DiceHighLightColor);
				if (val4.HasValue)
				{
					UWorld world3 = UObjectExtensions.GetWorld((UObject)(object)GlobalData.GameInstance);
					UMaterialParameterCollection? diceMaterialParameterCollection3 = DiceMaterialParameterCollection;
					FName value5 = FNameUtil.GetDynamicFName($"HeighLightColor_{i + 1}").Value;
					FLinearColor value3 = val4.Value;
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)world3, diceMaterialParameterCollection3, value5, ref value3);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayDiceOrderAnim_003Ed__14))]
	private UniTask PlayDiceOrderAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDiceOrderAnim_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDiceOrderAnim_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayFreeCameraBlend_003Ed__15))]
	private UniTask PlayFreeCameraBlend()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFreeCameraBlend_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFreeCameraBlend_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayDiceAnim_003Ed__16))]
	private UniTask PlayDiceAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDiceAnim_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDiceAnim_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override string LogInfo()
	{
		return "RacingBetsDiceCommand";
	}

	private Nullable ParseLineColorString(string colorString)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Match match = DiceColorRegex.Match(colorString);
		if (!match.Success)
		{
			return null;
		}
		float num = float.Parse(match.Groups[1].Value);
		float num2 = float.Parse(match.Groups[2].Value);
		float num3 = float.Parse(match.Groups[3].Value);
		float num4 = float.Parse(match.Groups[4].Value);
		return new FLinearColor(num, num2, num3, num4);
	}

	private float GetDynamicFov(UCineCameraComponent cameraComponent)
	{
		float sensorAspectRatio = cameraComponent.Filmback.SensorAspectRatio;
		float fieldOfView = ((UCameraComponent)cameraComponent).FieldOfView;
		Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
		if (viewportSize.X / viewportSize.Y > (double)sensorAspectRatio)
		{
			return fieldOfView;
		}
		return GetDynamicVerticalFieldOfView(fieldOfView, sensorAspectRatio);
	}

	private float GetDynamicVerticalFieldOfView(float fov, float aspectRatio)
	{
		Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
		float num = MathCommon.DegreeToRadian(fov);
		double num2 = viewportSize.X / viewportSize.Y;
		return MathCommon.RadianToDegree((float)(Math.Atan((double)aspectRatio / num2 * Math.Tan(num / 2f)) * 2.0));
	}
}
