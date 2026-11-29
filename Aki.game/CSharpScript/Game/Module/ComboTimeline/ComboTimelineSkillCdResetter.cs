using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline;

public static class ComboTimelineSkillCdResetter
{
	public static void Reset(ComboTimelineRuntimeData runtimeData, int startFrame)
	{
		foreach (KeyValuePair<int, HashSet<long>> item in CollectSkillIdsByRole(runtimeData, startFrame))
		{
			int key = item.Key;
			HashSet<long> value = item.Value;
			SceneTeamItem? sceneTeamItem = ComboTimelineRoleResolver.FindTeamItem(key);
			object obj;
			if (sceneTeamItem == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? entityHandle = sceneTeamItem.EntityHandle;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillCdComponent>() : null);
				}
			}
			CharacterSkillCdComponent characterSkillCdComponent = (CharacterSkillCdComponent)obj;
			if (characterSkillCdComponent == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("RoleId", key);
				buffer[1] = ("起始帧", startFrame);
				buffer[2] = ("技能数", value.Count);
				instance.Warn((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 重置回放技能CD失败:角色组件未就绪", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			long[] array = new long[value.Count];
			value.CopyTo(array);
			int num = CountBlocked(characterSkillCdComponent, array);
			characterSkillCdComponent.ModifyCdTime(array, 0f, -1f);
			int num2 = CountBlocked(characterSkillCdComponent, array);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("RoleId", key);
			buffer2[1] = ("起始帧", startFrame);
			buffer2[2] = ("技能数", array.Length);
			buffer2[3] = ("重置前CD中数量", num);
			buffer2[4] = ("重置后CD中数量", num2);
			instance2.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 已重置回放技能CD", (ReadOnlySpan<(string, object)>)buffer2);
			if (num2 > 0)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("RoleId", key);
				buffer3[1] = ("起始帧", startFrame);
				buffer3[2] = ("CD中数量", num2);
				instance3.Warn((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 重置后仍有回放技能处于CD中", (ReadOnlySpan<(string, object)>)buffer3);
			}
		}
	}

	private static Dictionary<int, HashSet<long>> CollectSkillIdsByRole(ComboTimelineRuntimeData runtimeData, int startFrame)
	{
		Dictionary<int, HashSet<long>> dictionary = new Dictionary<int, HashSet<long>>();
		foreach (ComboTimelineReplayOperation replayOperation in runtimeData.ReplayOperations)
		{
			if (replayOperation.Frame >= startFrame && replayOperation.RoleBefore != 0 && replayOperation.ReplaySkillId != 0L)
			{
				if (!dictionary.TryGetValue(replayOperation.RoleBefore, out var value))
				{
					value = new HashSet<long>();
					dictionary.Add(replayOperation.RoleBefore, value);
				}
				value.Add(replayOperation.ReplaySkillId);
			}
		}
		return dictionary;
	}

	private static int CountBlocked(CharacterSkillCdComponent skillCdComp, long[] skillIds)
	{
		int num = 0;
		foreach (long num2 in skillIds)
		{
			if (skillCdComp.IsSkillInCd((int)num2))
			{
				num++;
			}
		}
		return num;
	}
}
