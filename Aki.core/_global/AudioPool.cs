using System;
using System.Collections.Generic;
using UnrealEngine;

public class AudioPool
{
	private readonly int CheckTime = 10000;

	private readonly int CacheTime = 120000;

	private readonly Dictionary<string, AudioPoolItem> AudioPoolMap = new Dictionary<string, AudioPoolItem>();

	private float TickTime;

	private readonly Dictionary<string, ExternalSourcesPoolItem> ExternalSourcesPoolMap = new Dictionary<string, ExternalSourcesPoolItem>();

	public UAkAudioEvent? GetAudioPool(string path, bool needLoad = true)
	{
		AudioPoolItem value = null;
		if (AudioPoolMap.TryGetValue(path, out value))
		{
			return value.AudioEvent;
		}
		if (!needLoad)
		{
			return null;
		}
		AudioPoolMap[path] = new AudioPoolItem(path);
		LoadEventAsync(path, (UAkAudioEvent? audioEvent) =>
		{
			AudioPoolItem value2 = null;
			if (AudioPoolMap.TryGetValue(path, out value2))
			{
				value2.AudioEvent = audioEvent;
				value2.DoCallback();
			}
			else
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)22, "GetAudioPool 没有找到对应路径的音效缓存！", ("path", (object)path));
			}
		});
		return null;
	}

	public int? AddCallbackToLoad(string path, Action callback)
	{
		AudioPoolItem value = null;
		if (AudioPoolMap.TryGetValue(path, out value))
		{
			return value.AddCallback(callback);
		}
		Log.Instance.Warn((ELogModule)34, (ELogAuthor)22, "AddCallbackToLoad 没有找到对应路径的音效缓存！", ("path", (object)path));
		return null;
	}

	public void LoadAndAddCallback(string path, Action callback, PlayResult? playResult)
	{
		AudioPoolItem value = null;
		if (!AudioPoolMap.TryGetValue(path, out value))
		{
			value = new AudioPoolItem(path);
			AudioPoolMap[path] = value;
		}
		int id = value.AddCallback(callback);
		playResult?.AddCallbackId(id);
		LoadEventAsync(path, (UAkAudioEvent? audioEvent) =>
		{
			AudioPoolItem value2 = null;
			if (AudioPoolMap.TryGetValue(path, out value2))
			{
				value2.AudioEvent = audioEvent;
				value2.DoCallback();
			}
			else
			{
				Log.Instance.Warn((ELogModule)34, (ELogAuthor)34, "LoadAndAddCallback 没有找到对应路径的音效缓存！", ("path", (object)path));
			}
		});
	}

	public void DeleteCallback(string path, int callbackId)
	{
		AudioPoolItem value = null;
		if (AudioPoolMap.TryGetValue(path, out value))
		{
			value.DeleteCallback(callbackId);
		}
		else
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)22, "DeleteCallback 没有找到对应路径的音效缓存！", ("path", (object)path));
		}
	}

	public void SetPlayFlag(string path)
	{
		AudioPoolItem value = null;
		if (AudioPoolMap.TryGetValue(path, out value))
		{
			value.UseTime = Time.Instance.Now;
		}
		else
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)22, "SetPlayFlag 没有找到对应路径的音效缓存！", ("path", (object)path));
		}
	}

	public void Tick(float delta)
	{
		TickTime += delta;
		if (!(TickTime > (float)CheckTime))
		{
			return;
		}
		TickTime = 0f;
		double now = Time.Instance.Now;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, AudioPoolItem> item in AudioPoolMap)
		{
			string key = item.Key;
			AudioPoolItem value = item.Value;
			if (now - value.UseTime >= (double)CacheTime)
			{
				value.Destroy();
				list.Add(key);
			}
		}
		foreach (string item2 in list)
		{
			AudioPoolMap.Remove(item2);
		}
		list.Clear();
		foreach (KeyValuePair<string, ExternalSourcesPoolItem> item3 in ExternalSourcesPoolMap)
		{
			string key2 = item3.Key;
			ExternalSourcesPoolItem value2 = item3.Value;
			if (now - value2.UseTime >= (double)CacheTime)
			{
				value2.ClearData(key2);
				list.Add(key2);
			}
		}
		foreach (string item4 in list)
		{
			ExternalSourcesPoolMap.Remove(item4);
		}
	}

	private void LoadEventAsync(string eventPath, Action<UAkAudioEvent?> callback)
	{
		if (StringUtils.IsNothing(eventPath))
		{
			callback(null);
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAkAudioEvent>(eventPath, (Action<UAkAudioEvent?, string>?)((UAkAudioEvent? audioEvent, string _) =>
		{
			if (audioEvent == null || !((UnrealObject)audioEvent).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("eventPath: ", eventPath);
				buffer[1] = ("time: ", Time.Instance.Now);
				instance.Error((ELogModule)34, (ELogAuthor)22, "音效加载资源失败：", buffer);
			}
			callback(audioEvent);
		}), 100, "js_undefined");
	}

	public void AddExternalSources(string path, UAkExternalMediaAsset asset)
	{
		ExternalSourcesPoolItem value = null;
		if (!ExternalSourcesPoolMap.TryGetValue(path, out value))
		{
			value = new ExternalSourcesPoolItem(asset);
			ExternalSourcesPoolMap[path] = value;
		}
	}

	public void SetExternalSourcesPlayFlag(string path)
	{
		ExternalSourcesPoolItem value = null;
		if (ExternalSourcesPoolMap.TryGetValue(path, out value))
		{
			value.UseTime = Time.Instance.Now;
		}
		else
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "SetExternalSourcesPlayFlag 没有找到对应路径的ExternalSources音效缓存！", ("path", (object)path));
		}
	}
}
