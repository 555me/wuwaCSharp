using CSharpScript.Game.Ui;

public class StudentCardItemUseLogic : ItemUseLogicBase
{
	private const int STUDENT_CARD_ITEM_ID = 70290000;

	public override bool IsMatch(int itemId)
	{
		return itemId == 70290000;
	}

	public override void OnUse(int itemId, int num)
	{
		UiManager.Instance.OpenView(EUiViewName.AdmissionStudentCardView);
	}
}
