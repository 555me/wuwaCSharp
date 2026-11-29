using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class InputDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, EUiViewName> openViewActionsMap = new Dictionary<string, EUiViewName>
	{
		["邮件"] = EUiViewName.MailBoxView,
		["地图"] = EUiViewName.WorldMapView,
		["任务"] = EUiViewName.QuestView,
		["编队"] = EUiViewName.Formation2DView,
		["背包"] = EUiViewName.InventoryView,
		["聊天"] = EUiViewName.ChatView,
		["功能菜单"] = EUiViewName.FunctionView,
		["角色选择界面"] = EUiViewName.RoleRootView,
		["幻象列表界面"] = EUiViewName.PhantomExploreSetView,
		["幻象探索选择界面"] = EUiViewName.PhantomExploreView,
		["塔防轮盘"] = EUiViewName.PhantomExploreView,
		["GM指令"] = EUiViewName.GmView,
		["教程"] = EUiViewName.TutorialView,
		["联机"] = EUiViewName.OnlineWorldHallView,
		["小活动"] = EUiViewName.CommonActivityView,
		["调谐"] = EUiViewName.GachaMainView,
		["变星"] = EUiViewName.BattlePassMainView,
		["拾音辑录"] = EUiViewName.AdventureGuideView
	};
}
