using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public static class IActionDefine
{
	public static readonly IReadOnlyDictionary<string, string> logLevelConfig = new Dictionary<string, string>
	{
		["Info"] = "提示",
		["Warn"] = "警告",
		["Error"] = "错误"
	};

	public static readonly IReadOnlyDictionary<string, string> actorStateConfig = new Dictionary<string, string>
	{
		["Idle"] = "待机",
		["Open"] = "打开",
		["Close"] = "关闭"
	};

	public static readonly IReadOnlyDictionary<string, string> cameraModeConfig = new Dictionary<string, string>
	{
		["Drama"] = "剧情相机",
		["Follow"] = "跟随",
		["FollowDrama"] = "跟随相机剧情模式"
	};

	public static readonly IReadOnlyDictionary<string, string> plotModeConfig = new Dictionary<string, string>
	{
		["LevelA"] = "A级演出",
		["LevelB"] = "B级演出",
		["LevelC"] = "C级演出",
		["LevelD"] = "D级演出",
		["SystemViewText"] = "界面文本",
		["Prompt"] = "头像浮框",
		["Reigns"] = "王权玩法",
		["PhoneMessage"] = "手机短信",
		["Avg"] = "弹珠AVG",
		["ControlEntity"] = "实体控制",
		["VisualNovel"] = "AVG视觉小说"
	};

	public static readonly IReadOnlyDictionary<string, string> cameraBindModeConfig = new Dictionary<string, string>
	{
		["One"] = "1角色",
		["Two"] = "2角色",
		["Three"] = "3角色",
		["None"] = "无"
	};

	public static readonly IReadOnlyDictionary<string, string> cameraTypeConfig = new Dictionary<string, string>
	{
		["CS"] = "特写",
		["MS"] = "中景",
		["WS"] = "远景",
		["None"] = "无"
	};

	public static readonly IReadOnlyDictionary<string, string> calOpTypeConfig = new Dictionary<string, string>
	{
		["Add"] = "+",
		["Sub"] = "-",
		["Mut"] = "×",
		["Div"] = "÷"
	};

	public static readonly IReadOnlyDictionary<string, string> compareTypeConfig = new Dictionary<string, string>
	{
		["Ge"] = ">=",
		["Gt"] = ">",
		["Le"] = "<=",
		["Lt"] = "<",
		["Eq"] = "==",
		["Ne"] = "!="
	};

	public static readonly IReadOnlyDictionary<string, string> logicOpTypeConfig = new Dictionary<string, string>
	{
		["And"] = "与",
		["Or"] = "或"
	};

	public static readonly IReadOnlyDictionary<string, Dictionary<string, string>> entityStateConfig = new Dictionary<string, Dictionary<string, string>>
	{
		["激活态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活"
		},
		["完成态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成"
		},
		["失败态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成",
			["失败"] = "关卡.Common.状态.失败"
		},
		["封锁态"] = new Dictionary<string, string>
		{
			["封锁"] = "关卡.Common.状态.封锁",
			["解锁"] = "关卡.Common.状态.解锁",
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成"
		},
		["状态型打击机关"] = new Dictionary<string, string>
		{
			["状态1"] = "关卡.打击机关.状态1",
			["状态5"] = "关卡.打击机关.状态5",
			["完成"] = "关卡.Common.状态.完成",
			["已废弃状态2"] = "关卡.打击机关.状态2",
			["已废弃状态3"] = "关卡.打击机关.状态3",
			["已废弃状态4"] = "关卡.打击机关.状态4",
			["已废弃状态6"] = "关卡.打击机关.状态6",
			["已废弃状态7"] = "关卡.打击机关.状态7",
			["已废弃初始状态"] = "关卡.打击机关.初始状态",
			["已废弃完成状态"] = "关卡.打击机关.完成状态"
		},
		["打击机关组"] = new Dictionary<string, string>
		{
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成"
		},
		["射击靶"] = new Dictionary<string, string>
		{
			["数字状态1"] = "关卡.射击靶.状态1",
			["数字状态2"] = "关卡.射击靶.状态2",
			["数字状态3"] = "关卡.射击靶.状态3",
			["数字状态4"] = "关卡.射击靶.状态4",
			["完成状态"] = "关卡.射击靶.状态5",
			["禁止状态"] = "关卡.射击靶.状态6",
			["初始状态"] = "关卡.射击靶.状态7",
			["禁止射击"] = "关卡.射击靶.禁止射击",
			["允许射击"] = "关卡.射击靶.允许射击",
			["完成射击"] = "关卡.射击靶.完成射击"
		},
		["射击靶组"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成"
		},
		["鲸鱼冰面"] = new Dictionary<string, string>
		{
			["初始状态"] = "关卡.鲸鱼冰面.初始状态",
			["战斗状态1"] = "关卡.鲸鱼冰面.战斗状态1",
			["战斗状态2"] = "关卡.鲸鱼冰面.战斗状态2",
			["战斗状态3"] = "关卡.鲸鱼冰面.战斗状态3",
			["结束状态"] = "关卡.鲸鱼冰面.结束状态"
		},
		["多层电梯"] = new Dictionary<string, string>
		{
			["上升"] = "关卡.电梯.上升",
			["下降"] = "关卡.电梯.下降",
			["停靠"] = "关卡.电梯.停靠"
		},
		["声弦"] = new Dictionary<string, string>
		{
			["隐藏"] = "关卡.声弦.隐藏",
			["常驻"] = "关卡.声弦.常驻",
			["收缩"] = "关卡.声弦.收缩",
			["爆炸"] = "关卡.声弦.爆炸",
			["锁定"] = "关卡.Common.状态.锁定"
		},
		["无音区"] = new Dictionary<string, string>
		{
			["沉寂"] = "关卡.无音区.沉寂",
			["激活"] = "关卡.无音区.激活",
			["净化"] = "关卡.无音区.净化"
		},
		["副本入口"] = new Dictionary<string, string>
		{
			["可解锁"] = "物体.物体阶段.可解锁",
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["交互中"] = "关卡.Common.状态.交互中"
		},
		["二态电压"] = new Dictionary<string, string>
		{
			["高压"] = "关卡.Common.状态.高压",
			["低压"] = "关卡.Common.状态.低压"
		},
		["中枢乐器"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["一阶段"] = "关卡.中枢乐器.状态.一阶段",
			["二阶段"] = "关卡.中枢乐器.状态.二阶段",
			["三阶段"] = "关卡.中枢乐器.状态.三阶段",
			["四阶段"] = "关卡.中枢乐器.状态.四阶段",
			["五阶段"] = "关卡.中枢乐器.状态.五阶段"
		},
		["物体阶段"] = new Dictionary<string, string>
		{
			["完整"] = "物体.物体阶段.完整",
			["轻微破损"] = "物体.物体阶段.轻微破损",
			["严重破损"] = "物体.物体阶段.严重破损",
			["完全破坏"] = "物体.物体阶段.完全破坏"
		},
		["时间回放"] = new Dictionary<string, string>
		{
			["状态1"] = "关卡.时间回放.状态1",
			["状态2"] = "关卡.时间回放.状态2",
			["状态3"] = "关卡.时间回放.状态3",
			["状态4"] = "关卡.时间回放.状态4",
			["状态5"] = "关卡.时间回放.状态5",
			["状态6"] = "关卡.时间回放.状态6",
			["状态7"] = "关卡.时间回放.状态7",
			["状态8"] = "关卡.时间回放.状态8",
			["状态9"] = "关卡.时间回放.状态9",
			["状态10"] = "关卡.时间回放.状态10",
			["占位"] = "关卡.时间回放.占位"
		},
		["场景交互"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["交互中"] = "关卡.Common.状态.场景物件交互中"
		},
		["屏障生成机关"] = new Dictionary<string, string>
		{
			["闭合"] = "关卡.屏障生成机关.闭合",
			["启动"] = "关卡.屏障生成机关.启动",
			["故障"] = "关卡.屏障生成机关.故障",
			["完成"] = "关卡.屏障生成机关.完成",
			["封锁"] = "关卡.屏障生成机关.封锁"
		},
		["LevelSeq标记"] = new Dictionary<string, string>
		{
			["标记A"] = "关卡.LevelSeq标记.标记A",
			["标记B"] = "关卡.LevelSeq标记.标记B",
			["标记C"] = "关卡.LevelSeq标记.标记C",
			["标记D"] = "关卡.LevelSeq标记.标记D",
			["标记E"] = "关卡.LevelSeq标记.标记E",
			["标记F"] = "关卡.LevelSeq标记.标记F",
			["标记G"] = "关卡.LevelSeq标记.标记G",
			["标记H"] = "关卡.LevelSeq标记.标记H",
			["标记I"] = "关卡.LevelSeq标记.标记I",
			["标记J"] = "关卡.LevelSeq标记.标记J",
			["标记K"] = "关卡.LevelSeq标记.标记K",
			["标记L"] = "关卡.LevelSeq标记.标记L",
			["标记M"] = "关卡.LevelSeq标记.标记M",
			["标记N"] = "关卡.LevelSeq标记.标记N",
			["标记O"] = "关卡.LevelSeq标记.标记O",
			["标记P"] = "关卡.LevelSeq标记.标记P",
			["标记Q"] = "关卡.LevelSeq标记.标记Q",
			["标记R"] = "关卡.LevelSeq标记.标记R",
			["标记S"] = "关卡.LevelSeq标记.标记S",
			["标记T"] = "关卡.LevelSeq标记.标记T",
			["标记U"] = "关卡.LevelSeq标记.标记U",
			["标记V"] = "关卡.LevelSeq标记.标记V",
			["标记W"] = "关卡.LevelSeq标记.标记W",
			["标记X"] = "关卡.LevelSeq标记.标记X",
			["标记Y"] = "关卡.LevelSeq标记.标记Y",
			["标记Z"] = "关卡.LevelSeq标记.标记Z"
		},
		["黑海岸时针石柱"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.黑海岸时针石柱.常态",
			["可激活"] = "关卡.黑海岸时针石柱.可激活",
			["激活"] = "关卡.黑海岸时针石柱.激活",
			["完成"] = "关卡.黑海岸时针石柱.完成"
		},
		["采集物底座"] = new Dictionary<string, string>
		{
			["未采集"] = "关卡.采集物底座.未采集",
			["完全采集"] = "关卡.采集物底座.完全采集"
		},
		["Npc生态事件"] = new Dictionary<string, string>
		{
			["事件1"] = "关卡.Npc生态事件.事件1",
			["事件2"] = "关卡.Npc生态事件.事件2",
			["事件3"] = "关卡.Npc生态事件.事件3",
			["事件4"] = "关卡.Npc生态事件.事件4",
			["事件5"] = "关卡.Npc生态事件.事件5",
			["事件6"] = "关卡.Npc生态事件.事件6",
			["事件7"] = "关卡.Npc生态事件.事件7",
			["事件8"] = "关卡.Npc生态事件.事件8"
		},
		["踩踏机关"] = new Dictionary<string, string>
		{
			["顶部"] = "关卡.踩踏机关.顶部",
			["下降中"] = "关卡.踩踏机关.下降中",
			["上升中"] = "关卡.踩踏机关.上升中",
			["底部"] = "关卡.踩踏机关.底部"
		},
		["传送门"] = new Dictionary<string, string>
		{
			["闲置"] = "关卡.传送门.闲置",
			["激活"] = "关卡.传送门.激活",
			["传送中"] = "关卡.传送门.传送中",
			["传送完成"] = "关卡.传送门.传送完成"
		},
		["黑石囚笼"] = new Dictionary<string, string>
		{
			["完整"] = "关卡.黑石囚笼.完整",
			["破损一阶段"] = "关卡.黑石囚笼.破损.一阶段",
			["破损二阶段"] = "关卡.黑石囚笼.破损.二阶段",
			["破损三阶段"] = "关卡.黑石囚笼.破损.三阶段",
			["完全破坏"] = "关卡.黑石囚笼.完全破坏"
		},
		["乘霄山光线传导机关"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["准备中"] = "关卡.Common.状态.准备中",
			["完成"] = "关卡.Common.状态.完成"
		},
		["多层封锁态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["一层"] = "关卡.多层封锁.一层",
			["二层"] = "关卡.多层封锁.二层",
			["三层"] = "关卡.多层封锁.三层",
			["四层"] = "关卡.多层封锁.四层",
			["五层"] = "关卡.多层封锁.五层",
			["完成"] = "关卡.Common.状态.完成"
		},
		["多中间态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["中间态1"] = "关卡.打击机关.状态1",
			["中间态2"] = "关卡.打击机关.状态2",
			["中间态3"] = "关卡.打击机关.状态3",
			["中间态4"] = "关卡.打击机关.状态4",
			["中间态5"] = "关卡.打击机关.状态5",
			["中间态6"] = "关卡.打击机关.状态6",
			["完成"] = "关卡.Common.状态.完成"
		},
		["大个布偶坚固岩石"] = new Dictionary<string, string>
		{
			["状态1"] = "关卡.打击机关.状态1",
			["状态2"] = "关卡.打击机关.状态2",
			["状态3"] = "关卡.打击机关.状态3",
			["状态4"] = "关卡.打击机关.状态4",
			["状态5"] = "关卡.打击机关.状态5",
			["状态6"] = "关卡.打击机关.状态6"
		},
		["走图案玩法控制器"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.打击机关.状态1",
			["准备态"] = "关卡.打击机关.状态2",
			["激活态"] = "关卡.打击机关.状态3",
			["完成态"] = "关卡.打击机关.状态4",
			["回放态"] = "关卡.打击机关.状态5"
		},
		["档位控制"] = new Dictionary<string, string>
		{
			["停止"] = "关卡.档位控制.停止",
			["慢速"] = "关卡.档位控制.慢速",
			["快速"] = "关卡.档位控制.快速",
			["档位1"] = "关卡.档位控制.档位1",
			["档位2"] = "关卡.档位控制.档位2",
			["档位3"] = "关卡.档位控制.档位3",
			["档位4"] = "关卡.档位控制.档位4",
			["档位5"] = "关卡.档位控制.档位5"
		},
		["斩击状态"] = new Dictionary<string, string>
		{
			["激活"] = "关卡.Common.状态.激活",
			["封锁"] = "关卡.Common.状态.封锁",
			["完成"] = "关卡.Common.状态.完成",
			["失败"] = "关卡.Common.状态.失败"
		},
		["神王频率状态"] = new Dictionary<string, string>
		{
			["普通常态"] = "关卡.打击机关.状态1",
			["普通激活"] = "关卡.打击机关.状态2",
			["普通完成"] = "关卡.打击机关.状态3",
			["神王常态"] = "关卡.打击机关.状态4",
			["神王激活"] = "关卡.打击机关.状态5",
			["神王完成"] = "关卡.打击机关.状态6"
		},
		["呓语雕像状态"] = new Dictionary<string, string>
		{
			["完整状态"] = "关卡.打击机关.状态1",
			["破坏阶段1"] = "关卡.打击机关.状态2",
			["破坏阶段2"] = "关卡.打击机关.状态3",
			["破坏阶段3"] = "关卡.打击机关.状态4",
			["破坏阶段4"] = "关卡.打击机关.状态5"
		},
		["老虎机"] = new Dictionary<string, string>
		{
			["关闭"] = "关卡.老虎机.关闭",
			["开启"] = "关卡.老虎机.开启",
			["旋转状态1"] = "关卡.老虎机.旋转状态1",
			["旋转状态2"] = "关卡.老虎机.旋转状态2",
			["旋转状态3"] = "关卡.老虎机.旋转状态3",
			["旋转状态4"] = "关卡.老虎机.旋转状态4",
			["旋转状态5"] = "关卡.老虎机.旋转状态5",
			["旋转状态6"] = "关卡.老虎机.旋转状态6",
			["旋转状态7"] = "关卡.老虎机.旋转状态7",
			["旋转状态8"] = "关卡.老虎机.旋转状态8",
			["激活"] = "关卡.Common.状态.激活",
			["失败"] = "关卡.Common.状态.失败",
			["完成"] = "关卡.Common.状态.完成"
		},
		["音乐机关"] = new Dictionary<string, string>
		{
			["状态一"] = "关卡.Common.表现.音乐监听机关.状态一",
			["状态二"] = "关卡.Common.表现.音乐监听机关.状态二",
			["状态三"] = "关卡.Common.表现.音乐监听机关.状态三",
			["状态四"] = "关卡.Common.表现.音乐监听机关.状态四",
			["状态五"] = "关卡.Common.表现.音乐监听机关.状态五",
			["状态六"] = "关卡.Common.表现.音乐监听机关.状态六",
			["状态七"] = "关卡.Common.表现.音乐监听机关.状态七",
			["状态八"] = "关卡.Common.表现.音乐监听机关.状态八",
			["状态九"] = "关卡.Common.表现.音乐监听机关.状态九",
			["状态十"] = "关卡.Common.表现.音乐监听机关.状态十",
			["状态十一"] = "关卡.Common.表现.音乐监听机关.状态十一"
		},
		["死眼完成态"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.状态.常态",
			["激活"] = "关卡.Common.状态.激活",
			["完成"] = "关卡.Common.状态.完成",
			["死眼命中"] = "关卡.Common.状态.死眼命中"
		},
		["黑白洞状态"] = new Dictionary<string, string>
		{
			["黑洞"] = "关卡.黑白洞机关.黑洞",
			["白洞"] = "关卡.黑白洞机关.白洞"
		}
	};

	public static readonly IReadOnlyDictionary<string, Dictionary<string, string>> entityPrefabPerformanceConfig = new Dictionary<string, Dictionary<string, string>>
	{
		["副本入口"] = new Dictionary<string, string> { ["交互中"] = "关卡.Common.表现.交互中" },
		["反弹板"] = new Dictionary<string, string>
		{
			["隐藏特效"] = "关卡.Common.表现.隐藏",
			["激活特效"] = "关卡.Common.表现.激活"
		},
		["光线传导机关"] = new Dictionary<string, string>
		{
			["启动未连接"] = "关卡.Common.表现.光线传导机关.启动.未连接",
			["启动且被其他对象连接"] = "关卡.Common.表现.光线传导机关.启动.被连接",
			["启动且连接到其他对象"] = "关卡.Common.表现.光线传导机关.启动.连接到对象"
		},
		["音乐机关"] = new Dictionary<string, string>
		{
			["状态一"] = "关卡.Common.表现.音乐监听机关.状态一",
			["状态二"] = "关卡.Common.表现.音乐监听机关.状态二"
		},
		["量子门"] = new Dictionary<string, string>
		{
			["开碰撞"] = "关卡.Common.表现.量子门.开碰撞",
			["关碰撞"] = "关卡.Common.表现.量子门.关碰撞"
		},
		["娃娃机展示柜"] = new Dictionary<string, string>
		{
			["常态"] = "关卡.Common.表现.娃娃机.常态",
			["进行中"] = "关卡.Common.表现.娃娃机.进行中"
		},
		["变狐狸门空气墙"] = new Dictionary<string, string>
		{
			["空气墙关"] = "关卡.Common.表现.变狐狸门空气墙.关",
			["空气墙开"] = "关卡.Common.表现.变狐狸门空气墙.开"
		},
		["残像鱼"] = new Dictionary<string, string>
		{
			["待机"] = "关卡.Common.表现.鱼群.待机",
			["跟随玩家"] = "关卡.Common.表现.鱼群.跟随玩家",
			["样条巡逻"] = "关卡.Common.表现.鱼群.样条巡逻",
			["销毁"] = "关卡.Common.表现.鱼群.销毁"
		}
	};

	public static readonly IReadOnlyDictionary<string, string> exploreSkillTypeMapper = new Dictionary<string, string>
	{
		["[EExploreSkillType.Hook]"] = "自由钩锁",
		["[EExploreSkillType.Throw]"] = "投掷控物",
		["[EExploreSkillType.Control]"] = "拉起控物",
		["[EExploreSkillType.Scan]"] = "扫描",
		["[EExploreSkillType.ShowVision]"] = "幻象展示",
		["[EExploreSkillType.ShowVision2]"] = "声骸显像列表",
		["[EExploreSkillType.Photo]"] = "拍照",
		["[EExploreSkillType.PlaceTemporaryTeleport]"] = "放置临时传送点",
		["[EExploreSkillType.DetectSoundBox]"] = "声匣探测",
		["[EExploreSkillType.DetectTreasure]"] = "物资探测",
		["[EExploreSkillType.FollowShooterEnter]"] = "辅助机进入",
		["[EExploreSkillType.FollowShooterExit]"] = "辅助机退出",
		["[EExploreSkillType.Soaring]"] = "翱翔",
		["[EExploreSkillType.SummonMotorcycle]"] = "摩托召唤",
		["[EExploreSkillType.SummonMotorcyclePark]"] = "摩托召唤-停靠",
		["[EExploreSkillType.MotorcycleCruise]"] = "摩托巡航",
		["[EExploreSkillType.MotorcycleHook]"] = "摩托钩锁-定点无人机",
		["[EExploreSkillType.MotorcycleCollect]"] = "摩托钩锁-采集",
		["[EExploreSkillType.MechStuntHook]"] = "机甲特技-钩锁",
		["[EExploreSkillType.MechBurrowStunt]"] = "机甲特技-钻洞特技",
		["[EExploreSkillType.MechRemoteCollect]"] = "机甲远程采集"
	};

	public static readonly IReadOnlyDictionary<EInstrumentType, string> InstrumentTypeCnMap = new Dictionary<EInstrumentType, string> { [EInstrumentType.ChineseZither] = "古琴" };

	public static readonly IReadOnlyDictionary<ECharacterDtLoadType, string> CharacterLoadTypeNameByValue = new Dictionary<ECharacterDtLoadType, string>
	{
		[ECharacterDtLoadType.Common] = "通用",
		[ECharacterDtLoadType.Roguelike] = "肉鸽",
		[ECharacterDtLoadType.AiCharacter] = "Ai角色",
		[ECharacterDtLoadType.KanteleilaSpecialPlay] = "坎特蕾拉特殊玩法",
		[ECharacterDtLoadType.MainlineBookPageInstance] = "主线书页副本2.4",
		[ECharacterDtLoadType.TowerDefenseItem] = "塔防道具2.6",
		[ECharacterDtLoadType.PhotographActivity] = "拍照活动2.7",
		[ECharacterDtLoadType.Survivors] = "幸存者2.7",
		[ECharacterDtLoadType.QiuyuanMainlineInstance] = "仇远主线副本2.7",
		[ECharacterDtLoadType.MainlineDarkTideInstance] = "主线黑潮副本2.7",
		[ECharacterDtLoadType.MainlineXinjiLemuInstance] = "主线辛吉勒姆副本3.1",
		[ECharacterDtLoadType.BabelTower] = "巴别塔3.5",
		[ECharacterDtLoadType.GodRoguelike] = "神肉鸽3.6",
		[ECharacterDtLoadType.BlackDream] = "黑梦3.4",
		[ECharacterDtLoadType.MainlineChongLouInstance] = "主线重楼副本3.5",
		[ECharacterDtLoadType.SwordFlightFlow] = "御剑流程3.6",
		[ECharacterDtLoadType.WuguanzheBattle3_6] = "无冠者战斗3.6",
		[ECharacterDtLoadType.MainlineJuouChase] = "主线聚偶追逐4.1",
		[ECharacterDtLoadType.MainlineSuxinInstance] = "主线溯心副本3.7",
		[ECharacterDtLoadType.RoleTower] = "角色爬塔3.8",
		[ECharacterDtLoadType.MechaSync] = "4.0机甲同步率玩法",
		[ECharacterDtLoadType.MechaSyncFinale] = "4.0机甲同步率玩法-终局"
	};

	public static bool IsStateTypeContainsState(string type, string state)
	{
		string entityStateKeyByTag = GetEntityStateKeyByTag(type, state);
		if (string.IsNullOrEmpty(entityStateKeyByTag))
		{
			return false;
		}
		return GetStatesByType(type).Contains(entityStateKeyByTag);
	}

	public static ICollection<string> GetStatesByType(string type)
	{
		if (entityStateConfig.TryGetValue(type, out Dictionary<string, string> value) && value != null)
		{
			return value.Keys;
		}
		return new List<string>();
	}

	public static string GetEntityStateTag(string type, string state)
	{
		if (!entityStateConfig.TryGetValue(type, out Dictionary<string, string> value) || value == null)
		{
			throw new KeyNotFoundException("getEntityStateTag: " + type + " is not exist");
		}
		return value.GetValueOrDefault(state) ?? string.Empty;
	}

	public static string? GetEntityStateKeyByTag(string entityStateType, string gamePlayTag)
	{
		if (entityStateConfig.TryGetValue(entityStateType, out Dictionary<string, string> value))
		{
			return value.GetValueOrDefault(gamePlayTag);
		}
		return null;
	}
}
