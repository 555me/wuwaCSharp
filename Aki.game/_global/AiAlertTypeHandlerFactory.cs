public static class AiAlertTypeHandlerFactory
{
	public static IAiAlertTypeHandler? Create(EAlertnessType type, IAiAlertTypeContext context)
	{
		return type switch
		{
			EAlertnessType.Sneak => (IAiAlertTypeHandler?)new SneakAlertHandler(context), 
			EAlertnessType.Stalk => new StalkAlertHandler(context), 
			EAlertnessType.Eavesdrop => new EavesdropAlertHandler(context), 
			EAlertnessType.LawlessZone => new LawlessZoneAlertHandler(context), 
			_ => null, 
		};
	}
}
