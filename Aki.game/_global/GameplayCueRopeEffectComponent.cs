using System;
using UnrealEngine;

public class GameplayCueRopeEffectComponent : GameplayCueBase
{
	private URopeEffectComponent? RopeEffectComponent;

	private bool? LastHidden;

	private int LoadGeneration;

	private const string DEFAULT_ROPE_DATA_ASSET_PATH = "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/RopeDA.RopeDA";

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
		URopeEffectComponent? ropeEffectComponent = RopeEffectComponent;
		ARopeEffectSplineActor val = ((ropeEffectComponent != null) ? ropeEffectComponent.GetRopeActor() : null);
		if (val != null)
		{
			bool bHidden = ((AActor)ActorInternal).bHidden;
			if (bHidden != LastHidden)
			{
				LastHidden = bHidden;
				((AActor)val).SetActorHiddenInGame(bHidden);
			}
		}
	}

	protected override void OnCreate()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (ActorInternal == null || ((ACharacter)ActorInternal).Mesh == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "创建切片绳索失败：目标角色无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UActorComponent componentByClass = ((AActor)ActorInternal).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(URopeEffectComponent.StaticClass()));
		URopeEffectComponent val = (URopeEffectComponent)(object)((componentByClass is URopeEffectComponent) ? componentByClass : null);
		if (val != null)
		{
			val.DestroyRope();
			((AActor)ActorInternal).K2_DestroyComponent((UActorComponent)(object)val);
		}
		ABaseCharacter actorInternal = ActorInternal;
		TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(URopeEffectComponent.StaticClass());
		FTransform val3 = new FTransform();
		UActorComponent val4 = ((AActor)actorInternal).AddComponentByClass(val2, false, ref val3, false, default(FName));
		RopeEffectComponent = (URopeEffectComponent?)(object)((val4 is URopeEffectComponent) ? val4 : null);
		if (RopeEffectComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "创建切片绳索失败：AddComponentByClass 返回空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RopeEffectComponent.bAutoFindSkeletalMesh = true;
		IsActive = true;
		LoadGeneration++;
		LoadRopeDataAsset();
	}

	protected override void OnDestroy()
	{
		IsActive = false;
		LoadGeneration++;
		if (RopeEffectComponent != null)
		{
			RopeEffectComponent.DestroyRope();
			RopeEffectComponent.RopeDataAsset = null;
			if (ActorInternal != null)
			{
				((AActor)ActorInternal).K2_DestroyComponent((UActorComponent)(object)RopeEffectComponent);
			}
		}
		RopeEffectComponent = null;
		LastHidden = null;
	}

	public new static bool IsSingleInstance()
	{
		return false;
	}

	private void LoadRopeDataAsset()
	{
		URopeEffectComponent comp = RopeEffectComponent;
		if (comp == null)
		{
			return;
		}
		int generation = LoadGeneration;
		string path = "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/RopeDA.RopeDA";
		ResourceSystem.Instance.LoadAsync<URopeEffectDataAsset>(path, (Action<URopeEffectDataAsset, string>)((URopeEffectDataAsset? dataAsset, string _) =>
		{
			if (generation == LoadGeneration && IsActive)
			{
				if (dataAsset == null || !((UnrealObject)dataAsset).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("CueId", CueConfig.Id);
					buffer[1] = ("BuffId", BuffId);
					buffer[2] = ("Path", path);
					instance.Warn((ELogModule)35, (ELogAuthor)102, "切片绳索 DataAsset 加载无效", (ReadOnlySpan<(string, object)>)buffer);
				}
				else if (((UnrealObject)comp).IsValid() && comp == RopeEffectComponent)
				{
					comp.RopeDataAsset = dataAsset;
					if (!comp.GenerateSlicedRopes())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
						buffer2[0] = ("CueId", CueConfig.Id);
						buffer2[1] = ("BuffId", BuffId);
						buffer2[2] = ("Target", ActorInternal);
						buffer2[3] = ("DA", path);
						instance2.Warn((ELogModule)35, (ELogAuthor)102, "切片绳索生成失败", (ReadOnlySpan<(string, object)>)buffer2);
					}
					else
					{
						ARopeEffectSplineActor ropeActor = comp.GetRopeActor();
						if (ropeActor != null)
						{
							LoadAndApplyNiagaraAsset(ropeActor, generation);
						}
					}
				}
			}
		}), 100, "js_undefined");
	}

	private void LoadAndApplyNiagaraAsset(ARopeEffectSplineActor ropeActor, int generation)
	{
		string niagaraPath = GetPath();
		if (string.IsNullOrEmpty(niagaraPath))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(niagaraPath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			if (generation == LoadGeneration && IsActive)
			{
				if (effectObject != null && ((UnrealObject)effectObject).IsValid())
				{
					ARopeEffectSplineActor val = ropeActor;
					if (val != null && ((UnrealObject)val).IsValid())
					{
						ropeActor.SetRopeNiagaraAsset(effectObject);
						return;
					}
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("CueId", CueConfig.Id);
				buffer[1] = ("BuffId", BuffId);
				buffer[2] = ("Target", ActorInternal);
				buffer[3] = ("Path", niagaraPath);
				instance.Warn((ELogModule)35, (ELogAuthor)102, "挂载 RopeNiagara 失败：资源或 RopeActor 无效", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 100, "js_undefined");
	}
}
