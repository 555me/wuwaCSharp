using System;
using UnrealEngine;

public sealed class LguiSpriteDataLoader
{
	private readonly string Path;

	private readonly int Priority;

	private readonly string MemoryTag;

	private Action<LguiSpriteDataLoader>? OnFinish;

	private int LoadingId = -1;

	private bool SpriteDataCallbackInvoked;

	private bool TextureCallbackInvoked;

	private bool IsReleased;

	public ULGUISpriteData_BaseObject? SpriteData { get; private set; }

	public bool IsFinished { get; private set; }

	private LguiSpriteDataLoader(string path, Action<LguiSpriteDataLoader> onFinish, int priority, string memoryTag)
	{
		Path = path;
		Priority = priority;
		MemoryTag = memoryTag;
		OnFinish = onFinish;
	}

	public static LguiSpriteDataLoader Load(string path, Action<LguiSpriteDataLoader> onFinish, int priority, string memoryTag = "js_undefined")
	{
		LguiSpriteDataLoader lguiSpriteDataLoader = new LguiSpriteDataLoader(path, onFinish, priority, memoryTag);
		lguiSpriteDataLoader.Start();
		return lguiSpriteDataLoader;
	}

	public void Release()
	{
		if (!IsReleased)
		{
			IsReleased = true;
			OnFinish = null;
			if (LoadingId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadingId);
				LoadingId = -1;
			}
			SpriteData = null;
		}
	}

	private void Start()
	{
		int loadingId = ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(Path, (Action<ULGUISpriteData_BaseObject, string>)OnSpriteDataLoaded, Priority, MemoryTag);
		if (!SpriteDataCallbackInvoked)
		{
			LoadingId = loadingId;
		}
	}

	private void OnSpriteDataLoaded(ULGUISpriteData_BaseObject? spriteData, string _)
	{
		SpriteDataCallbackInvoked = true;
		LoadingId = -1;
		if (IsReleased)
		{
			return;
		}
		if (spriteData == null || !((UnrealObject)spriteData).IsValid())
		{
			Finish();
			return;
		}
		SpriteData = spriteData;
		string text = ((object)ULGUIBPLibrary.GetNotInDynamicAtlasDiscreteAtlas(spriteData)).ToString();
		if (string.IsNullOrEmpty(text))
		{
			Finish();
			return;
		}
		int loadingId = ResourceSystem.Instance.LoadAsync<UTexture2D>(text, (Action<UTexture2D, string>)OnDiscreteTextureLoaded, Priority, MemoryTag);
		if (!TextureCallbackInvoked)
		{
			LoadingId = loadingId;
		}
	}

	private void OnDiscreteTextureLoaded(UTexture2D? texture, string _)
	{
		TextureCallbackInvoked = true;
		LoadingId = -1;
		if (!IsReleased)
		{
			if (texture == null || !((UnrealObject)texture).IsValid())
			{
				SpriteData = null;
			}
			else
			{
				SpriteData.GetAtlasTexture();
			}
			Finish();
		}
	}

	private void Finish()
	{
		if (!IsFinished && !IsReleased)
		{
			IsFinished = true;
			Action<LguiSpriteDataLoader>? onFinish = OnFinish;
			OnFinish = null;
			onFinish?.Invoke(this);
		}
	}
}
