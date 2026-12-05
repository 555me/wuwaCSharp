using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class RecordDamageSum
{
	public int ConfigId;

	public string Name = "";

	public int UniqueId;

	public int DamageSourceConfigId;

	public string SourceName = "";

	public int SourceUniqueId;

	public int TotalDamage;

	public Dictionary<ESkillGenre, int> RecordDamage = new Dictionary<ESkillGenre, int>();

	public string[] ToCsvForRole()
	{
		List<string> list = new List<string>();
		list.Add(ConfigId.ToString());
		list.Add(Name);
		list.Add(DamageSourceConfigId.ToString());
		list.Add(SourceName);
		list.Add(SourceUniqueId.ToString());
		list.Add(TotalDamage.ToString());
		for (int i = 0; i < 15; i++)
		{
			list.Add((RecordDamage.ContainsKey((ESkillGenre)i) ? RecordDamage[(ESkillGenre)i] : 0).ToString());
		}
		return list.ToArray();
	}

	public string[] ToCsvForMonster()
	{
		List<string> list = new List<string>();
		list.Add(ConfigId.ToString());
		list.Add(Name);
		list.Add(UniqueId.ToString());
		list.Add(DamageSourceConfigId.ToString());
		list.Add(SourceName);
		list.Add(TotalDamage.ToString());
		for (int i = 0; i < 15; i++)
		{
			list.Add((RecordDamage.ContainsKey((ESkillGenre)i) ? RecordDamage[(ESkillGenre)i] : 0).ToString());
		}
		return list.ToArray();
	}
}
