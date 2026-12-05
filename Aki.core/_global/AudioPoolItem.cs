using System;
using System.Collections.Generic;
using UnrealEngine;

public class AudioPoolItem
{
	private readonly string Path;

	public UAkAudioEvent? AudioEvent;

	public double UseTime;

	private Dictionary<int, Action> LoadFinishCallBack = new Dictionary<int, Action>();

	private int CallbackId;

	public AudioPoolItem(string path)
	{
		Path = path;
		UseTime = Time.Instance.Now;
	}

	public int AddCallback(Action callback)
	{
		if (LoadFinishCallBack == null)
		{
			LoadFinishCallBack = new Dictionary<int, Action>();
		}
		CallbackId++;
		LoadFinishCallBack[CallbackId] = callback;
		return CallbackId;
	}

	public bool DeleteCallback(int callbackFlag)
	{
		if (LoadFinishCallBack == null)
		{
			return false;
		}
		if (LoadFinishCallBack.ContainsKey(callbackFlag))
		{
			LoadFinishCallBack.Remove(callbackFlag);
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("callbackFlag", callbackFlag);
		buffer[1] = ("Path", Path);
		instance.Error((ELogModule)34, (ELogAuthor)22, "没有找到对应paramFlag的回调注册！", buffer);
		return false;
	}

	public void DoCallback()
	{
		if (LoadFinishCallBack == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Action> item in LoadFinishCallBack)
		{
			item.Value();
		}
		LoadFinishCallBack.Clear();
	}

	public void Destroy()
	{
		if (AudioEvent != null)
		{
			AudioEvent = null;
		}
		else
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)22, "Destroy 没有找到对应AudioEvent对象！", ("Path", (object)Path));
		}
	}
}
