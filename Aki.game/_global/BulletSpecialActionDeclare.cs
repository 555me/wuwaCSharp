using System;

public class BulletSpecialActionDeclare : IStaticVariableResetter
{
	private static bool Registered;

	static BulletSpecialActionDeclare()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Registered = false;
	}

	public static void ResetStaticDefaultValue()
	{
		Registered = false;
	}

	public static void RegisterAll()
	{
		if (!Registered)
		{
			Registered = true;
			BulletSpecialActionRegistry.Register<BulletActionUpdateLiveTimePerformance>(391336, EBulletAction.UpdateLiveTime, isPersistentAction: true, new string[43]
			{
				"80037001002", "80037103005", "80037103006", "80037103007", "80037103008", "80037103009", "80037103010", "80037103011", "80037103012", "80037103013",
				"80037103014", "80037103015", "80037103016", "80037103017", "80037103018", "80037103019", "80037103020", "80037103021", "80037103022", "80037103023",
				"80037103024", "80037103025", "80037103026", "80037103027", "80037103028", "80037103029", "80037103030", "80037103031", "80037103032", "80037103033",
				"80037103034", "80037103035", "80037103036", "80037103037", "80037103038", "80037103039", "80037103040", "80037103041", "80037103042", "80037103043",
				"80037103044", "80037001001", "80037001103"
			});
		}
	}
}
