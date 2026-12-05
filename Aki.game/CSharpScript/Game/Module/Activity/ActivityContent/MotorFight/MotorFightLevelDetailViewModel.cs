namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightLevelDetailViewModel
{
	public int SelectedRoleId;

	public MotorFightActivityData ActivityData { get; set; }

	public MotorFightLevelData LevelData { get; set; }

	public MotorFightLevelDetailViewModel(MotorFightActivityData ActivityData, MotorFightLevelData LevelData)
	{
		this.ActivityData = ActivityData;
		this.LevelData = LevelData;
		SelectedRoleId = ActivityData.GetLevelUsedRole(LevelData.Id);
	}
}
