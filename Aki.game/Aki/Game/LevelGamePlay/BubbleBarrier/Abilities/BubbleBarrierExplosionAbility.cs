using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierExplosionAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : BubbleBarrierAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private string ExplosionEffectPath = string.Empty;

	private readonly HashSet<int> ExplosionHandles = new HashSet<int>();

	private readonly TArray<FVector> ExplosionPositions = new TArray<FVector>();

	private readonly TArray<FVector> ExplosionColors = new TArray<FVector>();

	private int ExplosionGeneration;

	private static readonly FName BurstDelayScaleName = new FName("User.BubbleBurstDelayScale");

	public override void OnActivated(Entity entity)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = Component.RuntimeBubbleConfig;
		string text = ((FSoftObjectPtr)runtimeBubbleConfig.ExplosionEffect).ToAssetPathName();
		if (!string.IsNullOrWhiteSpace(text) && runtimeBubbleConfig.ParticlesPerBubble > 0 && runtimeBubbleConfig.PositionsName != FName.NAME_None && runtimeBubbleConfig.ColorsName != FName.NAME_None && runtimeBubbleConfig.SpawnCountName != FName.NAME_None && runtimeBubbleConfig.ParticlesPerBubbleName != FName.NAME_None)
		{
			ExplosionEffectPath = text;
		}
		else if (!string.IsNullOrWhiteSpace(text))
		{
			Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[BubbleExplosion] 粒子数量或 Niagara 参数名配置无效", default(ReadOnlySpan<(string, object)>));
		}
		Component.BubbleEliminated += OnBubbleEliminated;
		Component.EliminationBurstRequested += FlushExplosions;
	}

	private void OnBubbleEliminated(BubbleEliminationRequest request)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (request.RenderHandle >= 0 && !string.IsNullOrEmpty(ExplosionEffectPath))
		{
			FLinearColor debugColor = Component.RuntimeBubbleConfig.GetDebugColor(request.Color);
			ExplosionPositions.Add(new FVector((float)request.Position.X, (float)request.Position.Y, (float)request.Position.Z));
			ExplosionColors.Add(new FVector(debugColor.R, debugColor.G, debugColor.B));
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.BubbleEliminated -= OnBubbleEliminated;
		Component.EliminationBurstRequested -= FlushExplosions;
		DestroyExplosion();
	}

	public override void OnDestroy(Entity entity)
	{
		DestroyExplosion();
		base.OnDestroy(entity);
	}

	private void FlushExplosions(Action onReady)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		if (ExplosionPositions.Count == 0)
		{
			onReady();
			return;
		}
		USceneComponent rootComp = Component.RuntimeRootComponent;
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = Component.RuntimeBubbleConfig;
		USceneComponent val = rootComp;
		if (val == null || !((UnrealObject)val).IsValid() || runtimeBubbleConfig == null || runtimeBubbleConfig.ParticlesPerBubble <= 0 || string.IsNullOrEmpty(ExplosionEffectPath))
		{
			((TArrayBase)ExplosionPositions).Clear();
			((TArrayBase)ExplosionColors).Clear();
			onReady();
			return;
		}
		TArray<FVector> val2 = new TArray<FVector>();
		TArray<FVector> val3 = new TArray<FVector>();
		TArrayExtensions.CopyAssign<FVector>(val2, ExplosionPositions);
		TArrayExtensions.CopyAssign<FVector>(val3, ExplosionColors);
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 2;
		List<(FName, TArray<FVector>)> list = new List<(FName, TArray<FVector>)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FName, TArray<FVector>)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (runtimeBubbleConfig.PositionsName, val2);
		num2++;
		span[num2] = (runtimeBubbleConfig.ColorsName, val3);
		effectParameterNiagara.UserParameterArrayVector = list;
		EffectParameterNiagara parameters = effectParameterNiagara;
		int particlesPerBubble = runtimeBubbleConfig.ParticlesPerBubble;
		FName particlesPerBubbleName = runtimeBubbleConfig.ParticlesPerBubbleName;
		FName spawnCountName = runtimeBubbleConfig.SpawnCountName;
		int spawnCount = val2.Count * particlesPerBubble;
		int generation = ExplosionGeneration;
		string effectPath = ExplosionEffectPath;
		EffectSystem effectSystem = EffectSystem.Instance;
		bool completed = false;
		int num3 = effectSystem.SpawnUnloopedEffect((UObject?)(object)rootComp, new Nullable(rootComp.D_K2_GetComponentToWorld()), effectPath, "BubbleBarrier.Explosion.Spawn", new EffectContext(null, (UObject?)(object)rootComp), EEffectType.Scene, null, (ELoadEffectResult result, int id) =>
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			if (result != ELoadEffectResult.Success)
			{
				if (generation == ExplosionGeneration)
				{
					ExplosionHandles.Remove(id);
					CompleteOnce();
					if (result == ELoadEffectResult.Fail)
					{
						Log.Instance.Warn((ELogModule)109, (ELogAuthor)73, "[BubbleExplosion] 特效创建失败", new ReadOnlySpan<(string, object)>(("path", (object)effectPath)));
					}
				}
			}
			else if (generation != ExplosionGeneration || !((UnrealObject)rootComp).IsValid())
			{
				effectSystem.StopEffectById(id, "BubbleBarrier.Explosion.Stale", immediately: true);
			}
			else
			{
				effectSystem.SetEffectParameterNiagara(id, parameters);
				OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = effectSystem.GetNiagaraComponent(id);
				niagaraComponent.SetIntParameter(in particlesPerBubbleName, particlesPerBubble);
				niagaraComponent.SetIntParameter(in spawnCountName, spawnCount);
				niagaraComponent.SetFloatParameter(in BurstDelayScaleName, 0f);
			}
		}, (int id) =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			if (generation != ExplosionGeneration || !((UnrealObject)rootComp).IsValid())
			{
				effectSystem.StopEffectById(id, "BubbleBarrier.Explosion.Stale", immediately: true);
			}
			else
			{
				effectSystem.GetEffectActor(id).K2_AttachToComponent(rootComp, FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				effectSystem.SetEffectParameterNiagara(id, parameters);
				OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = effectSystem.GetNiagaraComponent(id);
				niagaraComponent.SetIntParameter(in particlesPerBubbleName, particlesPerBubble);
				niagaraComponent.SetIntParameter(in spawnCountName, spawnCount);
				niagaraComponent.SetFloatParameter(in BurstDelayScaleName, 0f);
				CompleteOnce();
			}
		}, prepare: false, forceCreateActor: true);
		if (effectSystem.IsValid(num3))
		{
			ExplosionHandles.Add(num3);
			effectSystem.AddFinishCallback(num3, OnExplosionFinished);
		}
		else
		{
			CompleteOnce();
		}
		((TArrayBase)ExplosionPositions).Clear();
		((TArrayBase)ExplosionColors).Clear();
		void CompleteOnce()
		{
			if (!completed && generation == ExplosionGeneration && ((UnrealObject)rootComp).IsValid())
			{
				completed = true;
				onReady();
			}
		}
	}

	private void DestroyExplosion()
	{
		ExplosionGeneration++;
		ExplosionEffectPath = string.Empty;
		((TArrayBase)ExplosionPositions).Clear();
		((TArrayBase)ExplosionColors).Clear();
		int[] array = NoLinq.ToArray<int>((IEnumerable<int>)ExplosionHandles);
		ExplosionHandles.Clear();
		int[] array2 = array;
		foreach (int num in array2)
		{
			EffectSystem.Instance.RemoveFinishCallback(num, OnExplosionFinished);
			EffectSystem.Instance.StopEffectById(num, "BubbleBarrier.Explosion.Destroy", immediately: true);
		}
	}

	private void OnExplosionFinished(int handle)
	{
		ExplosionHandles.Remove(handle);
	}

	static BubbleBarrierExplosionAbility()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
