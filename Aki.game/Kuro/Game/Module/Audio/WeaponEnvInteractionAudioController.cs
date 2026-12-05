using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace Kuro.Game.Module.Audio;

public class WeaponEnvInteractionAudioController : ControllerBase
{
	private const float DEFAULT_PLAY_AUDIO_CD = 0.3f;

	private const float PLAY_AUDIO_THRESHOLD = 0.9f;

	private bool Enabled;

	private UKuroInteractionEffectSystem InteractionEffectSystem;

	private double LastPlayAudioTime;

	private float PlayAudioCd;

	private float PlayAudioThreshold;

	private readonly Dictionary<int, UKuroEnviInteractionComponent> ComponentCache = new Dictionary<int, UKuroEnviInteractionComponent>();

	private static WeaponEnvInteractionAudioController? _Instance;

	private static bool IsWindows
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			return (int)Info.Instance.PlatformType == 3;
		}
	}

	public static WeaponEnvInteractionAudioController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			return true;
		}
		if (!IsWindows)
		{
			return true;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroInteractionEffectSystem.StaticClass()));
		InteractionEffectSystem = (UKuroInteractionEffectSystem)(object)((subsystem is UKuroInteractionEffectSystem) ? subsystem : null);
		if (InteractionEffectSystem == null)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "武器交互场景时: 获取 InteractionEffectSystem 失败", default(ReadOnlySpan<(string, object)>));
		}
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("GrassCutAudioCd", true);
		GlobalConfigFromCsv value;
		if (config.HasValue)
		{
			value = config.Value;
			if (float.TryParse(value.Value, out var result))
			{
				PlayAudioCd = result / 1000f;
				goto IL_009f;
			}
		}
		PlayAudioCd = 0.3f;
		goto IL_009f;
		IL_009f:
		Nullable config2 = ConfigGlobalConfigFromCsvByName.GetConfig("GrassCutAudioThreshold", true);
		if (config2.HasValue)
		{
			value = config2.Value;
			if (float.TryParse(value.Value, out var result2))
			{
				PlayAudioThreshold = result2;
				goto IL_00e1;
			}
		}
		PlayAudioThreshold = 0.9f;
		goto IL_00e1;
		IL_00e1:
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!IsWindows)
		{
			return true;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroInteractionEffectSystem.StaticClass()));
		InteractionEffectSystem = (UKuroInteractionEffectSystem)(object)((subsystem is UKuroInteractionEffectSystem) ? subsystem : null);
		if (InteractionEffectSystem == null)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "武器交互场景时: 获取 InteractionEffectSystem 失败", default(ReadOnlySpan<(string, object)>));
		}
		ClearComponentCache();
		return true;
	}

	protected override bool OnClear()
	{
		if (!IsWindows)
		{
			return true;
		}
		InteractionEffectSystem = null;
		ClearComponentCache();
		return true;
	}

	private UKuroEnviInteractionComponent GetOrCacheEnviInteractionComponent()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "获取交互组件失败: 当前实体不存在", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		int entityId = ((ObjectBase)worldEntity).Id;
		if (ComponentCache.TryGetValue(entityId, out UKuroEnviInteractionComponent value))
		{
			if (value != null && ((UnrealObject)value).IsValid())
			{
				return value;
			}
			ComponentCache.Remove(entityId);
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		if (component?.Owner == null || !((UnrealObject)component.Owner).IsValid())
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "获取交互组件失败: 实体不包含 ActorComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId.ToString())));
			return null;
		}
		UActorComponent componentByClass = component.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
		UKuroEnviInteractionComponent val = (UKuroEnviInteractionComponent)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "获取交互组件失败: 实体不包含 KuroEnviInteractionComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId.ToString())));
			return null;
		}
		ComponentCache[entityId] = val;
		EventSystem.Instance.AddWithTarget((object)worldEntity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(EntityRemoveHandler));
		return val;
		void EntityRemoveHandler(ERemoveEntityType removeType, EntityHandle handle)
		{
			if (handle.Id == entityId)
			{
				ComponentCache.Remove(entityId);
			}
		}
	}

	private void ClearComponentCache()
	{
		if (ComponentCache.Count > 0)
		{
			ComponentCache.Clear();
		}
	}

	public void OnWeaponInteraction(FVector originPoint, float timeInterval)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		if (Time.Instance.PlayerTime - LastPlayAudioTime < (double)PlayAudioCd)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("timeInterval", (Time.Instance.PlayerTime - LastPlayAudioTime).ToString("F2"));
			instance.Info((ELogModule)34, (ELogAuthor)32, "武器交互场景时: 播放音频时间间隔不足", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		if (InteractionEffectSystem == null || !((UnrealObject)InteractionEffectSystem).IsValid())
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)32, "武器交互场景时: InteractionEffectSystem 无效", default(ReadOnlySpan<(string, object)>));
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroInteractionEffectSystem.StaticClass()));
			InteractionEffectSystem = (UKuroInteractionEffectSystem)(object)((subsystem is UKuroInteractionEffectSystem) ? subsystem : null);
		}
		if (!(InteractionEffectSystem.GrassCutReadBack > PlayAudioThreshold))
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("RtValue", InteractionEffectSystem.GrassCutReadBack.ToString("F2"));
			instance2.Info((ELogModule)34, (ELogAuthor)32, "武器交互场景时: 不满足播放音频条件", new ReadOnlySpan<(string, object)>(in reference2));
			return;
		}
		UKuroEnviInteractionComponent orCacheEnviInteractionComponent = GetOrCacheEnviInteractionComponent();
		string text = null;
		foreach (InteractionItemInfo item in InteractionItemInfos.Items)
		{
			if (item.Foliages != null && item.Foliages.Count > 0)
			{
				TArray<string> val = new TArray<string>();
				foreach (string foliage in item.Foliages)
				{
					val.Add(foliage);
				}
				TArray<int> val2 = InteractionEffectSystem.SearchInteractionFoliageArray(val);
				float num = 0f;
				for (int i = 0; i < val2.Count; i++)
				{
					num += (float)val2[i];
				}
				if (num > 0f)
				{
					text = item.AudioKey;
					break;
				}
			}
			if (item.StaticMeshes == null || item.StaticMeshes.Count <= 0)
			{
				continue;
			}
			Nullable val3 = ((orCacheEnviInteractionComponent != null) ? new Nullable(orCacheEnviInteractionComponent.GetEnviInteractionData().HitBushActor) : ((Nullable)null));
			UActorComponent obj = (val3.HasValue ? val3.GetValueOrDefault().Get().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass())) : null);
			UStaticMeshComponent val4 = (UStaticMeshComponent)(object)((obj is UStaticMeshComponent) ? obj : null);
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)val4.StaticMesh);
				Log.Instance.Info((ELogModule)34, (ELogAuthor)32, "武器交互场景时", new ReadOnlySpan<(string, object)>(("pathName", (object)pathName)));
				if (item.StaticMeshes.Contains(pathName))
				{
					text = item.AudioKey;
					break;
				}
			}
		}
		Log instance3 = Log.Instance;
		(string, object) reference3 = ("GrassCutReadBack", InteractionEffectSystem.GrassCutReadBack.ToString("F2"));
		instance3.Info((ELogModule)34, (ELogAuthor)32, "武器交互场景时", new ReadOnlySpan<(string, object)>(in reference3));
		if (!string.IsNullOrEmpty(text))
		{
			LastPlayAudioTime = Time.Instance.PlayerTime;
			AudioSystem instance4 = AudioSystem.Instance;
			string text2 = text;
			FVectorDouble val5 = FVectorDouble.op_Implicit(ref originPoint);
			instance4.PostEvent(text2, (Nullable)new FTransformDouble(ref val5), (Nullable)null);
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("originPoint", ((object)originPoint/*cast due to constrained. prefix*/).ToString());
			buffer[1] = ("audioKey", text);
			instance5.Info((ELogModule)34, (ELogAuthor)32, "武器交互场景时: 播放割草音频", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public bool IsEnabled()
	{
		return Enabled;
	}

	public void SetEnabled(bool enabled)
	{
		if (Enabled != enabled)
		{
			Enabled = enabled;
			if (enabled)
			{
				((ControllerBase)this).OnInit();
			}
			else
			{
				((ControllerBase)this).OnClear();
			}
		}
	}

	public static WeaponEnvInteractionAudioController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WeaponEnvInteractionAudioController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponEnvInteractionAudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
