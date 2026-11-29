using System.Collections.Generic;
using UnrealEngine;

public class RotateBonesParams
{
	private readonly Dictionary<string, RotateBoneItem> RotateBoneItemMap = new Dictionary<string, RotateBoneItem>();

	private float CurrentTime;

	private float TimeLength = 1f;

	public bool GoingToEnd;

	public long Handle { get; private set; }

	public RotateBonesParams(long handle, TArray<string> bones)
	{
		Handle = handle;
		int num = bones.Num();
		for (int i = 0; i < num; i++)
		{
			string text = bones.Get(i);
			if (!string.IsNullOrEmpty(text))
			{
				RotateBoneItemMap[text] = new RotateBoneItem();
			}
		}
	}

	public void Set(float timeLength, float targetAlpha, Dictionary<string, float> currentAlphaMap)
	{
		CurrentTime = 0f;
		TimeLength = timeLength;
		foreach (KeyValuePair<string, RotateBoneItem> item in RotateBoneItemMap)
		{
			float value = 0f;
			currentAlphaMap.TryGetValue(item.Key, out value);
			item.Value.Set(value, targetAlpha);
		}
		GoingToEnd = targetAlpha <= 0f;
	}

	public bool IsEnd()
	{
		if (RotateBoneItemMap.Count != 0)
		{
			if (GoingToEnd)
			{
				return CurrentTime >= TimeLength;
			}
			return false;
		}
		return true;
	}

	public void GetAndUpdate(float deltaTime, Dictionary<string, float> outAlphaMap)
	{
		CurrentTime += deltaTime;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, RotateBoneItem> item in RotateBoneItemMap)
		{
			if (outAlphaMap.ContainsKey(item.Key))
			{
				list.Add(item.Key);
			}
			else
			{
				outAlphaMap[item.Key] = item.Value.GetBoneAlpha(CurrentTime / TimeLength);
			}
		}
		foreach (string item2 in list)
		{
			RotateBoneItemMap.Remove(item2);
		}
	}
}
