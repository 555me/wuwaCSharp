using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

public class RoleAudioData : RoleModuleDataBase
{
	private readonly Dictionary<string, RoleAnimAudioData> AudioMap = new Dictionary<string, RoleAnimAudioData>();

	public RoleAudioData(int roleId)
		: base(roleId)
	{
		InitAudioData();
	}

	private void InitAudioData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleAnimAudio> roleAudioMap = RoleConfig.Instance.GetRoleAudioMap(RoleId);
		if (roleAudioMap == null)
		{
			return;
		}
		foreach (RoleAnimAudio item in roleAudioMap)
		{
			RoleAnimAudio current = item;
			RoleAnimAudioData value = new RoleAnimAudioData(current.CanInterrupt, current.AudioPath);
			AudioMap[current.ActionName] = value;
		}
	}

	public RoleAnimAudioData? GetAudioPathByName(string animName)
	{
		if (AudioMap != null)
		{
			if (!AudioMap.TryGetValue(animName, out RoleAnimAudioData value))
			{
				return null;
			}
			return value;
		}
		return null;
	}
}
