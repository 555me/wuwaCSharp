using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingSnapshot
{
	private readonly Dictionary<ESolarSchoolSecondAttr, int> Attrs = new Dictionary<ESolarSchoolSecondAttr, int>();

	private readonly Dictionary<ESolarSchoolInfluence, int> InfluenceLevels = new Dictionary<ESolarSchoolInfluence, int>();

	private readonly Dictionary<int, SolarSchoolExamResult> ExamResults = new Dictionary<int, SolarSchoolExamResult>();

	private readonly Dictionary<int, SolarSchoolEndingSnapshotRoleEntry> Roles = new Dictionary<int, SolarSchoolEndingSnapshotRoleEntry>();

	public int CycleCount { get; }

	public SolarSchoolEndingSnapshot(SolarSchoolGamePlayModel model)
	{
		CycleCount = model.CycleCount;
		ESolarSchoolSecondAttr[] values = Enum.GetValues<ESolarSchoolSecondAttr>();
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in values)
		{
			if (eSolarSchoolSecondAttr != ESolarSchoolSecondAttr.None)
			{
				Attrs[eSolarSchoolSecondAttr] = model.PlayerData.GetAttr(eSolarSchoolSecondAttr);
			}
		}
		ESolarSchoolInfluence[] values2 = Enum.GetValues<ESolarSchoolInfluence>();
		foreach (ESolarSchoolInfluence eSolarSchoolInfluence in values2)
		{
			if (eSolarSchoolInfluence != ESolarSchoolInfluence.None)
			{
				InfluenceLevels[eSolarSchoolInfluence] = model.PlayerData.GetInfluenceLevel(eSolarSchoolInfluence);
			}
		}
		foreach (KeyValuePair<int, SolarSchoolExamResult> examResult in model.PlayerData.GetExamResults())
		{
			ExamResults[examResult.Key] = new SolarSchoolExamResult(examResult.Value.ExamId, examResult.Value.Score, examResult.Value.Rank, examResult.Value.IsPublished);
		}
		foreach (SolarSchoolRoleData role in model.FriendData.Roles)
		{
			Roles[role.RoleId] = new SolarSchoolEndingSnapshotRoleEntry(role);
		}
	}

	public int GetAttr(ESolarSchoolSecondAttr attr)
	{
		return Attrs.GetValueOrDefault(attr, 0);
	}

	public int GetInfluenceLevel(ESolarSchoolInfluence influence)
	{
		return InfluenceLevels.GetValueOrDefault(influence, 0);
	}

	public int GetExamScore(int examId)
	{
		if (!ExamResults.TryGetValue(examId, out SolarSchoolExamResult value))
		{
			return 0;
		}
		return value.Score;
	}

	public bool IsRoleUnlocked(int roleId)
	{
		return Roles.GetValueOrDefault(roleId)?.IsUnlocked ?? false;
	}

	public int GetFavorLevel(int roleId)
	{
		return Roles.GetValueOrDefault(roleId)?.FavorLevel ?? 0;
	}

	public bool IsFavorValueFull(int roleId)
	{
		return Roles.GetValueOrDefault(roleId)?.IsFavorValueFull ?? false;
	}

	public int GetGiftReceivedCount(int roleId)
	{
		return Roles.GetValueOrDefault(roleId)?.GiftReceivedCount ?? 0;
	}
}
