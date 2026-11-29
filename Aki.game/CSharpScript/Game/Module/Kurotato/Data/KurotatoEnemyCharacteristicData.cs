using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyCharacteristicData
{
	public int Id { get; set; }

	public string IconPath { get; set; } = "";

	public string Name { get; set; } = "";

	public string Desc { get; set; } = "";

	public KurotatoEnemyCharacteristicData(int id)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Nullable monsterTagById = KurotatoConfig.Instance.GetMonsterTagById(id);
		if (monsterTagById.HasValue)
		{
			KurotatoMonsterTag value = monsterTagById.Value;
			IconPath = value.Icon;
			value = monsterTagById.Value;
			Name = value.Name;
			value = monsterTagById.Value;
			Desc = value.Desc;
		}
	}
}
