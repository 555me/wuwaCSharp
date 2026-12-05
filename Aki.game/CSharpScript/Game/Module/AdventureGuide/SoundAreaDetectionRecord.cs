using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.AdventureGuide;

public class SoundAreaDetectionRecord
{
	public ESoundAreaDataType? Type;

	public DungeonDetectionRecord? DungeonDetectionRecord;

	public SilentAreaDetectionRecord? SilentAreaDetectionRecord;

	public Nullable Conf
	{
		get
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				Nullable val2 = DungeonDetectionRecord?.Conf;
				if (!val2.HasValue)
				{
					return null;
				}
				return OneOf<DungeonDetection, SilentAreaDetection>.op_Implicit(val2.GetValueOrDefault());
			}
			case ESoundAreaDataType.SilentArea:
			{
				Nullable val = SilentAreaDetectionRecord?.Conf;
				if (!val.HasValue)
				{
					return null;
				}
				return OneOf<DungeonDetection, SilentAreaDetection>.op_Implicit(val.GetValueOrDefault());
			}
			default:
				return null;
			}
		}
	}

	public string Name
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.Name;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.Name;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string BigIcon
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.BigIcon;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.BigIcon;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string LockBigIcon
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.LockBigIcon;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.LockBigIcon;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string AttributesDescriptionUnlock
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.AttributesDescriptionUnlock;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.AttributesDescriptionUnlock;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string InstanceSubTypeDescription
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.InstanceSubTypeDescription;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.InstanceSubTypeDescription;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string LeftBgSprite
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.LeftBgSprite;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.LeftBgSprite;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string RightBgSprite
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.RightBgSprite;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.RightBgSprite;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public string LeftBgTexture
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.LeftBgTexture;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				return (string)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.LeftBgTexture;
				}
				if (obj == null)
				{
					obj = "";
				}
				return (string)obj;
			}
			default:
				return "";
			}
		}
	}

	public int DetectionTitlePanel
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.DetectionTitlePanel;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.DetectionTitlePanel;
			}
			default:
				return 0;
			}
		}
	}

	public int[] PhantomId
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.PhantomId();
				}
				if (obj2 == null)
				{
					obj2 = Array.Empty<int>();
				}
				return (int[])obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.PhantomId();
				}
				if (obj == null)
				{
					obj = Array.Empty<int>();
				}
				return (int[])obj;
			}
			default:
				return Array.Empty<int>();
			}
		}
	}

	public int LockCon
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.LockCon;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.LockCon;
			}
			default:
				return 0;
			}
		}
	}

	public int PeriodicityChallengeType
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.PeriodicityChallengeType;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.PeriodicityChallengeType;
			}
			default:
				return 0;
			}
		}
	}

	public int Secondary
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.Secondary;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.Secondary;
			}
			default:
				return 0;
			}
		}
	}

	public bool? IsLock => Type switch
	{
		ESoundAreaDataType.Dungeon => DungeonDetectionRecord?.IsLock, 
		ESoundAreaDataType.SilentArea => SilentAreaDetectionRecord?.IsLock, 
		_ => false, 
	};

	public int Id
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.Id;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.Id;
			}
			default:
				return 0;
			}
		}
	}

	public int PreOpenId
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.PreOpenId;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.PreOpenId;
			}
			default:
				return 0;
			}
		}
	}

	public int SortId
	{
		get
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				if (dungeonDetectionRecord == null)
				{
					return 0;
				}
				DungeonDetection conf2 = dungeonDetectionRecord.Conf;
				return conf2.SortId;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					return 0;
				}
				SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
				return conf.SortId;
			}
			default:
				return 0;
			}
		}
	}

	public Dictionary<int, int> ShowRewardMap
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.ShowRewardMap();
				}
				if (obj2 == null)
				{
					obj2 = new Dictionary<int, int>();
				}
				return (Dictionary<int, int>)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.ShowRewardMap();
				}
				if (obj == null)
				{
					obj = new Dictionary<int, int>();
				}
				return (Dictionary<int, int>)obj;
			}
			default:
				return new Dictionary<int, int>();
			}
		}
	}

	public Dictionary<int, int> ShowRewardMapCalabash
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.ShowRewardMapCalabash();
				}
				if (obj2 == null)
				{
					obj2 = new Dictionary<int, int>();
				}
				return (Dictionary<int, int>)obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.ShowRewardMapCalabash();
				}
				if (obj == null)
				{
					obj = new Dictionary<int, int>();
				}
				return (Dictionary<int, int>)obj;
			}
			default:
				return new Dictionary<int, int>();
			}
		}
	}

	public int[] PhantomFetterGroup
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.PhantomFetterGroup();
				}
				if (obj2 == null)
				{
					obj2 = Array.Empty<int>();
				}
				return (int[])obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.PhantomFetterGroup();
				}
				if (obj == null)
				{
					obj = Array.Empty<int>();
				}
				return (int[])obj;
			}
			default:
				return Array.Empty<int>();
			}
		}
	}

	public int[] WeaponFetterGroup
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			switch (Type)
			{
			case ESoundAreaDataType.Dungeon:
			{
				DungeonDetectionRecord? dungeonDetectionRecord = DungeonDetectionRecord;
				object obj2;
				if (dungeonDetectionRecord == null)
				{
					obj2 = null;
				}
				else
				{
					DungeonDetection conf2 = dungeonDetectionRecord.Conf;
					obj2 = conf2.WeaponFetterGroup();
				}
				if (obj2 == null)
				{
					obj2 = Array.Empty<int>();
				}
				return (int[])obj2;
			}
			case ESoundAreaDataType.SilentArea:
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = SilentAreaDetectionRecord;
				object obj;
				if (silentAreaDetectionRecord == null)
				{
					obj = null;
				}
				else
				{
					SilentAreaDetection conf = silentAreaDetectionRecord.Conf;
					obj = conf.WeaponFetterGroup();
				}
				if (obj == null)
				{
					obj = Array.Empty<int>();
				}
				return (int[])obj;
			}
			default:
				return Array.Empty<int>();
			}
		}
	}

	public SoundAreaDetectionRecord(ESoundAreaDataType type, DungeonDetectionRecord? dungeonDetectionRecord = null, SilentAreaDetectionRecord? silentAreaDetectionRecord = null)
	{
		Type = type;
		DungeonDetectionRecord = dungeonDetectionRecord;
		SilentAreaDetectionRecord = silentAreaDetectionRecord;
	}

	public int GetTargetTowerDifficulty()
	{
		return AdventureDefine.periodicityChallengeTypeToTarget[(EPeriodicityChallengeType)PeriodicityChallengeType];
	}

	public bool GetTargetTowerIsUnlock()
	{
		int targetTowerDifficulty = GetTargetTowerDifficulty();
		if (targetTowerDifficulty <= 0)
		{
			return false;
		}
		if (targetTowerDifficulty - 1 <= 0)
		{
			return true;
		}
		return TowerModel.Instance.GetDifficultyIsClear(targetTowerDifficulty - 1);
	}
}
