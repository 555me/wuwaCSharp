using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoEnemyDetailBookBigItemData
{
	protected readonly Dictionary<int, int> WaveMonsterIdToNum = new Dictionary<int, int>();

	protected readonly List<KurotatoEnemyData> MonsterGridItemDataList = new List<KurotatoEnemyData>();

	public KurotatoEnemyData? CurSelectedGridItemData;

	public int TargetLevel { get; set; }

	public EKurotatoEnemyDetailBookTabAllOrWave TabAllOrWave { get; set; }

	public List<KurotatoEnemyData> GetMonsterGridItemDataList()
	{
		return MonsterGridItemDataList;
	}
}
