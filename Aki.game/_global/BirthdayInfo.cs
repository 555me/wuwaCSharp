public class BirthdayInfo
{
	public BirthdayDefine.ETriggerType TriggerType;

	public int Year;

	public int? RoleId;

	public BirthdayInfo(BirthdayDefine.ETriggerType triggerType, int year, int? roleId = null)
	{
		TriggerType = triggerType;
		Year = year;
		RoleId = roleId;
	}
}
