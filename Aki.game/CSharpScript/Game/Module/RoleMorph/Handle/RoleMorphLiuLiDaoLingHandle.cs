using System.Collections.Generic;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.RoleMorph.Handle;

public class RoleMorphLiuLiDaoLingHandle : RoleMorphHandleBase
{
	public override void BeginMorph()
	{
		BattleUiModel.Instance.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.Custom, new List<EBattleUiChild>
		{
			EBattleUiChild.BattleFloat,
			EBattleUiChild.SkillButton,
			EBattleUiChild.GamepadSkillButton
		}, bVisible: false);
	}

	public override void EndMorph()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.LiuLiDaoLingView))
		{
			UiManager.Instance.CloseView(EUiViewName.LiuLiDaoLingView);
		}
		BattleUiModel.Instance.ChildViewData?.SetChildrenVisible(EBattleUiVisibleReason.Custom, new List<EBattleUiChild>
		{
			EBattleUiChild.BattleFloat,
			EBattleUiChild.SkillButton,
			EBattleUiChild.GamepadSkillButton
		}, bVisible: true);
	}
}
