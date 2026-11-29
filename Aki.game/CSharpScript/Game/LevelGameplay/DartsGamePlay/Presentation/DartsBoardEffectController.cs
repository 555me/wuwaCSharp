using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public class DartsBoardEffectController
{
	private enum EDartsBoardTransientEffect
	{
		None,
		Hit,
		Refresh
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		public UniTaskCompletionSource<bool> completionSource;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForRefreshCompleted_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsBoardEffectController _003C_003E4__this;

		public DartsCancellationToken token;

		private _003C_003Ec__DisplayClass56_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsBoardEffectController dartsBoardEffectController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass56_0();
				_003C_003E8__1.completionSource = dartsBoardEffectController.RefreshCompletionSource;
				if (_003C_003E8__1.completionSource == null)
				{
					result = true;
				}
				else
				{
					if (!token.IsCancelled)
					{
						token.AddListener(onCancelled);
						val = _003C_003E8__1.completionSource.Task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitForRefreshCompleted_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_00d6;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00d6:
				bool result2 = val.GetResult();
				token.RemoveListener(onCancelled);
				result = result2 && !token.IsCancelled;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			void onCancelled()
			{
				((_003C_003Ec__DisplayClass56_0)(object)this).completionSource.TrySetResult(false);
			}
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

	private const string DARTBOARD_ACTOR_KEY = "DartboardActor";

	private const string SINGLE_HIT_AUDIO_EVENT = "play_ui_dart40_1x";

	private const string DOUBLE_HIT_AUDIO_EVENT = "play_ui_dart40_2x";

	private const string TRIPLE_HIT_AUDIO_EVENT = "play_ui_dart40_3x";

	private const string OUTER_BULL_HIT_AUDIO_EVENT = "play_ui_dart40_outer";

	private const string INNER_BULL_HIT_AUDIO_EVENT = "play_ui_dart40_inner";

	private const string REFRESH_AUDIO_EVENT = "play_ui_dart40_refresh";

	private const int DARTBOARD_MATERIAL_INDEX = 2;

	private const float EFFECT_PROGRESS_START = 0f;

	private const float EFFECT_PROGRESS_END = 1f;

	private const float MATERIAL_UV_CENTER = 0.5f;

	private const int FORBIDDEN_HIT_LOCATION_0_INDEX = 0;

	private const int FORBIDDEN_HIT_LOCATION_1_INDEX = 1;

	private const int FORBIDDEN_HIT_LOCATION_2_INDEX = 2;

	private const int MAX_FORBIDDEN_HIT_LOCATION_COUNT = 3;

	private static readonly FName HitProgressParameter = new FName("HitProgress");

	private static readonly FName HitXParameter = new FName("HitX");

	private static readonly FName HitYParameter = new FName("HitY");

	private static readonly FName PlayerRemainingScoreParameter = new FName("PlayerRemainingScore");

	private static readonly FName RefreshProgressParameter = new FName("RefreshProgress");

	private static readonly FName OneShotEnabledParameter = new FName("OneShotEnabled");

	private static readonly FName RefreshEnabledParameter = new FName("RefreshEnabled");

	private static readonly FName ForbiddenHitEnabled0Parameter = new FName("AIHitEnabled0");

	private static readonly FName ForbiddenHitEnabled1Parameter = new FName("AIHitEnabled1");

	private static readonly FName ForbiddenHitEnabled2Parameter = new FName("AIHitEnabled2");

	private static readonly FName ForbiddenHit0XParameter = new FName("AI0HitX");

	private static readonly FName ForbiddenHit0YParameter = new FName("AI0HitY");

	private static readonly FName ForbiddenHit1XParameter = new FName("AI1HitX");

	private static readonly FName ForbiddenHit1YParameter = new FName("AI1HitY");

	private static readonly FName ForbiddenHit2XParameter = new FName("AI2HitX");

	private static readonly FName ForbiddenHit2YParameter = new FName("AI2HitY");

	private UMeshComponent? BoardMeshComponent;

	private UMaterialInterface? OriginalMaterial;

	private UMaterialInstanceDynamic? DynamicMaterial;

	private EDartsBoardTransientEffect ActiveEffect;

	private float EffectElapsedSeconds;

	private float EffectDurationSeconds;

	private float HitDurationSeconds;

	private float RefreshDurationSeconds;

	private float LogicalBoardRadiusMm;

	private int RemainingScore;

	private bool OneShotEnabled;

	private bool RefreshQueued;

	private UniTaskCompletionSource<bool>? RefreshCompletionSource;

	private DartsVector2 ForbiddenHit0MaterialUv;

	private DartsVector2 ForbiddenHit1MaterialUv;

	private DartsVector2 ForbiddenHit2MaterialUv;

	private int ForbiddenHitLocationCount;

	public bool Initialize(int machineEntityId, float logicalBoardRadiusMm, float hitDurationSeconds, float refreshDurationSeconds)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		ClearAll();
		if (logicalBoardRadiusMm <= 0f)
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBoardEffectController] Logical board radius must be positive", new ReadOnlySpan<(string, object)>(("logicalBoardRadiusMm", (object)logicalBoardRadiusMm)));
			return false;
		}
		LogicalBoardRadiusMm = logicalBoardRadiusMm;
		HitDurationSeconds = Math.Max(0f, hitDurationSeconds);
		RefreshDurationSeconds = Math.Max(0f, refreshDurationSeconds);
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(machineEntityId)?.Entity;
		AActor val = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null)?.GetActorInSceneInteraction("DartboardActor");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("machineEntityId", machineEntityId);
			buffer[1] = ("actorKey", "DartboardActor");
			instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBoardEffectController] Dartboard actor is unavailable", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UMeshComponent.StaticClass()));
		BoardMeshComponent = (UMeshComponent?)(object)((componentByClass is UMeshComponent) ? componentByClass : null);
		UMeshComponent? boardMeshComponent = BoardMeshComponent;
		if (boardMeshComponent == null || !((UnrealObject)boardMeshComponent).IsValid())
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBoardEffectController] Dartboard mesh or material slot is unavailable", new ReadOnlySpan<(string, object)>(("materialIndex", (object)2)));
			ClearAll();
			return false;
		}
		OriginalMaterial = ((UPrimitiveComponent)BoardMeshComponent).GetMaterial(2);
		UMaterialInterface? originalMaterial = OriginalMaterial;
		if (originalMaterial == null || !((UnrealObject)originalMaterial).IsValid())
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBoardEffectController] Dartboard source material is unavailable", new ReadOnlySpan<(string, object)>(("materialIndex", (object)2)));
			ClearAll();
			return false;
		}
		DynamicMaterial = ((UPrimitiveComponent)BoardMeshComponent).CreateDynamicMaterialInstance(2, (UMaterialInterface)null, default(FName));
		UMaterialInstanceDynamic? dynamicMaterial = DynamicMaterial;
		if (dynamicMaterial == null || !((UnrealObject)dynamicMaterial).IsValid())
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsBoardEffectController] Failed to create dartboard MID", new ReadOnlySpan<(string, object)>(("materialIndex", (object)2)));
			ClearAll();
			return false;
		}
		ResetMaterialParameters();
		return true;
	}

	public void Tick(float deltaSeconds)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial == null)
		{
			CompleteRefreshWaiter();
			ActiveEffect = EDartsBoardTransientEffect.None;
			RefreshQueued = false;
		}
		else
		{
			if (ActiveEffect == EDartsBoardTransientEffect.None)
			{
				return;
			}
			EffectElapsedSeconds += Math.Max(0f, deltaSeconds);
			float num = ((EffectDurationSeconds > 0f) ? Math.Clamp(EffectElapsedSeconds / EffectDurationSeconds, 0f, 1f) : 1f);
			if (ActiveEffect == EDartsBoardTransientEffect.Hit)
			{
				validMaterial.SetScalarParameterValue(HitProgressParameter, num);
				if (num >= 1f)
				{
					if (RefreshQueued)
					{
						StartRefresh();
					}
					else
					{
						FinishTransientEffect();
					}
				}
			}
			else
			{
				validMaterial.SetScalarParameterValue(RefreshProgressParameter, num);
				if (num >= 1f)
				{
					validMaterial.SetScalarParameterValue(RefreshEnabledParameter, 0f);
					validMaterial.SetScalarParameterValue(RefreshProgressParameter, 0f);
					FinishTransientEffect();
				}
			}
		}
	}

	public static bool ShouldPlayHitFeedback(DartsThrowRecord record)
	{
		if (record.AppliedScore > 0 && record.Result != EDartsThrowResult.Bust)
		{
			return !record.ScoreBlockedByRegion;
		}
		return false;
	}

	public void PlayHitFeedback(DartsThrowRecord record)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldPlayHitFeedback(record))
		{
			UMaterialInstanceDynamic validMaterial = GetValidMaterial();
			if (validMaterial != null)
			{
				DartsVector2 dartsVector = DartsBoardMappingUtil.BoardLocalToMaterialUv(record.BoardLocal, LogicalBoardRadiusMm);
				DisablePersistentSwitches(validMaterial);
				validMaterial.SetScalarParameterValue(RefreshEnabledParameter, 0f);
				validMaterial.SetScalarParameterValue(HitXParameter, dartsVector.X);
				validMaterial.SetScalarParameterValue(HitYParameter, dartsVector.Y);
				validMaterial.SetScalarParameterValue(HitProgressParameter, 0f);
				ActiveEffect = EDartsBoardTransientEffect.Hit;
				EffectElapsedSeconds = 0f;
				EffectDurationSeconds = HitDurationSeconds;
				RefreshQueued = false;
				PlayHitAudio(record.Region);
			}
		}
	}

	public void SetRemainingScore(int remainingScore, bool oneShotEnabled, bool playRefresh)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Max(0, remainingScore);
		bool oneShotEnabled2 = oneShotEnabled && num > 0;
		RemainingScore = num;
		OneShotEnabled = oneShotEnabled2;
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			validMaterial.SetScalarParameterValue(PlayerRemainingScoreParameter, (float)RemainingScore);
			if (playRefresh)
			{
				QueueOrStartRefresh();
			}
			else if (ActiveEffect == EDartsBoardTransientEffect.None)
			{
				ApplyPersistentSwitches(validMaterial);
			}
		}
	}

	public void ApplyForbidHitRegionNextPlayerTurn(IReadOnlyList<DartsBoardLocal>? locations)
	{
		ForbiddenHitLocationCount = Math.Min(locations?.Count ?? 0, 3);
		if (ForbiddenHitLocationCount > 0)
		{
			ForbiddenHit0MaterialUv = DartsBoardMappingUtil.BoardLocalToMaterialUv(locations[0], LogicalBoardRadiusMm);
		}
		if (ForbiddenHitLocationCount > 1)
		{
			ForbiddenHit1MaterialUv = DartsBoardMappingUtil.BoardLocalToMaterialUv(locations[1], LogicalBoardRadiusMm);
		}
		if (ForbiddenHitLocationCount > 2)
		{
			ForbiddenHit2MaterialUv = DartsBoardMappingUtil.BoardLocalToMaterialUv(locations[2], LogicalBoardRadiusMm);
		}
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			ApplyForbiddenHitLocations(validMaterial);
			if (ActiveEffect == EDartsBoardTransientEffect.None)
			{
				ApplyPersistentSwitches(validMaterial);
			}
		}
	}

	public void ClearForbiddenHitLocations(bool playRefresh = true)
	{
		ForbiddenHitLocationCount = 0;
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			ApplyForbiddenHitLocations(validMaterial);
			if (playRefresh)
			{
				QueueOrStartRefresh();
			}
			else if (ActiveEffect == EDartsBoardTransientEffect.None)
			{
				ApplyPersistentSwitches(validMaterial);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForRefreshCompleted_003Ed__56))]
	public UniTask<bool> WaitForRefreshCompleted(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForRefreshCompleted_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForRefreshCompleted_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearAll()
	{
		if (GetValidMaterial() != null)
		{
			ResetMaterialParameters();
		}
		UMeshComponent? boardMeshComponent = BoardMeshComponent;
		if (boardMeshComponent != null && ((UnrealObject)boardMeshComponent).IsValid())
		{
			UMaterialInterface? originalMaterial = OriginalMaterial;
			if (originalMaterial != null && ((UnrealObject)originalMaterial).IsValid())
			{
				((UPrimitiveComponent)BoardMeshComponent).SetMaterial(2, OriginalMaterial);
			}
		}
		ActiveEffect = EDartsBoardTransientEffect.None;
		EffectElapsedSeconds = 0f;
		EffectDurationSeconds = 0f;
		HitDurationSeconds = 0f;
		RefreshDurationSeconds = 0f;
		LogicalBoardRadiusMm = 0f;
		RemainingScore = 0;
		OneShotEnabled = false;
		RefreshQueued = false;
		RefreshCompletionSource?.TrySetResult(false);
		RefreshCompletionSource = null;
		ForbiddenHitLocationCount = 0;
		DynamicMaterial = null;
		OriginalMaterial = null;
		BoardMeshComponent = null;
	}

	private void QueueOrStartRefresh()
	{
		if (GetValidMaterial() != null)
		{
			if (RefreshCompletionSource == null)
			{
				RefreshCompletionSource = new UniTaskCompletionSource<bool>();
			}
			if (ActiveEffect == EDartsBoardTransientEffect.Hit)
			{
				RefreshQueued = true;
			}
			else
			{
				StartRefresh();
			}
		}
	}

	private void StartRefresh()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			DisablePersistentSwitches(validMaterial);
			validMaterial.SetScalarParameterValue(RefreshEnabledParameter, 1f);
			validMaterial.SetScalarParameterValue(RefreshProgressParameter, 0f);
			ActiveEffect = EDartsBoardTransientEffect.Refresh;
			EffectElapsedSeconds = 0f;
			EffectDurationSeconds = RefreshDurationSeconds;
			RefreshQueued = false;
			AudioSystem.Instance.PostEvent("play_ui_dart40_refresh");
		}
	}

	private static void PlayHitAudio(EDartsRegion region)
	{
		string text = region switch
		{
			EDartsRegion.Single => "play_ui_dart40_1x", 
			EDartsRegion.Double => "play_ui_dart40_2x", 
			EDartsRegion.Triple => "play_ui_dart40_3x", 
			EDartsRegion.OuterBull => "play_ui_dart40_outer", 
			EDartsRegion.InnerBull => "play_ui_dart40_inner", 
			_ => null, 
		};
		if (text != null)
		{
			AudioSystem.Instance.PostEvent(text);
		}
	}

	private void FinishTransientEffect()
	{
		EDartsBoardTransientEffect activeEffect = ActiveEffect;
		ActiveEffect = EDartsBoardTransientEffect.None;
		EffectElapsedSeconds = 0f;
		EffectDurationSeconds = 0f;
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			ApplyPersistentSwitches(validMaterial);
		}
		if (activeEffect == EDartsBoardTransientEffect.Refresh)
		{
			CompleteRefreshWaiter();
		}
	}

	private void CompleteRefreshWaiter()
	{
		RefreshCompletionSource?.TrySetResult(true);
		RefreshCompletionSource = null;
	}

	private void ResetMaterialParameters()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInstanceDynamic validMaterial = GetValidMaterial();
		if (validMaterial != null)
		{
			validMaterial.SetScalarParameterValue(HitProgressParameter, 1f);
			validMaterial.SetScalarParameterValue(HitXParameter, 0.5f);
			validMaterial.SetScalarParameterValue(HitYParameter, 0.5f);
			validMaterial.SetScalarParameterValue(PlayerRemainingScoreParameter, 0f);
			validMaterial.SetScalarParameterValue(RefreshProgressParameter, 0f);
			validMaterial.SetScalarParameterValue(RefreshEnabledParameter, 0f);
			ApplyForbiddenHitLocations(validMaterial);
			DisablePersistentSwitches(validMaterial);
		}
	}

	private void ApplyPersistentSwitches(UMaterialInstanceDynamic material)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		material.SetScalarParameterValue(OneShotEnabledParameter, OneShotEnabled ? 1f : 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled0Parameter, (ForbiddenHitLocationCount > 0) ? 1f : 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled1Parameter, (ForbiddenHitLocationCount > 1) ? 1f : 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled2Parameter, (ForbiddenHitLocationCount > 2) ? 1f : 0f);
	}

	private static void DisablePersistentSwitches(UMaterialInstanceDynamic material)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		material.SetScalarParameterValue(OneShotEnabledParameter, 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled0Parameter, 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled1Parameter, 0f);
		material.SetScalarParameterValue(ForbiddenHitEnabled2Parameter, 0f);
	}

	private void ApplyForbiddenHitLocations(UMaterialInstanceDynamic material)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		DartsVector2 dartsVector = new DartsVector2(0.5f, 0.5f);
		DartsVector2 dartsVector2 = ((ForbiddenHitLocationCount > 0) ? ForbiddenHit0MaterialUv : dartsVector);
		DartsVector2 dartsVector3 = ((ForbiddenHitLocationCount > 1) ? ForbiddenHit1MaterialUv : dartsVector);
		DartsVector2 dartsVector4 = ((ForbiddenHitLocationCount > 2) ? ForbiddenHit2MaterialUv : dartsVector);
		material.SetScalarParameterValue(ForbiddenHit0XParameter, dartsVector2.X);
		material.SetScalarParameterValue(ForbiddenHit0YParameter, dartsVector2.Y);
		material.SetScalarParameterValue(ForbiddenHit1XParameter, dartsVector3.X);
		material.SetScalarParameterValue(ForbiddenHit1YParameter, dartsVector3.Y);
		material.SetScalarParameterValue(ForbiddenHit2XParameter, dartsVector4.X);
		material.SetScalarParameterValue(ForbiddenHit2YParameter, dartsVector4.Y);
	}

	private UMaterialInstanceDynamic? GetValidMaterial()
	{
		UMaterialInstanceDynamic? dynamicMaterial = DynamicMaterial;
		if (dynamicMaterial == null || !((UnrealObject)dynamicMaterial).IsValid())
		{
			return null;
		}
		return DynamicMaterial;
	}

	static DartsBoardEffectController()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
	}
}
