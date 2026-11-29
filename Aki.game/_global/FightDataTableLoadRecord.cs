using System.Collections.Generic;
using UnrealEngine;

public class FightDataTableLoadRecord
{
	public UDataTable? SkillDataTable;

	public UDataTable? BulletDataTable;

	public UDataTable? HitEffectDataTable;

	public UDataTable? CameraDataTable;

	public List<int> SkillIds = new List<int>();

	public List<long> BulletIds = new List<long>();
}
