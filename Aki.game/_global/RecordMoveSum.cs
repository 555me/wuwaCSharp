using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class RecordMoveSum
{
	public string Name = "";

	public int ConfigId;

	public int TargetUniqueId;

	public Dictionary<ESkillGenre, int> RecordNum = new Dictionary<ESkillGenre, int>();

	public string[] ToCsv()
	{
		List<string> list = new List<string>();
		list.Add(ConfigId.ToString());
		list.Add(Name);
		list.Add(TargetUniqueId.ToString());
		for (int i = 0; i < 30; i++)
		{
			list.Add((RecordNum.ContainsKey((ESkillGenre)i) ? RecordNum[(ESkillGenre)i] : 0).ToString());
		}
		return list.ToArray();
	}
}
