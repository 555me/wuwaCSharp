using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IEnableSectionalUi_SetValue
{
	public EUiOperationType Type;

	public bool? ShowMiniMap;

	public bool? ShowQuestTrack;

	public bool? ShowEsc;

	public bool? ShowSystem;

	public bool? ShowScreenEffect;

	public bool? ShowRoleFormation;

	public bool? ShowRoleStatus;

	public bool? ShowBossStatus;

	public bool? ShowGuideLayer;

	public bool? ShowMonsterHpBar;

	public bool? ShowDamageText;

	public bool? ShowPing;

	public bool? ShowOther;

	public List<EUiElement>? AlwaysShowUiSections;

	public bool? ShowPositionOfficial;
}
