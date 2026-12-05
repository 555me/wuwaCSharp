using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class CampUtils : IStaticVariableResetter
{
	public static List<List<ERelation>>? Camp;

	static CampUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static ERelation GetCampRelationship(ECamp selfCamp, ECamp targetCamp)
	{
		return Camp[(int)selfCamp][(int)targetCamp];
	}

	public static void CreateStaticDefaultValue()
	{
		Camp = new List<List<ERelation>>();
	}

	public static void ResetStaticDefaultValue()
	{
		Camp = null;
	}
}
