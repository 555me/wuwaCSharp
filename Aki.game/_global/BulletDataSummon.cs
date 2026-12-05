using AkiClient.Game.Aki.Core.Fight;

public class BulletDataSummon
{
	private readonly SReBulletDataEntity Data;

	private int? EntityIdInternal;

	private bool? DestroyEntityOnBulletEndInternal;

	public int EntityId
	{
		get
		{
			if (!EntityIdInternal.HasValue)
			{
				EntityIdInternal = Data.实体ID;
			}
			return EntityIdInternal.Value;
		}
	}

	public bool DestroyEntityOnBulletEnd
	{
		get
		{
			if (!DestroyEntityOnBulletEndInternal.HasValue)
			{
				DestroyEntityOnBulletEndInternal = Data.是否随子弹销毁而销毁;
			}
			return DestroyEntityOnBulletEndInternal.Value;
		}
	}

	public BulletDataSummon(SReBulletDataEntity data)
	{
		Data = data;
	}
}
