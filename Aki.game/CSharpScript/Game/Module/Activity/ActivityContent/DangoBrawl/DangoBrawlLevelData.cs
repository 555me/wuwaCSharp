using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLevelData
{
	private readonly int ConfigId;

	private EDangoBrawlLevelState StateInternal;

	private int RetryCountInternal;

	public bool IsPassed => StateInternal == EDangoBrawlLevelState.Passed;

	public bool IsLocked => StateInternal == EDangoBrawlLevelState.Locked;

	public int RetryCount => RetryCountInternal;

	public bool IsNew { get; set; }

	public bool IsLast { get; set; }

	public int Id => ConfigId;

	public bool IsNormalMode => Mode == EDangoBrawlLevelMode.Normal;

	public EDangoBrawlLevelMode Mode
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return (EDangoBrawlLevelMode)0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return (EDangoBrawlLevelMode)valueOrDefault.Mode;
		}
	}

	public EDangoBrawlLevelBgStyle BgStyle
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return (EDangoBrawlLevelBgStyle)0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return (EDangoBrawlLevelBgStyle)valueOrDefault.BgStyle;
		}
	}

	public int MaxRetryCount
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.HpCount;
		}
	}

	public int WinCount
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.WinCount;
		}
	}

	public int AdditionRound
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.AdditionRound;
		}
	}

	public string SimpleName
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SimpleName;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string Name
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string Icon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string SelIcon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SelIcon;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string Desc
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string BgNumIcon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.BgNumIcon;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string EnvironmentDesc
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.EnvirDesc;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string PassConditionDesc
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.PassCondDesc;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string UnlockConditionDesc
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.UnlockCondDesc;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public int FirstClearDropId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.FirstClearDropId;
		}
	}

	public int FirstUnlockRoleId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.UnlockRoleId(0);
		}
	}

	public int[] UnlockRoleIdList
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.GetUnlockRoleIdArray();
			}
			if (obj == null)
			{
				obj = Array.Empty<int>();
			}
			return (int[])obj;
		}
	}

	public int DefaultRoleId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.DefaultRoleId;
		}
	}

	public string AdventureLeftIcon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.AdventureRoleIcon1;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string AdventureRightIcon
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.AdventureRoleIcon2;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string FirstSpineAtlasPath
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (config.HasValue)
			{
				DangoBrawlChallenge value = config.Value;
				if (value.SpineAtlasPathsLength > 0)
				{
					value = config.Value;
					return value.SpineAtlasPaths(0) ?? "";
				}
			}
			return "";
		}
	}

	public string FirstSpineSkeletonDataPath
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (config.HasValue)
			{
				DangoBrawlChallenge value = config.Value;
				if (value.SpineSkeletonDataPathsLength > 0)
				{
					value = config.Value;
					return value.SpineSkeletonDataPaths(0) ?? "";
				}
			}
			return "";
		}
	}

	public string SecondSpineAtlasPath
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (config.HasValue)
			{
				DangoBrawlChallenge value = config.Value;
				if (value.SpineAtlasPathsLength > 1)
				{
					value = config.Value;
					return value.SpineAtlasPaths(1) ?? "";
				}
			}
			return "";
		}
	}

	public string SecondSpineSkeletonDataPath
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (config.HasValue)
			{
				DangoBrawlChallenge value = config.Value;
				if (value.SpineSkeletonDataPathsLength > 1)
				{
					value = config.Value;
					return value.SpineSkeletonDataPaths(1) ?? "";
				}
			}
			return "";
		}
	}

	public string FirstSpineAnim
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SpineNormalAnims(0);
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string FirstSpineLoopAnim
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SpineLoopAnims(0);
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string SecondSpineAnim
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SpineNormalAnims(1);
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string SecondSpineLoopAnim
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlChallenge valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.SpineLoopAnims(1);
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public DangoBrawlLevelData(int configId)
	{
		ConfigId = configId;
	}

	private Nullable GetConfig()
	{
		return DangoBrawlConfig.Instance.GetChallengeConfigById(ConfigId);
	}

	public void UpdateData(DangoBrawlChallengeInfo data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		DangoBrawlChallengeState state = data.State;
		StateInternal = (int)state switch
		{
			0 => EDangoBrawlLevelState.Locked, 
			1 => EDangoBrawlLevelState.Unlocked, 
			2 => EDangoBrawlLevelState.Passed, 
			_ => EDangoBrawlLevelState.Locked, 
		};
		RetryCountInternal = data.RetryCount;
	}
}
