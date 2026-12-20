using System;
using System.Collections.Generic;
using UnrealEngine;

public sealed class LguiPrefabTexturePreloader
{
	private readonly UPrefabAsset Prefab;

	private Action<LguiPrefabTexturePreloader>? OnFinish;

	private TArray<FSoftObjectPath>? InAtlasTexturePaths;

	private readonly List<UTexture2D> HeldTextures = new List<UTexture2D>();

	private readonly HashSet<int> TextureLoadIds = new HashSet<int>();

	private int LoadingCount;

	private bool IsReleased;

	private bool IsFinished;

	private LguiPrefabTexturePreloader(UPrefabAsset prefab, Action<LguiPrefabTexturePreloader> onFinish)
	{
		Prefab = prefab;
		OnFinish = onFinish;
	}

	public static LguiPrefabTexturePreloader Preload(UPrefabAsset prefab, Action<LguiPrefabTexturePreloader> onFinish, int priority, string memoryTag = "js_undefined")
	{
		LguiPrefabTexturePreloader lguiPrefabTexturePreloader = new LguiPrefabTexturePreloader(prefab, onFinish);
		lguiPrefabTexturePreloader.Start(priority, memoryTag);
		return lguiPrefabTexturePreloader;
	}

	public void Release()
	{
		if (IsReleased)
		{
			return;
		}
		IsReleased = true;
		OnFinish = null;
		foreach (int textureLoadId in TextureLoadIds)
		{
			ResourceSystem.Instance.CancelAsyncLoad(textureLoadId);
		}
		TextureLoadIds.Clear();
		HeldTextures.Clear();
		if (InAtlasTexturePaths != null && InAtlasTexturePaths.Num() > 0)
		{
			ULGUIBPLibrary.ReleaseBatchDiscreteSpriteAtlasesExtraRef(ref InAtlasTexturePaths);
		}
		InAtlasTexturePaths = null;
	}

	private void Start(int priority, string memoryTag)
	{
		TArray<FSoftObjectPath> texturePaths = RetainInAtlasTextures();
		List<string> list = CollectUnloadedPaths(texturePaths);
		LoadingCount = list.Count;
		if (LoadingCount == 0)
		{
			Finish();
			return;
		}
		foreach (string item in list)
		{
			LoadTexture(item, priority, memoryTag);
		}
	}

	private TArray<FSoftObjectPath>? RetainInAtlasTextures()
	{
		if (!((UnrealObject)Prefab).IsValid())
		{
			return null;
		}
		TArray<FSoftObjectPath> inAtlasTexturePaths = new TArray<FSoftObjectPath>();
		TArray<FSoftObjectPath> result = new TArray<FSoftObjectPath>();
		ULGUIBPLibrary.RetainPrefabDiscreteSpriteAtlasesExtraRef(Prefab, ref inAtlasTexturePaths, ref result);
		InAtlasTexturePaths = inAtlasTexturePaths;
		return result;
	}

	private List<string> CollectUnloadedPaths(TArray<FSoftObjectPath>? texturePaths)
	{
		List<string> list = new List<string>();
		int num = texturePaths?.Num() ?? 0;
		for (int i = 0; i < num; i++)
		{
			string text = ((object)texturePaths[i]).ToString();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (ResourceSystem.Instance.CheckAssetLoaded<UTexture2D>(text))
			{
				UTexture2D loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UTexture2D>(text);
				if (loadedAsset != null)
				{
					HeldTextures.Add(loadedAsset);
					continue;
				}
			}
			list.Add(text);
		}
		return list;
	}

	private void LoadTexture(string path, int priority, string memoryTag)
	{
		bool isCompleted = false;
		int loadId = -1;
		loadId = ResourceSystem.Instance.LoadAsync<UTexture2D>(path, (Action<UTexture2D, string>)((UTexture2D? texture, string _) =>
		{
			isCompleted = true;
			TextureLoadIds.Remove(loadId);
			OnTextureLoaded(texture);
		}), priority, memoryTag);
		if (!isCompleted && loadId != -1)
		{
			TextureLoadIds.Add(loadId);
		}
	}

	private void OnTextureLoaded(UTexture2D? texture)
	{
		if (!IsReleased)
		{
			if (texture != null)
			{
				HeldTextures.Add(texture);
			}
			LoadingCount--;
			if (LoadingCount <= 0)
			{
				Finish();
			}
		}
	}

	private void Finish()
	{
		if (!IsFinished && !IsReleased)
		{
			IsFinished = true;
			Action<LguiPrefabTexturePreloader>? onFinish = OnFinish;
			OnFinish = null;
			onFinish?.Invoke(this);
		}
	}
}
