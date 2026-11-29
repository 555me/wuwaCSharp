using System;
using System.Collections.Generic;
using UnrealEngine;

public class BaseTagComponent : EntityComponent, IStaticVariableResetter
{
	public delegate void TTagSwitchedCallback(int tagId, bool tagExist);

	public delegate void TTagChangedCallback(int count, int tagId, int exactTagId, int oldCount);

	protected readonly Dictionary<int, HashSet<TTagSwitchedCallback>> TagSwitchedCallbacks = new Dictionary<int, HashSet<TTagSwitchedCallback>>();

	protected readonly Dictionary<int, HashSet<TTagChangedCallback>> TagChangedCallbacks = new Dictionary<int, HashSet<TTagChangedCallback>>();

	public TagContainer TagContainer = new TagContainer();

	private static Dictionary<int, Stat> TagChangedStats;

	private readonly Dictionary<int, Dictionary<TTagChangedCallback, TTagChangedCallback>> WrappedTagChangedListenerMap = new Dictionary<int, Dictionary<TTagChangedCallback, TTagChangedCallback>>();

	[StaticVariableRuleIgnore]
	private static readonly Stat OnAnyTagChangedStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat OnAnyTagChangedCallbacksStat;

	[StaticVariableRuleIgnore]
	private static readonly Stat OnAnyTagChangedOnGlobalGameplayTagChanged;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static BaseTagComponent()
	{
		OnAnyTagChangedStat = Stat.Create("BaseTagComponent.OnAnyTagChanged", "", "");
		OnAnyTagChangedCallbacksStat = Stat.Create("BaseTagComponent.OnAnyTagChanged.Callbacks", "", "");
		OnAnyTagChangedOnGlobalGameplayTagChanged = Stat.Create("BaseTagComponent.OnAnyTagChanged.OnGlobalGameplayTagChanged", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnInit()
	{
		TagContainer.AddAnyTagListener(OnAnyTagChanged);
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		UBaseAbilitySystemComponent val = null;
		if (component != null && component.IsVehicle())
		{
			VehicleActorComponent component2 = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
			object obj;
			if (component2 == null)
			{
				obj = null;
			}
			else
			{
				TsBaseVehicle actor = component2.Actor;
				obj = ((actor != null) ? ((ABaseCharacter)actor).AbilitySystemComponent : null);
			}
			val = (UBaseAbilitySystemComponent)obj;
		}
		else
		{
			CharacterActorComponent component3 = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
			object obj2;
			if (component3 == null)
			{
				obj2 = null;
			}
			else
			{
				TsBaseCharacter actor2 = component3.Actor;
				obj2 = ((actor2 != null) ? ((ABaseCharacter)actor2).AbilitySystemComponent : null);
			}
			val = (UBaseAbilitySystemComponent)obj2;
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			TagContainer.BindTsTagContainer(val);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		TagContainer.Clear();
		return true;
	}

	protected void Emit(int tagId, IEnumerable<TTagSwitchedCallback>? callbacks, int argsTagId, bool argstagExist)
	{
		if (tagId == 0 || callbacks == null)
		{
			return;
		}
		string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId);
		foreach (TTagSwitchedCallback callback in callbacks)
		{
			try
			{
				callback(argsTagId, argstagExist);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("tag", nameByTagId);
				buffer[1] = ("error", ex.Message);
				instance.Error((ELogModule)10, (ELogAuthor)20, "tag事件回调执行异常", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	protected void Emit(int tagId, IEnumerable<TTagChangedCallback>? callbacks, int argsCount, int argsTagId, int argsExactTagId, int argsOldCount)
	{
		if (tagId == 0 || callbacks == null)
		{
			return;
		}
		string nameByTagId = GameplayTagUtils.GetNameByTagId(tagId);
		foreach (TTagChangedCallback callback in callbacks)
		{
			try
			{
				callback(argsCount, argsTagId, argsExactTagId, argsOldCount);
			}
			catch (Exception ex)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("tag", nameByTagId);
				buffer[1] = ("error", ex.Message);
				instance.Error((ELogModule)10, (ELogAuthor)20, "tag事件回调执行异常", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public virtual void AddTag(int? tagId)
	{
		if (tagId.HasValue)
		{
			TagContainer.AddExactTag(ETagChannel.Common, tagId.Value);
		}
	}

	public virtual bool RemoveTag(int? tagId)
	{
		if (!tagId.HasValue)
		{
			return false;
		}
		TagContainer.RemoveTag(ETagChannel.Common, tagId.Value);
		TagContainer.RemoveTag(ETagChannel.Anim, tagId.Value);
		return true;
	}

	public virtual bool HasTag(int tagId)
	{
		return TagContainer.ContainsTag(tagId);
	}

	public bool HasExactTag(int tagId)
	{
		return TagContainer.ContainsExactTag(tagId);
	}

	public bool HasAnyTag(IEnumerable<int> tagIds)
	{
		foreach (int tagId in tagIds)
		{
			if (HasTag(tagId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTag(in ReadOnlySpan<int> tagIds)
	{
		ReadOnlySpan<int> readOnlySpan = tagIds;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			int tagId = readOnlySpan[i];
			if (HasTag(tagId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTag(IEnumerable<int?> tagIds)
	{
		foreach (int? tagId in tagIds)
		{
			if (HasTag(tagId.GetValueOrDefault()))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTagContainer(FGameplayTagContainer tagContainer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TArray<FGameplayTag> gameplayTags = tagContainer.GameplayTags;
		for (int num = gameplayTags.Num() - 1; num >= 0; num--)
		{
			if (HasTag(GameplayTagExtensions.TagId(gameplayTags.Get(num))))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllTag(IEnumerable<int> tagIds)
	{
		foreach (int tagId in tagIds)
		{
			if (!HasTag(tagId))
			{
				return false;
			}
		}
		return true;
	}

	public int GetTagCount(int tagId)
	{
		if (tagId == 0)
		{
			return 0;
		}
		return TagContainer.GetTagCount(tagId);
	}

	public ITagTask? ListenForTagAddOrRemove(int? tagId, TTagSwitchedCallback callback, Stat? callbackStat = null)
	{
		if (!tagId.HasValue || callback == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)20, "回调函数添加失败", new ReadOnlySpan<(string, object)>(("tag", (object)GameplayTagUtils.GetNameByTagId(tagId.Value))));
			return null;
		}
		TagSwitchedTask tagSwitchedTask = new TagSwitchedTask();
		tagSwitchedTask.StartTask(tagId.Value, callback, this, callbackStat);
		return tagSwitchedTask;
	}

	public bool HasTagAddOrRemoveListener(int tagId, TTagSwitchedCallback callback)
	{
		if (TagSwitchedCallbacks.TryGetValue(tagId, out HashSet<TTagSwitchedCallback> value))
		{
			return value.Contains(callback);
		}
		return false;
	}

	public void AddTagAddOrRemoveListener(int tagId, TTagSwitchedCallback callback, Stat? callbackStat = null)
	{
		if (tagId == 0 || callback == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tag", GameplayTagUtils.GetNameByTagId(tagId));
			buffer[1] = ("callbackName", callback?.Method.Name);
			instance.Error((ELogModule)29, (ELogAuthor)20, "回调函数添加失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!TagSwitchedCallbacks.TryGetValue(tagId, out HashSet<TTagSwitchedCallback> value))
		{
			value = new HashSet<TTagSwitchedCallback>();
			TagSwitchedCallbacks[tagId] = value;
		}
		if (value.Contains(callback))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("tag", GameplayTagUtils.GetNameByTagId(tagId));
			buffer2[1] = ("callbackName", callback.Method.Name);
			instance2.Warn((ELogModule)29, (ELogAuthor)20, "重复添加回调函数", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			value.Add(callback);
		}
	}

	public void RemoveTagAddOrRemoveListener(int tagId, TTagSwitchedCallback callback)
	{
		if (TagSwitchedCallbacks.TryGetValue(tagId, out HashSet<TTagSwitchedCallback> value))
		{
			value.Remove(callback);
		}
	}

	public ITagTask? ListenForTagAnyCountChanged(int tagId, TTagChangedCallback? callback)
	{
		if (tagId == 0 || callback == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)20, "回调函数添加失败", new ReadOnlySpan<(string, object)>(("tag", (object)GameplayTagUtils.GetNameByTagId(tagId))));
			return null;
		}
		TagChangedTask tagChangedTask = new TagChangedTask();
		tagChangedTask.StartTask(tagId, callback, this);
		return tagChangedTask;
	}

	public void AddTagChangedListener(int tagId, TTagChangedCallback callback, Stat? callbackStat = null)
	{
		if (tagId == 0 || callback == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)20, "回调函数添加失败", new ReadOnlySpan<(string, object)>(("tag", (object)GameplayTagUtils.GetNameByTagId(tagId))));
			return;
		}
		if (!TagChangedCallbacks.TryGetValue(tagId, out HashSet<TTagChangedCallback> value))
		{
			value = new HashSet<TTagChangedCallback>();
			TagChangedCallbacks[tagId] = value;
		}
		if (value.Contains(callback))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tag", GameplayTagUtils.GetNameByTagId(tagId));
			buffer[1] = ("callbackName", callback.Method.Name);
			instance.Warn((ELogModule)29, (ELogAuthor)20, "重复添加回调函数", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (AddTagChangedListenerInEditor(value, tagId, callback, callbackStat) != true)
		{
			value.Add(callback);
		}
	}

	private bool? AddTagChangedListenerInEditor(HashSet<TTagChangedCallback> callbackSet, int tagId, TTagChangedCallback callback, Stat? callbackStat = null)
	{
		return null;
	}

	public void RemoveTagChangedListener(int tagId, TTagChangedCallback callback)
	{
		if (TagChangedCallbacks.TryGetValue(tagId, out HashSet<TTagChangedCallback> value))
		{
			RemoveTagChangedListenerInEditor(value, tagId, callback);
			value.Remove(callback);
		}
	}

	private bool? RemoveTagChangedListenerInEditor(HashSet<TTagChangedCallback> callbackSet, int tagId, TTagChangedCallback callback)
	{
		return null;
	}

	public string GetTagDebugStrings()
	{
		return TagContainer?.GetDebugString() ?? "";
	}

	protected virtual void OnAnyTagChanged(int tagId, int newCount, int oldCount, int exactTagId)
	{
		if (tagId != 0 && oldCount != newCount)
		{
			bool flag = newCount > 0;
			if (oldCount > 0 != flag)
			{
				EmitSwitchedCallbacks(tagId, flag);
			}
			EmitChangedCallbacks(newCount, tagId, exactTagId, oldCount);
			AbilityEvent.Instance.Emit(SceneTeam.Scene, EAbilityEventName.OnGameplayTagChanged, tagId, ((ObjectBase)((EntityComponent)this).Entity).Id, tagId, oldCount, newCount);
			((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>()?.OnTagChanged(tagId);
		}
	}

	private void EmitSwitchedCallbacks(int tagId, bool tagExist)
	{
		if (TagSwitchedCallbacks.TryGetValue(tagId, out HashSet<TTagSwitchedCallback> value))
		{
			TTagSwitchedCallback[] array = new TTagSwitchedCallback[value.Count];
			value.CopyTo(array);
			TTagSwitchedCallback[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i](tagId, tagExist);
			}
		}
	}

	private void EmitChangedCallbacks(int newCount, int tagId, int exactTagId, int oldCount)
	{
		if (TagChangedCallbacks.TryGetValue(tagId, out HashSet<TTagChangedCallback> value))
		{
			TTagChangedCallback[] array = new TTagChangedCallback[value.Count];
			value.CopyTo(array);
			TTagChangedCallback[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i](newCount, tagId, exactTagId, oldCount);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		TagChangedStats = new Dictionary<int, Stat>();
	}

	public static void ResetStaticDefaultValue()
	{
		TagChangedStats = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)(object)componentTemplate;
		if (baseTagComponent.TagSwitchedCallbacks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagSwitchedCallbacks), "TagSwitchedCallbacks"))
		{
			return false;
		}
		if (baseTagComponent.TagChangedCallbacks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagChangedCallbacks), "TagChangedCallbacks"))
		{
			return false;
		}
		if (baseTagComponent.TagContainer == null)
		{
			TagContainer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagContainer), "TagContainer"))
		{
			return false;
		}
		if (baseTagComponent.WrappedTagChangedListenerMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WrappedTagChangedListenerMap), "WrappedTagChangedListenerMap"))
		{
			return false;
		}
		return true;
	}
}
