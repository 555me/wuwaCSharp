using System;
using System.Collections.Generic;
using Aki.Config;

public class RoleDevPhantomSuitItemData
{
	private int SuitIdInternal;

	private int RoleIdInternal;

	private VisionFetterRecommendInfo? VisionFetterRecommendInfoInternal;

	public int SuitId => SuitIdInternal;

	public int RoleId => RoleIdInternal;

	public List<int> RecommendGroupIds => VisionFetterRecommendInfoInternal?.BuildFetterList() ?? new List<int>();

	public int UseRate => VisionFetterRecommendInfoInternal?.GetUsage() ?? 0;

	public string UseRateText => VisionFetterRecommendInfoInternal?.GetUsageText() ?? "";

	public Nullable FetterGroupConfig
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			return PhantomBattleConfig.Instance?.GetFetterGroupById(SuitIdInternal);
		}
	}

	public string SuitName
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable fetterGroupConfig = FetterGroupConfig;
			object obj;
			if (!fetterGroupConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				PhantomFetterGroup valueOrDefault = fetterGroupConfig.GetValueOrDefault();
				obj = valueOrDefault.FetterGroupName;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public bool HasElementIcon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable fetterGroupConfig = FetterGroupConfig;
			object value;
			if (!fetterGroupConfig.HasValue)
			{
				value = null;
			}
			else
			{
				PhantomFetterGroup valueOrDefault = fetterGroupConfig.GetValueOrDefault();
				value = valueOrDefault.FetterElementPath;
			}
			return !string.IsNullOrEmpty((string?)value);
		}
	}

	public string? ElementColor
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable fetterGroupConfig = FetterGroupConfig;
			if (!fetterGroupConfig.HasValue)
			{
				return null;
			}
			PhantomFetterGroup valueOrDefault = fetterGroupConfig.GetValueOrDefault();
			return valueOrDefault.FetterElementColor;
		}
	}

	public string? ElementIconPath
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable fetterGroupConfig = FetterGroupConfig;
			if (!fetterGroupConfig.HasValue)
			{
				return null;
			}
			PhantomFetterGroup valueOrDefault = fetterGroupConfig.GetValueOrDefault();
			return valueOrDefault.FetterElementPath;
		}
	}

	public List<int> DungeonIdList
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			Nullable val = RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(SuitIdInternal);
			if (!val.HasValue)
			{
				return new List<int>();
			}
			RoleDevPhantomJumpGroup value = val.Value;
			int[] array = value.PhantomJumpId();
			if (array == null)
			{
				return new List<int>();
			}
			return new List<int>(array);
		}
	}

	public void Init(int fetterGroupId, int roleId, VisionFetterRecommendInfo? visionFetterRecommendInfo)
	{
		SuitIdInternal = fetterGroupId;
		RoleIdInternal = roleId;
		VisionFetterRecommendInfoInternal = visionFetterRecommendInfo;
	}
}
