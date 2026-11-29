using AkiClient.Game.Aki.Character.Input.Structures;

public class FishingBoatInputComponent : GongduolaInputComponent
{
	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override void ExecuteSprint(SInputCommand command)
	{
	}

	protected override void ExecuteSkill(SInputCommand command)
	{
		BeginSkill(command.IntValue);
	}

	private void BeginSkill(int skillId)
	{
		if (skillId == 210012)
		{
			PhotographController.Instance.PhotographFastScreenShot();
			return;
		}
		((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>().BeginSkill(skillId, new SkillParam
		{
			Reason = "FishingBoatInputComponent.ExecuteSkill"
		});
	}

	public void ExecuteSkillWithConfirmBox(int skillId, EConfirmBoxConfigId configId, int itemId)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(configId);
		if (itemId > 0)
		{
			confirmBoxDataNew.ItemIdMap[itemId] = 1;
		}
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			BeginSkill(skillId);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}
}
