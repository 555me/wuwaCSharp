using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSectionalUiT
{
	public EUiOperationType Type { get; set; }

	public bool ShowMiniMap { get; set; }

	public bool ShowQuestTrack { get; set; }

	public bool ShowEsc { get; set; }

	public bool ShowSystem { get; set; }

	public bool ShowScreenEffect { get; set; }

	public bool ShowRoleFormation { get; set; }

	public bool ShowRoleStatus { get; set; }

	public bool ShowBossStatus { get; set; }

	public bool ShowGuideLayer { get; set; }

	public bool ShowMonsterHpBar { get; set; }

	public bool ShowDamageText { get; set; }

	public bool ShowPing { get; set; }

	public bool ShowOther { get; set; }

	public List<EUiElement> AlwaysShowUiSections { get; set; }

	public bool ShowPositionOfficial { get; set; }

	public ushort NullMask { get; set; }

	public IEnableSectionalUiT()
	{
		Type = EUiOperationType.Enable;
		ShowMiniMap = false;
		ShowQuestTrack = false;
		ShowEsc = false;
		ShowSystem = false;
		ShowScreenEffect = false;
		ShowRoleFormation = false;
		ShowRoleStatus = false;
		ShowBossStatus = false;
		ShowGuideLayer = false;
		ShowMonsterHpBar = false;
		ShowDamageText = false;
		ShowPing = false;
		ShowOther = false;
		AlwaysShowUiSections = null;
		ShowPositionOfficial = false;
		NullMask = 0;
	}
}
