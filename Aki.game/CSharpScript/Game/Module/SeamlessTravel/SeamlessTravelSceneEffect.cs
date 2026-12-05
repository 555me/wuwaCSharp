using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelSceneEffect
{
	private CharacterActorComponent? ActorComp;

	private SeamlessTravelContext? Context;

	private string? EffectDaPath;

	private UEffectModelBase? EffectDaAsset;

	private int? EffectHandle;

	private AActor? EffectActor;

	private bool IsInitInternal;

	private float EffectStartTimeMs;

	private float EffectEndTimeMs;

	public bool IsInit => IsInitInternal;

	public void Init(SeamlessTravelContext config, Action<bool> callback)
	{
		ActorComp = Global.BaseCharacter?.CharacterActorComponent;
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)209, (ELogAuthor)40, "[SeamlessTravelSceneEffect]初始化失败，无效的ActorComp", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			return;
		}
		Context = config;
		if (IsInit)
		{
			callback(obj: true);
			return;
		}
		UKuroRenderingRuntimeBPPluginBPLibrary.StartSceneColorShotBeforeTonemap((EKuroCaptureSceneColorType)0);
		EffectDaPath = Context.SceneEffectDaPath;
		LoadEffectAsset((bool result) =>
		{
			IsInitInternal = true;
			callback(result);
		});
	}

	private void LoadEffectAsset(Action<bool> callback)
	{
		if (string.IsNullOrEmpty(EffectDaPath))
		{
			callback(obj: true);
			return;
		}
		ResourceSystem.Instance.LoadAsync<UEffectModelBase>(EffectDaPath, (Action<UEffectModelBase, string>)((UEffectModelBase? effectDaAsset, string path) =>
		{
			if (effectDaAsset == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", path);
				buffer[1] = ("ActorName", Global.BaseCharacter);
				instance.Error((ELogModule)209, (ELogAuthor)40, "[SeamlessTravelSceneEffect] 加载DA失败", (ReadOnlySpan<(string, object)>)buffer);
				callback(obj: false);
			}
			else
			{
				EffectDaAsset = effectDaAsset;
				float num = Math.Max(Context.EffectExpandTime, EffectDaAsset.StartTime);
				float num2 = Math.Max(Context.EffectCollapseTime, EffectDaAsset.EndTime);
				EffectStartTimeMs = num * 1000f;
				EffectEndTimeMs = num2 * 1000f;
				callback(obj: true);
			}
		}), 100, "SeamlessTravel.SceneEffect");
	}

	public void Tick(float delta)
	{
	}

	public void Destroy()
	{
		if (EffectHandle.HasValue && EffectSystem.Instance.IsValid(EffectHandle.Value))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle.Value, "[SeamlessTravelSceneEffect] DisappearEffect", immediately: true);
		}
		EffectActor = null;
		EffectHandle = null;
		EffectDaAsset = null;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.KuroCaptureSceneColor.Release", (APlayerController)null);
	}

	public void AppearEffect(Action<bool> callback)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (IsInit)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null)
			{
				TsBaseCharacter actor = actorComp.Actor;
				if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
				{
					UEffectModelBase? effectDaAsset = EffectDaAsset;
					if (effectDaAsset == null || !((UnrealObject)effectDaAsset).IsValid())
					{
						callback(obj: false);
						return;
					}
					TTimerAction val2 = default;
					EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComp.ActorTransform), EffectDaPath, "[SeamlessTravelSceneEffect] AppearEffect", new EffectContext(null, (UObject?)(object)ActorComp.Actor), EEffectType.Fight, null, null, (int handle) =>
					{
						//IL_0065: Unknown result type (might be due to invalid IL or missing references)
						//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
						//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
						//IL_00bd: Expected Obj, but got Unknown
						//IL_00c2: Expected Obj, but got Unknown
						AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(handle);
						if (sureEffectActor == null || !((UnrealObject)sureEffectActor).IsValid())
						{
							callback(obj: false);
						}
						else
						{
							UKuroRenderingRuntimeBPPluginBPLibrary.StopSceneColorShotBeforeTonemap((EKuroCaptureSceneColorType)0, 0f);
							CharacterActorComponent? actorComp2 = ActorComp;
							if (actorComp2 != null && ((UnrealObject)actorComp2.Actor).IsValid())
							{
								sureEffectActor.K2_AttachToActor((AActor)(object)ActorComp.Actor, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
							}
							EffectActor = sureEffectActor;
							if (EffectStartTimeMs < 20f)
							{
								callback(obj: true);
							}
							else
							{
								TimerSystemInstance instance = TimerSystem.Instance;
								TTimerAction val = val2;
								if (val == null)
								{
									val2 = (float _) =>
									{
										callback(obj: true);
									};
									TTimerAction val3 = val2;
									val2 = val2;
									val = val3;
								}
								instance.Delay(val, EffectStartTimeMs, (Stat)null, (string)null, true, 1f);
							}
						}
					});
					return;
				}
			}
		}
		callback(obj: false);
	}

	public void DisappearEffect(Action<bool> callback)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		if (!IsInit)
		{
			callback(obj: false);
			return;
		}
		if (!EffectHandle.HasValue || !EffectSystem.Instance.IsValid(EffectHandle.Value))
		{
			EffectActor = null;
			EffectHandle = null;
			callback(obj: true);
			return;
		}
		EffectSystem.Instance.StopEffectById(EffectHandle.Value, "[SeamlessTravelSceneEffect] DisappearEffect", immediately: false);
		EffectActor = null;
		EffectHandle = null;
		if (EffectEndTimeMs < 20f)
		{
			callback(obj: true);
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			callback(obj: true);
		}), EffectEndTimeMs, (Stat)null, (string)null, true, 1f);
	}

	public TArray<AActor> GetSeamlessTravelActors(TArray<AActor> arr)
	{
		if (EffectActor != null)
		{
			arr.Add(EffectActor);
		}
		return arr;
	}
}
