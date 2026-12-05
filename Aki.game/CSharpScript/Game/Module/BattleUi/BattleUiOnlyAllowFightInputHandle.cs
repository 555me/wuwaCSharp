using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiOnlyAllowFightInputHandle
{
	private readonly EBattleUiChild[] HideBattleUiChildren = new EBattleUiChild[13]
	{
		EBattleUiChild.Common,
		EBattleUiChild.ExitButton,
		EBattleUiChild.HomeButton,
		EBattleUiChild.TopButton,
		EBattleUiChild.MiniMap,
		EBattleUiChild.Mission,
		EBattleUiChild.Chat,
		EBattleUiChild.Formation,
		EBattleUiChild.GamepadFormation,
		EBattleUiChild.InteractionHint,
		EBattleUiChild.SilentAreaView,
		EBattleUiChild.SilentAreaInfoPanel,
		EBattleUiChild.Score
	};

	private bool IsEnable;

	public void SetEnable(bool isEnable)
	{
		if (IsEnable != isEnable)
		{
			IsEnable = isEnable;
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.SpecialSkill, HideBattleUiChildren, !isEnable);
			InputDistributeController.Instance.RefreshInputTag();
		}
	}

	public bool GetEnable()
	{
		return IsEnable;
	}
}
