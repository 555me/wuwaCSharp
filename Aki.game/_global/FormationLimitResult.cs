internal static class FormationLimitResult
{
	public static IValidationResult<ELimitReason> Ok()
	{
		return new IValidationResult<ELimitReason>
		{
			Pass = true
		};
	}
}
