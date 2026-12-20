using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ComboTimeline.View;

internal static class ComboTimelineReplayNodeLayout
{
	public const int MaxVisibleRolePanels = 4;

	public const int MaxFullSkillNodes = 4;

	public const float RoleHeadWidth = 170f;

	public const float RoleIconContainerSize = 106f;

	public const float RoleFadeWidth = 10f;

	public const float NodeWidth = 112.64f;

	public const float NodeSpacing = 150f;

	public const float SkillPaddingLeft = 0f;

	public const float SkillPaddingRight = 0f;

	public const float SkillFadeWidth = 20f;

	public const float NodeArtWidth = 176f;

	public const float NodeArtScale = 0.64f;

	private const float GroupBackgroundRetentionMargin = 1f;

	public const float MaxSkillWidth = 656.32f;

	public const float RoleViewportWidth = 1346.3201f;

	public static float GetSkillViewportWidth(int nodeCount)
	{
		return Math.Min(GetSkillContentWidth(nodeCount), 656.32f);
	}

	private static float GetSkillContentWidth(int nodeCount)
	{
		if (nodeCount != 0)
		{
			return 112.64f + (float)(nodeCount - 1) * 150f + 0f;
		}
		return 0f;
	}

	public static float GetFirstNodePosition(float viewportWidth)
	{
		return (0f - viewportWidth) / 2f + 0f + 56.32f;
	}

	public static float GetProgressBarFill(int nodeIndex, float currentOffset, float viewportWidth)
	{
		return Math.Clamp((viewportWidth / 2f + currentOffset + (float)nodeIndex * 150f) / viewportWidth, 0f, 1f);
	}

	public static (int FirstVisibleIndex, float Spacing, float LeftPadding, bool AlignRight) GetRoleLayout(int segmentIndex, int roleCount, float skillWidth)
	{
		int item = Math.Clamp(segmentIndex - 1, 0, Math.Max(0, roleCount - 4));
		if (segmentIndex == 0)
		{
			return (FirstVisibleIndex: item, Spacing: 0f, LeftPadding: 10f, AlignRight: false);
		}
		if (roleCount < 4 || segmentIndex >= roleCount - 2)
		{
			return (FirstVisibleIndex: item, Spacing: 0f, LeftPadding: 0f, AlignRight: true);
		}
		int num = ((skillWidth > 0f) ? 4 : 3);
		float item2 = (666.32007f - skillWidth) / (float)num;
		return (FirstVisibleIndex: item, Spacing: item2, LeftPadding: 0f, AlignRight: false);
	}

	public static int GetDisplayNodeIndex(int nextNodeIndex, int nodeCount)
	{
		if (nodeCount != 0)
		{
			return Math.Clamp(nextNodeIndex, 0, nodeCount - 1);
		}
		return -1;
	}

	public static float GetScrollDistance(int nodeIndex, int nodeCount, float viewportWidth)
	{
		float max = Math.Max(0f, GetSkillContentWidth(nodeCount) - viewportWidth);
		return Math.Clamp(56.32f + (float)nodeIndex * 150f - viewportWidth / 2f, 0f, max);
	}

	public static void PrepareGroups(List<ComboTimelineReplayNodeData> nodes)
	{
		int num = 0;
		while (num < nodes.Count)
		{
			int skillGroupId = nodes[num].DisplayData.SkillGroupId;
			int i = num + 1;
			if (skillGroupId != 0)
			{
				for (; i < nodes.Count && nodes[i].DisplayData.SkillGroupId == skillGroupId; i++)
				{
					nodes[i].BackgroundNodeCount = 0;
				}
			}
			nodes[num].BackgroundNodeCount = i - num;
			num = i;
		}
	}

	public static float GetBackgroundWidth(int nodeCount)
	{
		return (112.64f + (float)Math.Max(0, nodeCount - 1) * 150f) / 0.64f;
	}

	public static int GetRequiredShowItemNum(int maxGroupNodeCount, float viewportWidth)
	{
		float num = 56.32f + (float)Math.Max(0, maxGroupNodeCount - 1) * 150f;
		int num2 = (int)Math.Ceiling((viewportWidth / 2f + num + 1f) / 150f);
		return Math.Max(1, num2 * 2 - 1);
	}
}
