using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiEnvironmentKeyData
{
	private EEnvironmentKey EnvironmentKey;

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyList<string?> KeyTexts = new _003C_003Ez__ReadOnlyArray<string>(new string[10] { null, "HotKeyText_SilentAreaTips_Name", "HotKeyText_EnvironmentBuffTips_Name", "HotKeyText_SilentAreaTips_Name", "HotKeyText_RogueInfoTips_Name", "HotKeyText_VisionLevelTips_Name", "HotKeyText_TowerTokenTips_Name", "HotKeyText_RogueInfoTips_Name", "HotKeyText_MoraleTokenTips_Name", "HotKeyText_MoraleAreaSum_Name" });

	private readonly List<bool> KeyVisibleList = new List<bool>();

	public EEnvironmentKey GetCurEnvironmentalKey()
	{
		return EnvironmentKey;
	}

	public string? GetCurKeyText()
	{
		return KeyTexts[(int)EnvironmentKey];
	}

	public void Init()
	{
		EnvironmentKey = EEnvironmentKey.None;
		KeyVisibleList.Clear();
		KeyVisibleList.Add(item: true);
		for (int i = 1; i < 10; i++)
		{
			KeyVisibleList.Add(item: false);
		}
	}

	public void SetEnvironmentKeyVisible(EEnvironmentKey key, bool visible)
	{
		if (KeyVisibleList[(int)key] == visible)
		{
			return;
		}
		KeyVisibleList[(int)key] = visible;
		if (visible)
		{
			if (EnvironmentKey < key)
			{
				EnvironmentKey = key;
				DispatchKeyChangedEvent();
			}
		}
		else
		{
			if (EnvironmentKey > key)
			{
				return;
			}
			for (int num = (int)(key - 1); num >= 0; num--)
			{
				if (KeyVisibleList[num])
				{
					EnvironmentKey = (EEnvironmentKey)num;
					DispatchKeyChangedEvent();
					break;
				}
			}
		}
	}

	private void DispatchKeyChangedEvent()
	{
		EventSystem.Instance.Emit(EEventName.BattleUiEnvironmentKeyChanged);
	}

	public void OnLeaveLevel()
	{
		EnvironmentKey = EEnvironmentKey.None;
		for (int i = 1; i < 10; i++)
		{
			KeyVisibleList[i] = false;
		}
	}

	public void Clear()
	{
	}
}
