using System;
using System.Collections.Generic;

public class ModelAssetElement
{
	public Nullable Promise;

	public AssetElement MainAsset = new AssetElement(null);

	public ModelAssetSkillManager SkillAssetManager;

	public ModelAssetBulletManager BulletAssetManager;

	public List<Action<ELoadResultType>>? Callbacks;

	public bool IsDestroy;

	public readonly EResourceLoadPriority LoadPriority = (EResourceLoadPriority)101;

	private ELoadResultType LoadStateInternal;

	private string? BlueprintClassPathInternal;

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

	public ModelAssetElement()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SkillAssetManager = new ModelAssetSkillManager(this);
		BulletAssetManager = new ModelAssetBulletManager(this);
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
		IsDestroy = true;
		if (Callbacks != null)
		{
			DoCallback(ELoadResultType.Destroy);
		}
		SkillAssetManager.Clear();
		BulletAssetManager.Clear();
		Callbacks = null;
	}

	public void PrintDebugInfo()
	{
	}
}
