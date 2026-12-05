using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class GamepadItemBase : UiPanelBase
{
	private readonly Dictionary<string, UUISprite> KeySpriteMap = new Dictionary<string, UUISprite>();

	private readonly Dictionary<string, UUISprite> VisibleKeySpriteMap = new Dictionary<string, UUISprite>();

	protected void AddKeySprite(string keyName, UUISprite keySprite)
	{
		KeySpriteMap.Add(keyName, keySprite);
	}

	public void SetKeysEnable(string[] keyNameList)
	{
		foreach (KeyValuePair<string, UUISprite> item in VisibleKeySpriteMap)
		{
			string key = item.Key;
			UUISprite value = item.Value;
			if (Array.IndexOf(keyNameList, key) < 0)
			{
				((UUIItem)value).SetUIActive(false);
			}
		}
		foreach (string keyName in keyNameList)
		{
			SetKeySpriteVisible(keyName, bVisible: true);
		}
	}

	public void SetAllKeyDisable()
	{
		foreach (UUISprite value in VisibleKeySpriteMap.Values)
		{
			((UUIItem)value).SetUIActive(false);
		}
	}

	public void SetKeySpriteVisible(string keyName, bool bVisible)
	{
		if (KeySpriteMap.TryGetValue(keyName, out UUISprite value))
		{
			((UUIItem)value).SetUIActive(bVisible);
			if (bVisible)
			{
				VisibleKeySpriteMap[keyName] = value;
			}
			else
			{
				VisibleKeySpriteMap.Remove(keyName);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		KeySpriteMap.Clear();
		VisibleKeySpriteMap.Clear();
	}
}
