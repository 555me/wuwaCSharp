using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;

public class EntityAssetElement
{
	public Nullable Promise;

	public AssetElement MainAsset;

	public FightAssetManager FightAssetManager;

	public EntityHandle? EntityHandle;

	public CreatureDataComponent? CreatureDataComponent;

	public List<Action<ELoadResultType>>? Callbacks;

	public readonly EResourceLoadPriority LoadPriority = (EResourceLoadPriority)100;

	public bool HasMorphAssets;

	public HashSet<string>? MorphAssetsPaths;

	public List<int> CharacterLoadTypeList = new List<int>();

	private ELoadResultType LoadStateInternal;

	private bool CollectMinorAssetInternal;

	private string? BlueprintClassPathInternal;

	public bool IsDestroy;

	public ELoadResultType LoadState
	{
		get
		{
			return LoadStateInternal;
		}
		set
		{
			LoadStateInternal = value;
		}
	}

	public bool CollectMinorAsset
	{
		get
		{
			return CollectMinorAssetInternal;
		}
		set
		{
			CollectMinorAssetInternal = value;
		}
	}

	public Entity? Entity => (Entity?)(object)EntityHandle?.Entity;

	public string? BlueprintClassPath
	{
		get
		{
			return BlueprintClassPathInternal;
		}
		set
		{
			BlueprintClassPathInternal = value;
		}
	}

	public EntityAssetElement(EntityHandle handle)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		//IL_0096: Expected I4, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		MainAsset = new AssetElement(this);
		FightAssetManager = new FightAssetManager(OneOf<EntityAssetElement, PbEntityAssetElement>.op_Implicit(this));
		EntityHandle = handle;
		CreatureDataComponent = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (PreloadModelNew.Instance.LoadingNeedWaitEntitySet.Contains(handle.Id))
		{
			LoadPriority = (EResourceLoadPriority)101;
		}
		else if (CreatureDataComponent.IsRole())
		{
			LoadPriority = (EResourceLoadPriority)101;
		}
		handle.Priority = (EResourceLoadPriority)Math.Max((int)LoadPriority, (int)handle.Priority);
	}

	public void SetCharacterLoadTypes(IReadOnlyList<ECharacterLoadType> loadTypes)
	{
		bool flag = CharacterLoadTypeList.Count == loadTypes.Count;
		if (flag)
		{
			for (int i = 0; i < loadTypes.Count; i++)
			{
				if (CharacterLoadTypeList[i] != (int)loadTypes[i])
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			return;
		}
		CharacterLoadTypeList.Clear();
		foreach (ECharacterLoadType loadType in loadTypes)
		{
			CharacterLoadTypeList.Add((int)loadType);
		}
		FightAssetManager.SkillAssetManager.ResetForLoadTypeChange();
	}

	public void AddCallback(Action<ELoadResultType> callback)
	{
		if (callback != null)
		{
			if (Callbacks == null)
			{
				Callbacks = new List<Action<ELoadResultType>>();
			}
			Callbacks.Add(callback);
		}
	}

	public void DoCallback(ELoadResultType result)
	{
		if (Callbacks == null || Callbacks.Count == 0)
		{
			return;
		}
		foreach (Action<ELoadResultType> callback in Callbacks)
		{
			callback(result);
		}
		Callbacks = null;
	}

	public void ClearCallback()
	{
		Callbacks = null;
	}

	public void Clear()
	{
		PreloadModelNew.Instance.HoldPreloadObject.RemoveEntityAssets(EntityHandle?.Id ?? 0);
		FightAssetManager.Clear();
		BlueprintClassPathInternal = null;
		EntityHandle = null;
		CreatureDataComponent = null;
		CharacterLoadTypeList.Clear();
		CollectMinorAssetInternal = false;
		if (Callbacks != null)
		{
			DoCallback(ELoadResultType.Destroy);
		}
		Callbacks = null;
		IsDestroy = true;
	}

	public void PrintDebugInfo()
	{
	}
}
