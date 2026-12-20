using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Plot.Sequence;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsSequencePlayerRepository
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPlayerClass_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<UClass>> _003C_003Et__builder;

		public DartsSequencePlayerRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public float timeoutSeconds;

		public string path;

		private int _003CloadHandle_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UClass>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSequencePlayerRepository dartsSequencePlayerRepository = _003C_003E4__this;
			DartsValueResult<UClass> result2;
			try
			{
				Awaiter<DartsPresentationTaskResult<UClass>> val;
				if (num != 0)
				{
					DartsSequencePlayerRepository dartsSequencePlayerRepository2 = _003C_003E4__this;
					DartsCancellationToken token = this.token;
					DartsPresentationTask<UClass> task = new DartsPresentationTask<UClass>(timeoutSeconds, token);
					bool callbackCalled = false;
					_003CloadHandle_003E5__2 = ResourceSystem.Instance.LoadAsync<UClass>(path, (Action<UClass, string>)((UClass? playerClass, string _) =>
					{
						callbackCalled = true;
						task.TryComplete((playerClass == null || !((UnrealObject)playerClass).IsValid() || dartsSequencePlayerRepository2.Disposed || token.IsCancelled) ? EDartsPresentationCompletionReason.ResourceMissing : EDartsPresentationCompletionReason.Completed, playerClass);
					}), 100, "js_undefined");
					dartsSequencePlayerRepository.TrackLoadHandle(_003CloadHandle_003E5__2, callbackCalled, task);
					val = task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UClass>>, _003CLoadPlayerClass_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartsPresentationTaskResult<UClass> result = val.GetResult();
				dartsSequencePlayerRepository.FinishLoadHandle(_003CloadHandle_003E5__2, result.Reason);
				if (result.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_013a;
				}
				UClass? value = result.Value;
				if (value == null || !((UnrealObject)value).IsValid())
				{
					goto IL_013a;
				}
				result2 = DartsResult.OkValue<UClass>(result.Value);
				goto end_IL_000e;
				IL_013a:
				result2 = DartsResult.FailValue<UClass>(ResolveLoadResultCode(result.Reason), $"Failed to load darts sequence player class: {path}, reason={result.Reason}");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadPlayerMesh_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<USkeletalMesh>> _003C_003Et__builder;

		public DartsSequencePlayerRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public float timeoutSeconds;

		public string path;

		private int _003CloadHandle_003E5__2;

		private Awaiter<DartsPresentationTaskResult<USkeletalMesh>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSequencePlayerRepository dartsSequencePlayerRepository = _003C_003E4__this;
			DartsValueResult<USkeletalMesh> result2;
			try
			{
				Awaiter<DartsPresentationTaskResult<USkeletalMesh>> val;
				if (num != 0)
				{
					DartsSequencePlayerRepository dartsSequencePlayerRepository2 = _003C_003E4__this;
					DartsCancellationToken token = this.token;
					DartsPresentationTask<USkeletalMesh> task = new DartsPresentationTask<USkeletalMesh>(timeoutSeconds, token);
					bool callbackCalled = false;
					_003CloadHandle_003E5__2 = ResourceSystem.Instance.LoadAsync<USkeletalMesh>(path, (Action<USkeletalMesh, string>)((USkeletalMesh? mesh, string _) =>
					{
						callbackCalled = true;
						task.TryComplete((mesh == null || !((UnrealObject)mesh).IsValid() || dartsSequencePlayerRepository2.Disposed || token.IsCancelled) ? EDartsPresentationCompletionReason.ResourceMissing : EDartsPresentationCompletionReason.Completed, mesh);
					}), 100, "js_undefined");
					dartsSequencePlayerRepository.TrackLoadHandle(_003CloadHandle_003E5__2, callbackCalled, task);
					val = task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<USkeletalMesh>>, _003CLoadPlayerMesh_003Ed__7>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartsPresentationTaskResult<USkeletalMesh> result = val.GetResult();
				dartsSequencePlayerRepository.FinishLoadHandle(_003CloadHandle_003E5__2, result.Reason);
				if (result.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_013a;
				}
				USkeletalMesh? value = result.Value;
				if (value == null || !((UnrealObject)value).IsValid())
				{
					goto IL_013a;
				}
				result2 = DartsResult.OkValue<USkeletalMesh>(result.Value);
				goto end_IL_000e;
				IL_013a:
				result2 = DartsResult.FailValue<USkeletalMesh>(ResolveLoadResultCode(result.Reason), $"Failed to load darts sequence player mesh: {path}, reason={result.Reason}");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CPrepareAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsSequencePlayerRepository _003C_003E4__this;

		public float timeoutSeconds;

		public DartsCancellationToken token;

		private string _003CplayerClassPath_003E5__2;

		private AActor _003CplayerActor_003E5__3;

		private Awaiter<DartsValueResult<UClass>> _003C_003Eu__1;

		private Awaiter<DartsValueResult<USkeletalMesh>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSequencePlayerRepository dartsSequencePlayerRepository = _003C_003E4__this;
			DartsResult result2;
			try
			{
				Awaiter<DartsValueResult<USkeletalMesh>> val;
				Awaiter<DartsValueResult<UClass>> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0211;
					}
					dartsSequencePlayerRepository.Dispose();
					dartsSequencePlayerRepository.Disposed = false;
					_003CplayerClassPath_003E5__2 = ResolvePlayerClassPath();
					val2 = dartsSequencePlayerRepository.LoadPlayerClass(_003CplayerClassPath_003E5__2, timeoutSeconds, token).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<UClass>>, _003CPrepareAsync_003Ed__3>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartsValueResult<UClass> result = val2.GetResult();
				UClass value = result.Value;
				if (!result.Success || value == null || !((UnrealObject)value).IsValid())
				{
					dartsSequencePlayerRepository.Dispose();
					result2 = DartsResult.Fail(result.Code, result.Message);
				}
				else
				{
					UWorld world = Info.Instance.World;
					TSubclassOf<AActor> val3 = TSubclassOf<AActor>.op_Implicit(value);
					FTransformDouble val4 = new FTransformDouble(ref SequenceModel.Instance.HidePos);
					_003CplayerActor_003E5__3 = UKuroActorManager.D_SpawnActor((UObject)(object)world, val3, ref val4, (ESpawnActorCollisionHandlingMethod)1, (AActor)null, (APawn)null, false);
					dartsSequencePlayerRepository.PlayerActor = _003CplayerActor_003E5__3;
					AActor val5 = _003CplayerActor_003E5__3;
					if (val5 == null || !((UnrealObject)val5).IsValid())
					{
						dartsSequencePlayerRepository.Dispose();
						result2 = DartsResult.Fail(EDartsResultCode.ResourceMissing, "Failed to spawn darts sequence player: " + _003CplayerClassPath_003E5__2);
					}
					else
					{
						TSoftObjectPtr<USkeletalMesh> seqMeshRef = SequenceUtils.GetSeqMeshRef(_003CplayerActor_003E5__3);
						if (!(seqMeshRef == (TSoftObjectPtr<USkeletalMesh>)null) && ObjectUtils.SoftObjectReferenceValid<USkeletalMesh>(seqMeshRef))
						{
							string path = ((FSoftObjectPtr)seqMeshRef).ToAssetPathName();
							val = dartsSequencePlayerRepository.LoadPlayerMesh(path, timeoutSeconds, token).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<USkeletalMesh>>, _003CPrepareAsync_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_0211;
						}
						dartsSequencePlayerRepository.Dispose();
						result2 = DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts sequence player mesh reference is invalid: " + _003CplayerClassPath_003E5__2);
					}
				}
				goto end_IL_000e;
				IL_0211:
				DartsValueResult<USkeletalMesh> result3 = val.GetResult();
				USkeletalMesh value2 = result3.Value;
				if (!result3.Success || value2 == null || !((UnrealObject)value2).IsValid())
				{
					dartsSequencePlayerRepository.Dispose();
					result2 = DartsResult.Fail(result3.Code, result3.Message);
				}
				else
				{
					UActorComponent componentByClass = _003CplayerActor_003E5__3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					USkeletalMeshComponent val6 = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
					if (val6 == null || !((UnrealObject)val6).IsValid())
					{
						dartsSequencePlayerRepository.Dispose();
						result2 = DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts sequence player skeletal mesh component is unavailable");
					}
					else
					{
						((USkinnedMeshComponent)val6).SetSkeletalMesh(value2, true);
						MovePlayerToHiddenPosition(_003CplayerActor_003E5__3);
						result2 = DartsResult.Ok();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerClassPath_003E5__2 = null;
				_003CplayerActor_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerClassPath_003E5__2 = null;
			_003CplayerActor_003E5__3 = null;
			_003C_003Et__builder.SetResult(result2);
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

	private readonly List<int> PendingLoadHandles = new List<int>();

	private AActor? PlayerActor;

	private bool Disposed;

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__3))]
	public UniTask<DartsResult> PrepareAsync(float timeoutSeconds, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.timeoutSeconds = timeoutSeconds;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool TryGetPlayerActor(out AActor actor)
	{
		if (!Disposed)
		{
			AActor? playerActor = PlayerActor;
			if (playerActor != null && ((UnrealObject)playerActor).IsValid())
			{
				actor = PlayerActor;
				return true;
			}
		}
		actor = null;
		return false;
	}

	public void Dispose()
	{
		for (int i = 0; i < PendingLoadHandles.Count; i++)
		{
			int num = PendingLoadHandles[i];
			if (num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
		PendingLoadHandles.Clear();
		AActor playerActor = PlayerActor;
		PlayerActor = null;
		if (playerActor != null && ((UnrealObject)playerActor).IsValid())
		{
			MovePlayerToHiddenPosition(playerActor);
			SequenceUtils.ClearSeqCostumeState(playerActor);
			UKuroActorManager.DestroyActor(playerActor);
		}
		Disposed = true;
	}

	[AsyncStateMachine(typeof(_003CLoadPlayerClass_003Ed__6))]
	private UniTask<DartsValueResult<UClass>> LoadPlayerClass(string path, float timeoutSeconds, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPlayerClass_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<UClass>>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.timeoutSeconds = timeoutSeconds;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPlayerClass_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadPlayerMesh_003Ed__7))]
	private UniTask<DartsValueResult<USkeletalMesh>> LoadPlayerMesh(string path, float timeoutSeconds, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPlayerMesh_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<USkeletalMesh>>.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj.timeoutSeconds = timeoutSeconds;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPlayerMesh_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TrackLoadHandle<T>(int loadHandle, bool callbackCalled, DartsPresentationTask<T> task)
	{
		if (!callbackCalled && loadHandle != -1)
		{
			PendingLoadHandles.Add(loadHandle);
		}
		else if (!callbackCalled)
		{
			task.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		}
	}

	private void FinishLoadHandle(int loadHandle, EDartsPresentationCompletionReason reason)
	{
		if (loadHandle != -1)
		{
			PendingLoadHandles.Remove(loadHandle);
			if (reason != EDartsPresentationCompletionReason.Completed)
			{
				ResourceSystem.Instance.CancelAsyncLoad(loadHandle);
			}
		}
	}

	private static string ResolvePlayerClassPath()
	{
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (instance == null || instance.GetPlayerGender() != EPlayerGender.Female)
		{
			return "/Game/Aki/Character/Role/MaleM/Nanzhu/Seq/BP_Nanzhu_Seq_V2.BP_Nanzhu_Seq_V2_C";
		}
		return "/Game/Aki/Character/Role/FemaleM/Nvzhu/Seq/BP_Nvzhu_Seq_V2.BP_Nvzhu_Seq_V2_C";
	}

	private static EDartsResultCode ResolveLoadResultCode(EDartsPresentationCompletionReason reason)
	{
		if (reason != EDartsPresentationCompletionReason.Cancelled)
		{
			return EDartsResultCode.ResourceMissing;
		}
		return EDartsResultCode.Cancelled;
	}

	private static void MovePlayerToHiddenPosition(AActor actor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = new FHitResult();
		actor.D_K2_SetActorLocation(SequenceModel.Instance.HidePos, false, ref val, true);
	}
}
