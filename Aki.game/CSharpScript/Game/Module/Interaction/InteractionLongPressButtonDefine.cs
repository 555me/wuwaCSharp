using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Interaction;

public static class InteractionLongPressButtonDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ELongPressInteractStyle, ILongPressButtonStyle> longPressButtonStyles = new Dictionary<ELongPressInteractStyle, ILongPressButtonStyle>
	{
		[(ELongPressInteractStyle)2] = new LongPressButtonStyle
		{
			ResourceId = "UiItem_InteractLongPressButton",
			Create = () => new InteractionLongPressButtonSwordRider(),
			CreateRestriction = () => new LongPressInteractRestrictSwordRider.SwordRiderLongPressRestriction()
		},
		[(ELongPressInteractStyle)3] = new LongPressButtonStyle
		{
			ResourceId = "UiItem_TxtBtnLongPress",
			Create = () => new InteractionLongPressButtonCoreFix(),
			CreateRestriction = () => new LongPressInteractRestrictCoreFix.CoreFixLongPressRestriction()
		}
	};
}
