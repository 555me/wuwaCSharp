using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.DangoBrawl.Structure;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;

public class DangoBrawlBattleSkillManager
{
	private const string SkillEffectConfigResourceId = "DangoBrawlSkillEffectConfig";

	private readonly Dictionary<int, SDangoBrawlSkillEffectInfo> RowMap = new Dictionary<int, SDangoBrawlSkillEffectInfo>();

	private readonly List<DangoBrawlSkillPerformer> ActivePerformers = new List<DangoBrawlSkillPerformer>();

	private readonly Dictionary<string, bool> OffsetOriginOccupied = new Dictionary<string, bool>();

	private readonly Dictionary<string, List<Vector>> OffsetActiveList = new Dictionary<string, List<Vector>>();

	public bool HasActivePerformer => ActivePerformers.Count > 0;

	public void Init()
	{
		LoadSkillEffectConfig();
	}

	public void OnActivateGroup(IBattleActionGroup group)
	{
		foreach (IDangoBrawlBattleAction action in group.Actions)
		{
			DangoBrawlFightActionSkillCastInfo skillCast = action.SkillCast;
			if (skillCast != null)
			{
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemCdUpdate, skillCast.WeaponItemUId, skillCast.NextReadyMs);
				if (DangoBrawlUtil.ShouldTriggerItemUIEffect(skillCast.WeaponItemUId, EDangoBrawlUIEffectSource.Skill))
				{
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlItemUIEffectShow, new DangoBrawlItemUIEffectData
					{
						ItemUId = skillCast.WeaponItemUId,
						IsTriggerLimit = false
					});
				}
				SDangoBrawlSkillEffectInfo effectConfigBySkillId = GetEffectConfigBySkillId(skillCast.SkillConfigId);
				if (!((UnrealScriptStructProxy)(object)effectConfigBySkillId == (UnrealScriptStructProxy)null))
				{
					DangoBrawlSkillPerformer dangoBrawlSkillPerformer = new DangoBrawlSkillPerformer(this, effectConfigBySkillId, skillCast);
					ActivePerformers.Add(dangoBrawlSkillPerformer);
					dangoBrawlSkillPerformer.Start();
				}
			}
		}
	}

	public void Destroy()
	{
		DangoBrawlSkillPerformer[] array = ActivePerformers.ToArray();
		ActivePerformers.Clear();
		DangoBrawlSkillPerformer[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Destroy();
		}
		RowMap.Clear();
		OffsetOriginOccupied.Clear();
		OffsetActiveList.Clear();
	}

	public void Unregister(DangoBrawlSkillPerformer performer)
	{
		ActivePerformers.Remove(performer);
	}

	public bool TryClaimOffsetOrigin(string? groupName)
	{
		string key = groupName ?? string.Empty;
		OffsetOriginOccupied.TryGetValue(key, out var value);
		if (value)
		{
			return false;
		}
		OffsetOriginOccupied[key] = true;
		return true;
	}

	public void ReleaseOffsetOrigin(string? groupName)
	{
		string key = groupName ?? string.Empty;
		OffsetOriginOccupied.Remove(key);
	}

	public void RegisterOffset(string? groupName, Vector offset)
	{
		string key = groupName ?? string.Empty;
		if (!OffsetActiveList.TryGetValue(key, out List<Vector> value))
		{
			value = new List<Vector>();
			OffsetActiveList[key] = value;
		}
		value.Add(offset);
	}

	public void UnregisterOffset(string? groupName, Vector offset)
	{
		string key = groupName ?? string.Empty;
		if (OffsetActiveList.TryGetValue(key, out List<Vector> value))
		{
			value.Remove(offset);
		}
	}

	public List<Vector> GetActiveOffsets(string? groupName)
	{
		string key = groupName ?? string.Empty;
		if (!OffsetActiveList.TryGetValue(key, out List<Vector> value))
		{
			return new List<Vector>();
		}
		return value;
	}

	public void Tick(float delta)
	{
		for (int num = ActivePerformers.Count - 1; num >= 0; num--)
		{
			ActivePerformers[num].Tick(delta);
		}
	}

	public int GetSegmentHitDelayMs(int skillConfigId, int segmentIndex)
	{
		SDangoBrawlSkillEffectInfo effectConfigBySkillId = GetEffectConfigBySkillId(skillConfigId);
		if ((UnrealScriptStructProxy)(object)effectConfigBySkillId == (UnrealScriptStructProxy)null)
		{
			return 0;
		}
		TArray<float> damageHitDelay = effectConfigBySkillId.DamageHitDelay;
		if (damageHitDelay == null || damageHitDelay.Num() == 0)
		{
			return 0;
		}
		int num = segmentIndex;
		if (num < 0)
		{
			num = 0;
		}
		else if (num >= damageHitDelay.Num())
		{
			num = damageHitDelay.Num() - 1;
		}
		return (int)(damageHitDelay.Get(num) * 1000f);
	}

	public int GetMontageLoopTimeMs(int skillConfigId)
	{
		SDangoBrawlSkillEffectInfo effectConfigBySkillId = GetEffectConfigBySkillId(skillConfigId);
		if ((UnrealScriptStructProxy)(object)effectConfigBySkillId == (UnrealScriptStructProxy)null)
		{
			return 0;
		}
		return (int)(effectConfigBySkillId.MontageLoopTime * 1000f);
	}

	private SDangoBrawlSkillEffectInfo? GetEffectConfigBySkillId(int skillConfigId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfigById = DangoBrawlConfig.Instance.GetSkillConfigById(skillConfigId);
		if (!skillConfigById.HasValue)
		{
			return null;
		}
		DangoBrawlSkill value = skillConfigById.Value;
		int playEffectId = value.PlayEffectId;
		if (!RowMap.TryGetValue(playEffectId, out SDangoBrawlSkillEffectInfo value2))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillConfigId", skillConfigId);
			buffer[1] = ("playEffectId", playEffectId);
			instance.Warn((ELogModule)345, (ELogAuthor)78, "[SkillManager] DangoBrawlSkillEffectConfig 查不到 playEffectId, 跳过表现", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return value2;
	}

	private void LoadSkillEffectConfig()
	{
		RowMap.Clear();
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("DangoBrawlSkillEffectConfig");
		if (string.IsNullOrEmpty(resourcePath))
		{
			Log.Instance.Error((ELogModule)345, (ELogAuthor)78, "[SkillManager] UiResourceConfig 缺 DangoBrawlSkillEffectConfig 资源 id 配置", new ReadOnlySpan<(string, object)>(("resourceId", (object)"DangoBrawlSkillEffectConfig")));
			return;
		}
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(resourcePath, "js_undefined");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("resourceId", "DangoBrawlSkillEffectConfig");
			buffer[1] = ("path", resourcePath);
			instance.Error((ELogModule)345, (ELogAuthor)78, "[SkillManager] 加载 DangoBrawlSkillEffectConfig 失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		foreach (SDangoBrawlSkillEffectInfo item in DataTableUtil.GetDataTableAllRowFromTable<SDangoBrawlSkillEffectInfo>(val))
		{
			RowMap[item.Id] = item;
		}
	}
}
