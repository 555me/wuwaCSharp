using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

[Controller(0)]
public class CharacterLevelSeqController : ControllerBase
{
	private sealed class PrewarmEntry(string path)
	{
		public readonly string Path = path;

		public readonly HashSet<int> HandleIds = new HashSet<int>();

		public ULevelSequence? Sequence;

		public ALevelSequenceActor? Actor;

		public int LoadId;

		public int RequestVersion;

		public bool IsLoading;
	}

	[StaticVariableRuleIgnore]
	private static readonly Stat PrewarmStat;

	public const int INVALID_HANDLE_ID = 0;

	private const string PUT_REASON = "CharacterLevelSeqController.Destroy";

	private readonly Dictionary<int, string[]> ModelLevelSeqPathMap = new Dictionary<int, string[]>
	{
		{
			100005,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Sanhua/SC_Sanhua_Burst01.SC_Sanhua_Burst01" }
		},
		{
			100007,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Bailian/SC_Bailian_Burst01.SC_Bailian_Burst01" }
		},
		{
			100016,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Lingyang/SC_Lingyang_Burst01.SC_Lingyang_Burst01" }
		},
		{
			100028,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Zhezhi/SC_Zhezhi_Burst01.SC_Zhezhi_Burst01" }
		},
		{
			100029,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Youhu/SC_Youhu_Brust01.SC_Youhu_Brust01" }
		},
		{
			100033,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Kamola/SC_Kamola_Burst01.SC_Kamola_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/Kamola/SC_Kamola_Burst02.SC_Kamola_Burst02" }
		},
		{
			1000331,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Kamola/SC_KamolaMd20011_Burst01.SC_KamolaMd20011_Burst01" }
		},
		{
			100066,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/TaiDaoNv/SC_TaiDaoNv_Burst01.SC_TaiDaoNv_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/TaiDaoNv/SC_TaiDaoNv_Burst02.SC_TaiDaoNv_Burst02" }
		},
		{
			1000661,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/TaiDaoNv/SC_TaiDaoNv_Burst01_20011.SC_TaiDaoNv_Burst01_20011", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/TaiDaoNv/SC_TaiDaoNv_Burst02_20011.SC_TaiDaoNv_Burst02_20011" }
		},
		{
			100065,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_4/Luosela/SC_Luosela_Burst01.SC_Luosela_Burst01" }
		},
		{
			100070,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/Suisui/SC_Suisui_Burst01.SC_Suisui_Burst01" }
		},
		{
			100002,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Maxiaofang/SC_Maxiaofang_Brust01.SC_Maxiaofang_Brust01" }
		},
		{
			100008,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Anke/SC_Anke_Burst01.SC_Anke_Burst01" }
		},
		{
			100012,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Baer/SC_Baer_Burst01.SC_Baer_Burst01" }
		},
		{
			100027,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Changli/SC_Changli_Burst01.SC_Changli_Burst01" }
		},
		{
			100034,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Bulante/SC_Bulante_Burst01.SC_Bulante_Burst01" }
		},
		{
			100044,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_4/Lupa/SC_Lupa_Burst01.SC_Lupa_Burst01" }
		},
		{
			100051,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_7/Jiabeilina/SC_Jiabeilina_Burst01.SC_Jiabeilina_Burst01" }
		},
		{
			100054,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_0/Mone/SC_Mone_Burst01.SC_Mone_Burst01" }
		},
		{
			1000541,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_0/Mone/SC_Mone_Burst01_Md20011.SC_Mone_Burst01_Md20011" }
		},
		{
			100057,
			new string[4] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_1/Aimisi/SC_Aimisi_Burst01.SC_Aimisi_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_1/Aimisi/SC_Aimisi_Burst02.SC_Aimisi_Burst02", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_1/Aimisi/SC_Aimisi_Skill04.SC_Aimisi_Skill04", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_1/Aimisi/SC_Aimisi_Skill03.SC_Aimisi_Skill03" }
		},
		{
			100062,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/Daniya/SC_Daniya_Burst01.SC_Daniya_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_3/Daniya/SC_Daniya_Burst02.SC_Daniya_Burst02" }
		},
		{
			100073,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_6/Jingran/SC_Jingran_Burst01.SC_Jingran_Burst01" }
		},
		{
			100082,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/4X/4_0/anna/SC_Anna_Burst01.SC_Anna_Burst01" }
		},
		{
			100011,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Kakaluo/SC_Kakaluo_Burst01.SC_Kakaluo_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/Kakaluo/SC_Kakaluo_Burst02.SC_Kakaluo_Burst02" }
		},
		{
			100017,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/YinLin/SC_YinLin_Burst01.SC_YinLin_Burst01" }
		},
		{
			100019,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Yuanwu/SC_Yuanwu_Burst01.SC_Yuanwu_Burst01" }
		},
		{
			100020,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Jinxi/SC_Jinxi_Brust01.SC_Jinxi_Brust01" }
		},
		{
			1000201,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Jinxi/SC_Jinxi_Brust01_Md20011.SC_Jinxi_Brust01_Md20011" }
		},
		{
			100026,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Xiangliyao/SC_Xiangliyao_Burst01.SC_Xiangliyao_Burst01" }
		},
		{
			100046,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_6/Aogusita/SC_Aaogusita_Burst_Attack06.SC_Aaogusita_Burst_Attack06", "/Game/Aki/Character/SequenceCamera/Fight/2X/2_6/Aogusita/SC_Aogusita_Burst01_1.SC_Aogusita_Burst01_1" }
		},
		{
			100050,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_8/Buling/SC_Buling_Burst01.SC_Buling_Burst01" }
		},
		{
			100063,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_4/Rebecca/SC_Rebecca_Burst01.SC_Rebecca_Burst01" }
		},
		{
			100067,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/ThunderNanzhu/SC_ThunderNanzhu_Burst01.SC_ThunderNanzhu_Burst01" }
		},
		{
			1000671,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/ThunderNanzhu/SC_ThunderNanzhu_Burst01_Md20011.SC_ThunderNanzhu_Burst01_Md20011" }
		},
		{
			100068,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/ThunderNvzhu/SC_ThunderNVzhu_Burst01.SC_ThunderNVzhu_Burst01" }
		},
		{
			1000681,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/ThunderNvzhu/SC_ThunderNVzhu_Burst01_Md20011.SC_ThunderNVzhu_Burst01_Md20011" }
		},
		{
			100071,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_7/ShenXin/SC_ShenXin_Burst01.SC_ShenXin_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_7/ShenXin/SC_ShenXin_Burst02.SC_ShenXin_Burst02" }
		},
		{
			100074,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_7/SuoMing/SC_SuoMing_Burst01.SC_SuoMing_Burst01" }
		},
		{
			100001,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Yangyang/SC_YangYang_Brust01.SC_YangYang_Brust01", "/Game/Aki/Character/SequenceCamera/Fight/Yangyang/SC_YangYang_BrustQTE.SC_YangYang_BrustQTE" }
		},
		{
			100013,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Qiushui/SC_Qiushui_Burst01.SC_Qiushui_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/Qiushui/SC_Qiushui_BurstR.SC_Qiushui_BurstR" }
		},
		{
			100014,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Jiyan/SC_Jiyan_Burst01.SC_Jiyan_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/Jiyan/SC_Jiyan_Burst04.SC_Jiyan_Burst04" }
		},
		{
			100024,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Jianxin/SC_Jianxin_Burst01.SC_Jianxin_Burst01" }
		},
		{
			100036,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/WindNanzhu/SC_WindNanzhu_Burst01.SC_WindNanzhu_Burst01" }
		},
		{
			1000361,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/WindNanzhu/SC_WindNanzhu_Burst01_Md20011.SC_WindNanzhu_Burst01_Md20011" }
		},
		{
			100040,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Xiakong/SC_Xiakong_Burst01.SC_Xiakong_Burst01" }
		},
		{
			100042,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/WindNvzhu/SC_WindNvzhu_Burst01.SC_WindNvzhu_Burst01" }
		},
		{
			1000421,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/WindNvzhu/SC_WindNvzhu_Burst01_Md20011.SC_WindNvzhu_Burst01_Md20011" }
		},
		{
			100038,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_4/Katixiya/SC_Katixiya_Burst01.SC_Katixiya_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/2X/2_4/Fuludelisi/SC_Fuludelisi_Burst02.SC_Fuludelisi_Burst02" }
		},
		{
			100049,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_6/Younuo/SC_Younuo_Burst01.SC_Younuo_Burst01" }
		},
		{
			100145,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_7/Qiuyuan/SC_Qiuyuan_Burst01.SC_Qiuyuan_Burst01" }
		},
		{
			100061,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_2/xigelika/SC_xigelika_burst.SC_xigelika_burst" }
		},
		{
			10011413,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_6/Qingxiao/SC_Qingxiao_Burst01.SC_Qingxiao_Burst01" }
		},
		{
			100004,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/PlayerMale/SC_PlayerMale_Burst01.SC_PlayerMale_Burst01" }
		},
		{
			1000041,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/PlayerMale/SC_PlayerMale_Burst01_Md20011.SC_PlayerMale_Burst01_Md20011" }
		},
		{
			100006,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Nvzhu/SC_PlayerFemale_Burst01.SC_PlayerFemale_Burst01" }
		},
		{
			1000061,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Nvzhu/SC_PlayerFemale_Burst01_Md20011.SC_PlayerFemale_Burst01_Md20011" }
		},
		{
			100003,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Jueyuan/SC_JueYuan_Brust01.SC_JueYuan_Brust01" }
		},
		{
			100030,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Dengdeng/SC_Dengdeng_Burst01.SC_Dengdeng_Burst01" }
		},
		{
			100023,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/Shouanren/SC_Shouanren_Burst01.SC_Shouanren_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/Shouanren/SC_Shouanren_Burst02.SC_Shouanren_Burst02" }
		},
		{
			100035,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Feibi/SC_Feibi_Burst02.SC_Feibi_Burst02" }
		},
		{
			100043,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Zanni/SC_Zanni_Burst01.SC_Zanni_Burst01" }
		},
		{
			1000431,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Zanni/SC_Zanni_Burst01_Md20011.SC_Zanni_Burst01_Md20011" }
		},
		{
			100052,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_8/Qianxia/SC_Qianxia_Burst01.SC_Qianxia_Burst01" }
		},
		{
			1000521,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_8/Qianxia/SC_Qianxia_Burst01_20011.SC_Qianxia_Burst01_20011" }
		},
		{
			100053,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_0/Linnaea/SC_Linnaea_Burst01.SC_Linnaea_Burst01" }
		},
		{
			1000531,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_0/Linnaea/SC_Linnaea_Burst01_20011.SC_Linnaea_Burst01_20011" }
		},
		{
			100056,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_1/Luhesi/SC_Luhesi_Burst01.SC_Luhesi_Burst01" }
		},
		{
			100064,
			new string[2] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_4/Lucy/SC_Lucy_Burst01.SC_Lucy_Burst01", "/Game/Aki/Character/SequenceCamera/Fight/3X/3_4/Lucy/SC_Lucy_Burst01_Ex.SC_Lucy_Burst01_Ex" }
		},
		{
			100146,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_8/Burst01.Burst01" }
		},
		{
			100081,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/4X/4_0/Luxier/SC_Luxier_Burst01.SC_Luxier_Burst01" }
		},
		{
			100009,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Taohua/SC_Taohua_Burst01.SC_Taohua_Burst01" }
		},
		{
			100010,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Micai/SC_Micai_Brust01.SC_Micai_Brust01" }
		},
		{
			100015,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Chun/SC_Chun_Burst01.SC_Chun_Burst01" }
		},
		{
			100021,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/DarkNvzhu/SC_DarkNvzhu_Burst01.SC_DarkNvzhu_Burst01" }
		},
		{
			1000211,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/DarkNvzhu/SC_DarkNvzhu_Burst01_Md20011.SC_DarkNvzhu_Burst01_Md20011" }
		},
		{
			100022,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/DarkNanzhu/SC_DarkNanzhu_Burst01.SC_DarkNanzhu_Burst01" }
		},
		{
			1000221,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/DarkNanzhu/SC_DarkNanzhu_Burst01_Md20011.SC_DarkNanzhu_Burst01_Md20011" }
		},
		{
			100032,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/Luokeke/SC_Luokeke_Brust01.SC_Luokeke_Brust01" }
		},
		{
			100037,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_2/Kanteleila/SC_Kanteleila_Burst01.SC_Kanteleila_Burst01" }
		},
		{
			100018,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/2X/2_5/Fuluoluo/SC_Fuluoluo_Burst01.SC_Fuluoluo_Burst01" }
		},
		{
			100069,
			new string[1] { "/Game/Aki/Character/SequenceCamera/Fight/3X/3_5/yangyang/SC_SPyangyang_Burst01.SC_SPyangyang_Burst01" }
		}
	};

	private readonly Dictionary<string, PrewarmEntry> EntryMap = new Dictionary<string, PrewarmEntry>();

	private readonly Dictionary<int, PrewarmEntry> HandleMap = new Dictionary<int, PrewarmEntry>();

	private int HandleIdGenerator;

	private static CharacterLevelSeqController? _Instance;

	public bool IsEnablePrewarm { get; set; } = true;

	public static CharacterLevelSeqController Instance => _Instance;

	public IReadOnlyList<string> FindLevelSeqPaths(int modelId)
	{
		if (!ModelLevelSeqPathMap.TryGetValue(modelId, out string[] value))
		{
			return Array.Empty<string>();
		}
		return value;
	}

	public int Prewarm(string? path)
	{
		if (!IsEnablePrewarm)
		{
			return 0;
		}
		if (path == null)
		{
			return 0;
		}
		if (!EntryMap.TryGetValue(path, out PrewarmEntry value))
		{
			value = new PrewarmEntry(path);
			EntryMap[path] = value;
			StartPrewarm(value);
		}
		int num = ++HandleIdGenerator;
		value.HandleIds.Add(num);
		HandleMap[num] = value;
		return num;
	}

	public void CancelPrewarm(int handleId)
	{
		if (HandleMap.Remove(handleId, out PrewarmEntry value))
		{
			value.HandleIds.Remove(handleId);
			if (value.HandleIds.Count == 0)
			{
				Destroy(value);
			}
		}
	}

	public ALevelSequenceActor? TakeLevelSeqActor(ULevelSequence? sequence)
	{
		if (!IsEnablePrewarm)
		{
			return null;
		}
		if (sequence == null || !((UnrealObject)sequence).IsValid())
		{
			return null;
		}
		foreach (PrewarmEntry value in EntryMap.Values)
		{
			if (value.Actor == null || value.Sequence != sequence)
			{
				continue;
			}
			ALevelSequenceActor actor = value.Actor;
			value.Actor = null;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				ULevelSequencePlayer sequencePlayer = actor.SequencePlayer;
				if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Path", value.Path);
					buffer[1] = ("缓存actor数量", actor.SequencePlayer.GetResidentCount());
					instance.Info((ELogModule)35, (ELogAuthor)17, "[CharacterLevelSeq]取走预热LevelSequence", (ReadOnlySpan<(string, object)>)buffer);
					return actor;
				}
			}
			return null;
		}
		return null;
	}

	public void RePrewarm(ULevelSequence? sequence)
	{
		if (sequence == null || !((UnrealObject)sequence).IsValid())
		{
			return;
		}
		foreach (PrewarmEntry value in EntryMap.Values)
		{
			if (value.Sequence == sequence)
			{
				RePrewarmEntry(value);
				break;
			}
		}
	}

	public static bool IsPrewarmPlaybackSettings(bool disableMovementInput, bool disableLookAtInput)
	{
		return disableMovementInput & disableLookAtInput;
	}

	private void RePrewarmEntry(PrewarmEntry entry)
	{
		if (!IsEnablePrewarm || entry.HandleIds.Count == 0 || entry.IsLoading)
		{
			return;
		}
		ALevelSequenceActor? actor = entry.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "[CharacterLevelSeq]重新预热LevelSequence", new ReadOnlySpan<(string, object)>(("Path", (object)entry.Path)));
			ULevelSequence? sequence = entry.Sequence;
			if (sequence != null && ((UnrealObject)sequence).IsValid())
			{
				entry.Actor = CreateActor(entry.Sequence);
				return;
			}
			entry.Sequence = null;
			StartPrewarm(entry);
		}
	}

	private void StartPrewarm(PrewarmEntry entry)
	{
		if (!IsEnablePrewarm)
		{
			return;
		}
		entry.IsLoading = true;
		entry.LoadId = 0;
		int version = ++entry.RequestVersion;
		int loadId = ResourceSystem.Instance.LoadAsync<ULevelSequence>(entry.Path, (Action<ULevelSequence, string>)((ULevelSequence? sequence, string _) =>
		{
			if (EntryMap.TryGetValue(entry.Path, out PrewarmEntry value) && value == entry && entry.RequestVersion == version)
			{
				entry.IsLoading = false;
				entry.LoadId = 0;
				entry.RequestVersion++;
				if (sequence == null || !((UnrealObject)sequence).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "[CharacterLevelSeq]预热加载LevelSequence失败", new ReadOnlySpan<(string, object)>(("Path", (object)entry.Path)));
				}
				else
				{
					entry.Sequence = sequence;
					entry.Actor = CreateActor(sequence);
					Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "[CharacterLevelSeq]预热加载LevelSequence", new ReadOnlySpan<(string, object)>(("Path", (object)entry.Path)));
				}
			}
		}), 100, "js_undefined");
		if (entry.IsLoading && entry.RequestVersion == version)
		{
			entry.LoadId = loadId;
		}
	}

	private static ALevelSequenceActor? CreateActor(ULevelSequence sequence)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null, false);
		ALevelSequenceActor val2 = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
		if (val2 == null)
		{
			return null;
		}
		FMovieSceneSequencePlaybackSettings val3 = new FMovieSceneSequencePlaybackSettings();
		val3.bDisableMovementInput = true;
		val3.bDisableLookAtInput = true;
		val2.PlaybackSettings = val3;
		val2.SetSequence(sequence);
		val2.SequencePlayer.RequestFirstFramePrewarm();
		return val2;
	}

	private void Destroy(PrewarmEntry entry)
	{
		EntryMap.Remove(entry.Path);
		foreach (int handleId in entry.HandleIds)
		{
			HandleMap.Remove(handleId);
		}
		entry.HandleIds.Clear();
		if (entry.IsLoading && entry.LoadId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(entry.LoadId);
		}
		entry.IsLoading = false;
		entry.LoadId = 0;
		entry.RequestVersion++;
		ALevelSequenceActor? actor = entry.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			entry.Actor.SequencePlayer.CancelPreparation();
			ActorSystem.Instance.Put("CharacterLevelSeqController.Destroy", (AActor)(object)entry.Actor, (TClearFunction)null);
		}
		entry.Actor = null;
		entry.Sequence = null;
		Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "[CharacterLevelSeq]清理预热LevelSequence", new ReadOnlySpan<(string, object)>(("Path", (object)entry.Path)));
	}

	protected override bool OnClear()
	{
		List<PrewarmEntry> list = new List<PrewarmEntry>(EntryMap.Count);
		foreach (PrewarmEntry value in EntryMap.Values)
		{
			list.Add(value);
		}
		foreach (PrewarmEntry item in list)
		{
			Destroy(item);
		}
		EntryMap.Clear();
		HandleMap.Clear();
		return true;
	}

	public static CharacterLevelSeqController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CharacterLevelSeqController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CharacterLevelSeqController()
	{
		PrewarmStat = Stat.Create("CharacterLevelSeq.Prewarm", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
