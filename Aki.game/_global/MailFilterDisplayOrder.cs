public static class MailFilterDisplayOrder
{
	[StaticVariableRuleIgnore]
	public static readonly EMailFilter[] mailFilterDisplayOrder = new EMailFilter[3]
	{
		EMailFilter.FilterAll,
		EMailFilter.FilterFavorite,
		EMailFilter.FilterImportant
	};
}
