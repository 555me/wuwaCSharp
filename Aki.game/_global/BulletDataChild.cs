using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataChild
{
	private readonly SReBulletDataChildren Data;

	private long? RowNameInternal;

	private float? DelayInternal;

	private int? NumInternal;

	private float? IntervalInternal;

	private EBulletChildrenType? ConditionInternal;

	private bool? BreakOnFailInternal;

	public long RowName
	{
		get
		{
			if (!RowNameInternal.HasValue)
			{
				RowNameInternal = Data.召唤子弹ID;
			}
			return RowNameInternal.Value;
		}
	}

	public float Delay
	{
		get
		{
			if (!DelayInternal.HasValue)
			{
				DelayInternal = Data.召唤子弹延迟;
			}
			return DelayInternal.Value;
		}
	}

	public int Num
	{
		get
		{
			if (!NumInternal.HasValue)
			{
				NumInternal = Data.召唤子弹数量;
			}
			return NumInternal.Value;
		}
	}

	public float Interval
	{
		get
		{
			if (!IntervalInternal.HasValue)
			{
				IntervalInternal = Data.召唤子弹间隔;
			}
			return IntervalInternal.Value;
		}
	}

	public EBulletChildrenType Condition
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!ConditionInternal.HasValue)
			{
				ConditionInternal = (EBulletChildrenType)TEnumAsByte<AkiClient.Game.Aki.Core.Fight.EBulletChildrenType>.op_Implicit(Data.召唤触发);
			}
			return ConditionInternal.Value;
		}
	}

	public bool BreakOnFail
	{
		get
		{
			if (!BreakOnFailInternal.HasValue)
			{
				BreakOnFailInternal = Data.失败是否停止;
			}
			return BreakOnFailInternal.Value;
		}
	}

	public BulletDataChild(SReBulletDataChildren data)
	{
		Data = data;
	}
}
