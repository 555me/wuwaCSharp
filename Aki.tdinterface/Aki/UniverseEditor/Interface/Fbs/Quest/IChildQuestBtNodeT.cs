using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IChildQuestBtNodeT
{
	public EBtNode Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public bool _FoldedForTree { get; set; }

	public bool Disabled { get; set; }

	public int RewardId { get; set; }

	public EItemGetUiType RewardGetUiType { get; set; }

	public IItemGetUiConfigSpecialQuestT RewardGetUiConfig { get; set; }

	public bool HideTip { get; set; }

	public string TidTip { get; set; }

	public bool ShowTipBeforeEnterActions { get; set; }

	public bool ShowNavigation { get; set; }

	public ENavigationStyle NavigationStyle { get; set; }

	public bool AlwaysShowNavigation { get; set; }

	public List<IActionInfoT> EnterActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public ITrackTargetT TrackTarget { get; set; }

	public TChildQuestConditionUnion Condition { get; set; }

	public bool HideUi { get; set; }

	public bool HideUiExceptTaskList { get; set; }

	public TSaveConfigUnion SaveConfig { get; set; }

	public int CustomIcon { get; set; }

	public int CustomTrackUiPrefabId { get; set; }

	public List<IStuckCheckConditionT> StuckCheck { get; set; }

	public ITrackAreaTextT ModifyTrackAreaText { get; set; }

	public ITrackCustomBoardT TrackCustomBoard { get; set; }

	public ushort NullMask { get; set; }

	public IChildQuestBtNodeT()
	{
		Type = EBtNode.Start;
		Id = 0;
		Desc = null;
		FixProcessor = null;
		_FoldedForTree = false;
		Disabled = false;
		RewardId = 0;
		RewardGetUiType = EItemGetUiType.None;
		RewardGetUiConfig = null;
		HideTip = false;
		TidTip = null;
		ShowTipBeforeEnterActions = false;
		ShowNavigation = false;
		NavigationStyle = ENavigationStyle.Default;
		AlwaysShowNavigation = false;
		EnterActions = null;
		FinishActions = null;
		TrackTarget = null;
		Condition = null;
		HideUi = false;
		HideUiExceptTaskList = false;
		SaveConfig = null;
		CustomIcon = 0;
		CustomTrackUiPrefabId = 0;
		StuckCheck = null;
		ModifyTrackAreaText = null;
		TrackCustomBoard = null;
		NullMask = 0;
	}
}
