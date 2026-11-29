using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyBasePropertyData
{
	public string IconPath { get; set; } = "";

	public string Name { get; set; } = "";

	public int Value { get; set; }

	public KurotatoEnemyBasePropertyData(EKurotatoEnemyAttrType attrType, int value)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Nullable monsterAttribute = KurotatoConfig.Instance.GetMonsterAttribute((int)attrType);
		if (monsterAttribute.HasValue)
		{
			KurotatoMonsterAttribute value2 = monsterAttribute.Value;
			IconPath = value2.Icon ?? "";
			value2 = monsterAttribute.Value;
			Name = value2.Name ?? "";
			Value = value;
		}
	}
}
