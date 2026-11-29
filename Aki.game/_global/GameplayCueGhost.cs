using System;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class GameplayCueGhost : GameplayCueBase
{
	private int EffectViewHandle;

	private ETimeScaleType EffectTimeScaleType;

	private float SpawnRate = 20f;

	private float GhostLifeTime = 0.25f;

	private bool UseSpawnRate = true;

	private float SpawnInterval = -1f;

	protected override void OnInit()
	{
		int parametersLength = CueConfig.ParametersLength;
		if (parametersLength > 0)
		{
			SpawnRate = float.Parse(CueConfig.Parameters(0));
		}
		if (parametersLength > 1)
		{
			GhostLifeTime = float.Parse(CueConfig.Parameters(1));
		}
		if (parametersLength > 2)
		{
			UseSpawnRate = CueConfig.Parameters(2) == "1";
		}
		if (parametersLength > 3)
		{
			SpawnInterval = float.Parse(CueConfig.Parameters(3));
		}
	}

	protected override void OnCreate()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (IsInstant)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BuffId", BuffId);
			buffer[1] = ("CueId", CueConfig.Id);
			instance.Error((ELogModule)35, (ELogAuthor)68, "瞬间型Buff不支持配置残影特效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Transform val = Transform.Create();
			val.SetLocation((IVector)(object)((AActor)ActorInternal).D_K2_GetActorLocation());
			EffectViewHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(val.ToUeTransform()), GetPath(), "[GameplayCueGhost.OnCreate]", CreateEffectContext(), EEffectType.Fight);
			EffectTimeScaleType = GetEffectTimeScaleType();
			CueComp.AddCueEffectToSet(EffectViewHandle, EffectTimeScaleType, (ECueHideRule)CueConfig.HideRule);
		}
	}

	protected override void OnDestroy()
	{
		if (EffectViewHandle != 0 && EffectSystem.Instance.IsValid(EffectViewHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectViewHandle, "[GameplayCueGhost.OnDestroy]", immediately: false);
			EffectViewHandle = 0;
		}
	}

	private EffectRuntimeGhostEffectContext CreateEffectContext()
	{
		return new EffectRuntimeGhostEffectContext
		{
			SkeletalMeshComp = ((ACharacter)ActorInternal).Mesh,
			EntityId = EntityHandle.Id,
			SpawnRate = SpawnRate,
			UseSpawnRate = UseSpawnRate,
			SpawnInterval = SpawnInterval,
			GhostLifeTime = GhostLifeTime,
			SourceObject = (UObject?)(object)ActorInternal
		};
	}

	private ETimeScaleType GetEffectTimeScaleType()
	{
		if (BuffHandleId > 0)
		{
			WorldEntity? entity = EntityHandle.Entity;
			IActiveBuff activeBuff = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null)?.GetBuffByHandle(BuffHandleId);
			if (activeBuff == null)
			{
				return ETimeScaleType.FollowEntity;
			}
			Entity? instigator = activeBuff.GetInstigator();
			if (((instigator == null) ? ((bool?)null) : instigator.GetComponent<CreatureDataComponent>()?.IsRole()) != true)
			{
				return ETimeScaleType.FollowEntity;
			}
			return ETimeScaleType.ImmuneForeverTimeScale;
		}
		return ETimeScaleType.FollowEntity;
	}
}
