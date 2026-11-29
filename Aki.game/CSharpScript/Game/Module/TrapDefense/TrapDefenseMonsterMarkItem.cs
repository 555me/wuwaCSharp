namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterMarkItem : TrapDefenseMarkItem
{
	private ETrapDefenseEnemyType EnemyTypeInner = ETrapDefenseEnemyType.Phantom;

	public override TrapDefenseDefine.ETrapDefenseMarkType MarkType => TrapDefenseDefine.ETrapDefenseMarkType.Phantom;

	public override Vector WorldPosition => WorldPositionVector;

	public ETrapDefenseEnemyType EnemyType
	{
		get
		{
			return EnemyTypeInner;
		}
		set
		{
			EnemyTypeInner = value;
		}
	}

	public TrapDefenseMonsterMarkItem(int markId, object? extraParam = null)
		: base(markId, extraParam)
	{
		if (extraParam is ETrapDefenseEnemyType enemyTypeInner)
		{
			EnemyTypeInner = enemyTypeInner;
		}
		else
		{
			EnemyTypeInner = ETrapDefenseEnemyType.Phantom;
		}
	}

	protected override void OnInitialize()
	{
		EnableCachePosition = false;
	}

	public void SetWorldPosition(float x, float y, float z)
	{
		WorldPositionVector.Set((double)x, (double)y, (double)z);
	}
}
