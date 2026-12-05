using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiAudioData
{
	private readonly Dictionary<EBattleUiAudioType, BattleUiAudioInfo> AudioInfoMap = new Dictionary<EBattleUiAudioType, BattleUiAudioInfo>();

	public void Init()
	{
	}

	public void OnLeaveLevel()
	{
		foreach (BattleUiAudioInfo value in AudioInfoMap.Values)
		{
			value.Reset();
		}
	}

	public void Clear()
	{
	}

	public void PlayAudio(EBattleUiAudioType type, EBattleUiChild uiChildType = EBattleUiChild.Common)
	{
		if (!AudioInfoMap.TryGetValue(type, out BattleUiAudioInfo value))
		{
			value = new BattleUiAudioInfo
			{
				AudioType = type
			};
			AudioInfoMap[type] = value;
		}
		value.UiChildType = uiChildType;
		value.PlayAudio();
	}
}
