using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BaseAbilityComponent : EntityComponent, IStaticVariableResetter
{
	public const int DEFAULT_SOURCE_SKILL_LEVEL = 1;

	public const int DEFAULT_SOURCE_SKILL_LEVEL_NOT_FOUND = -1;

	private BaseActorComponent? ActorComponent;

	private UBaseAbilitySystemComponent? TsAbilityComponentInternal;

	private BaseTagComponent? TagComponent;

	private static FGameplayEventData? _cachedGameplayEventData;

	private string LastPerformanceTag = "";

	private static bool _isClassInitiated;

	private UAsyncTaskWaitGameplayEvent? GameplayEventTask;

	protected readonly Dictionary<int, HashSet<TGameplayEventCallback>> GameplayEventCallbacks = new Dictionary<int, HashSet<TGameplayEventCallback>>();

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static BaseAbilityComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		TsAbilityComponentInternal = GetAbilitySystemComponent();
		if (!((UnrealObject)TsAbilityComponentInternal).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)20, "技能组件TsAbilityComponentInternal Add失败，AbilityComponent Start失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		((UActorComponent)TsAbilityComponentInternal).SetComponentTickEnabled(false);
		RefreshMeshAnim();
		InitClass();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		GameplayEventTask = CreateGameplayEventTask(GameplayEventCallback);
		EventSystem.Instance.AddWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		return true;
	}

	protected override bool OnEnd()
	{
		if (GameplayEventTask != null)
		{
			GameplayEventTask.EndTask();
		}
		EventSystem.Instance.RemoveWithTarget<Entity, EMorphType, EMorphType>(((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		return true;
	}

	protected override bool OnClear()
	{
		if (TsAbilityComponentInternal != null)
		{
			((UActorComponent)TsAbilityComponentInternal).K2_DestroyComponent((UObject)(object)TsAbilityComponentInternal);
			TsAbilityComponentInternal = null;
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		((UActorComponent)TsAbilityComponentInternal).KuroTickComponentOutside(delta * 0.001f * ActorComponent.Owner.CustomTimeDilation);
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		RefreshMeshAnim();
	}

	protected void RefreshMeshAnim()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		AActor? owner = ActorComponent.Owner;
		ACharacter val = (ACharacter)(object)((owner is ACharacter) ? owner : null);
		if (val != null)
		{
			FName aBP_BASE = CharacterNameDefines.Instance.ABP_BASE;
			if (val.Mesh.GetLinkedAnimGraphInstanceByTag(aBP_BASE) != null)
			{
				TsAbilityComponentInternal.BP_InitAbilityActorInfo(aBP_BASE);
			}
			else
			{
				TsAbilityComponentInternal.BP_InitAbilityActorInfo(FNameUtil.NONE);
			}
		}
	}

	protected virtual UBaseAbilitySystemComponent? GetAbilitySystemComponent()
	{
		return null;
	}

	public void AddPerformanceTag(string tagName)
	{
		LastPerformanceTag = tagName;
		TagComponent.AddTag(GameplayTagUtils.GetTagIdByName(tagName));
	}

	public void ClearLastPerformanceTag()
	{
		if (!string.IsNullOrEmpty(LastPerformanceTag))
		{
			TagComponent.RemoveTag(GameplayTagUtils.GetTagIdByName(LastPerformanceTag));
		}
	}

	public void SendGameplayEventToActor(FGameplayTag eventTag, FGameplayEventData? payload = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UAbilitySystemBlueprintLibrary.SendGameplayEventToActor(ActorComponent.Owner, eventTag, payload ?? _cachedGameplayEventData);
	}

	public bool TryActivateAbilityByClass(UClassStackOnlyPtr inAbilityToActivate, bool bAllowRemoteActivation = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ((UAbilitySystemComponent)TsAbilityComponentInternal).TryActivateAbilityByClass(TSubclassOf<UGameplayAbility>.op_Implicit(inAbilityToActivate), bAllowRemoteActivation);
	}

	public UGameplayAbility? GetCurrentWaitAndPlayedMontageCorrespondingGa()
	{
		return ((UAbilitySystemComponent)TsAbilityComponentInternal).LocalAnimMontageInfo.AnimatingAbility;
	}

	public FGameplayAbilitySpecHandle GetAbility(UClassStackOnlyPtr ability)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UBaseAbilitySystemComponent? tsAbilityComponentInternal = TsAbilityComponentInternal;
		TSubclassOf<UGameplayAbility> val = TSubclassOf<UGameplayAbility>.op_Implicit(ability);
		return tsAbilityComponentInternal.GetAbility(ref val);
	}

	public void ClearAbility(FGameplayAbilitySpecHandle handle)
	{
		TsAbilityComponentInternal.RemoveAbility(ref handle);
	}

	public int GetAbilityScopeLockCount()
	{
		return TsAbilityComponentInternal.GetAbilityScopeLockCount();
	}

	public void InitClass()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		if (!_isClassInitiated)
		{
			_cachedGameplayEventData = new FGameplayEventData();
			_isClassInitiated = true;
		}
	}

	public UAsyncTaskWaitGameplayEvent CreateGameplayEventTask(Action<FGameplayTag, FGameplayEventData> callback)
	{
		UAsyncTaskWaitGameplayEvent val = UAsyncTaskWaitGameplayEvent.ListenForGameplayEvent((UAbilitySystemComponent)(object)TsAbilityComponentInternal);
		val.EventReceived.Add(callback);
		return val;
	}

	private void GameplayEventCallback(FGameplayTag eventTag, FGameplayEventData payload)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GameplayTagExtensions.TagId(eventTag);
		if (num == 0 || !GameplayEventCallbacks.TryGetValue(num, out HashSet<TGameplayEventCallback> value))
		{
			return;
		}
		string nameByTagId = GameplayTagUtils.GetNameByTagId(num);
		foreach (TGameplayEventCallback item in new List<TGameplayEventCallback>(value))
		{
			try
			{
				item(num, payload);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("gameplayEvent", nameByTagId);
				buffer[1] = ("error", ex.Message);
				instance.ErrorWithStack((ELogModule)10, (ELogAuthor)29, "gameplayEvent事件回调执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void AddGameplayEventListener(int tagId, TGameplayEventCallback callback)
	{
		if (callback == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("gameplayEvent", GameplayTagUtils.GetNameByTagId(tagId));
			buffer[1] = ("callbackName", callback?.Method.Name);
			instance.Error((ELogModule)29, (ELogAuthor)29, "回调函数添加失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!GameplayEventCallbacks.TryGetValue(tagId, out HashSet<TGameplayEventCallback> value))
		{
			value = new HashSet<TGameplayEventCallback>();
			GameplayEventCallbacks[tagId] = value;
		}
		if (value.Contains(callback))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("gameplayEvent", GameplayTagUtils.GetNameByTagId(tagId));
			buffer2[1] = ("callbackName", callback.Method.Name);
			instance2.Warn((ELogModule)29, (ELogAuthor)29, "重复添加回调函数", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			value.Add(callback);
		}
	}

	public IGameplayEventTask? AddGameplayEventListenerOnce(int? tagId, TGameplayEventCallback callback)
	{
		if (!tagId.HasValue || callback == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("gameplayEvent", GameplayTagUtils.GetNameByTagId(tagId.GetValueOrDefault()));
			buffer[1] = ("callbackName", callback?.Method.Name);
			instance.Error((ELogModule)29, (ELogAuthor)29, "回调函数添加失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		GameplayEventOnceTask gameplayEventOnceTask = new GameplayEventOnceTask();
		gameplayEventOnceTask.StartTask(tagId.Value, callback, this);
		return gameplayEventOnceTask;
	}

	public void RemoveGameplayEventListener(int tagId, TGameplayEventCallback callback)
	{
		if (GameplayEventCallbacks.TryGetValue(tagId, out HashSet<TGameplayEventCallback> value))
		{
			value.Remove(callback);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_cachedGameplayEventData = null;
		_isClassInitiated = false;
	}

	public static void ResetStaticDefaultValue()
	{
		_cachedGameplayEventData = null;
		_isClassInitiated = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseAbilityComponent baseAbilityComponent = (BaseAbilityComponent)(object)componentTemplate;
		if (baseAbilityComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (baseAbilityComponent.TsAbilityComponentInternal == null)
		{
			TsAbilityComponentInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TsAbilityComponentInternal), "TsAbilityComponentInternal"))
		{
			return false;
		}
		if (baseAbilityComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		LastPerformanceTag = baseAbilityComponent.LastPerformanceTag;
		if (baseAbilityComponent.GameplayEventTask == null)
		{
			GameplayEventTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameplayEventTask), "GameplayEventTask"))
		{
			return false;
		}
		if (baseAbilityComponent.GameplayEventCallbacks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameplayEventCallbacks), "GameplayEventCallbacks"))
		{
			return false;
		}
		return true;
	}
}
