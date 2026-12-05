using System.Collections.Generic;
using System.Text;

public class CharacterOperationRecord
{
	private static readonly string CHARACTER_RECORD_FMT = "{0},{1},{2},{3}\n";

	public readonly string Name;

	public readonly int EntityId;

	private readonly int CfgId;

	public readonly Dictionary<int, SkillOperationRecord> SkillOperationMap = new Dictionary<int, SkillOperationRecord>();

	public readonly Dictionary<ECharMoveState, SkillOperationRecord> MoveOperationMap = new Dictionary<ECharMoveState, SkillOperationRecord>();

	public readonly Dictionary<int, SkillOperationRecord> TagOperationMap = new Dictionary<int, SkillOperationRecord>();

	public CharacterOperationRecord(string name, int entityId, int cfgId)
	{
		Name = name;
		EntityId = entityId;
		CfgId = cfgId;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SkillOperationRecord value in SkillOperationMap.Values)
		{
			stringBuilder.Append(StringUtils.Format(CHARACTER_RECORD_FMT, new string[4]
			{
				EntityId.ToString(),
				Name,
				CfgId.ToString(),
				value.ToString()
			}));
		}
		foreach (SkillOperationRecord value2 in MoveOperationMap.Values)
		{
			stringBuilder.Append(StringUtils.Format(CHARACTER_RECORD_FMT, new string[4]
			{
				EntityId.ToString(),
				Name,
				CfgId.ToString(),
				value2.ToString()
			}));
		}
		foreach (SkillOperationRecord value3 in TagOperationMap.Values)
		{
			stringBuilder.Append(StringUtils.Format(CHARACTER_RECORD_FMT, new string[4]
			{
				EntityId.ToString(),
				Name,
				CfgId.ToString(),
				value3.ToString()
			}));
		}
		return stringBuilder.ToString();
	}
}
