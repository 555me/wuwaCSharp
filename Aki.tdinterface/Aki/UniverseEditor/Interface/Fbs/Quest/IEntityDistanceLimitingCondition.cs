using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IEntityDistanceLimitingCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float MaxDistance
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float OverMaxCountdown
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityDistanceLimitingCondition GetRootAsIEntityDistanceLimitingCondition(ByteBuffer _bb)
	{
		return GetRootAsIEntityDistanceLimitingCondition(_bb, default);
	}

	public static IEntityDistanceLimitingCondition GetRootAsIEntityDistanceLimitingCondition(ByteBuffer _bb, IEntityDistanceLimitingCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityDistanceLimitingCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityDistanceLimitingCondition> CreateIEntityDistanceLimitingCondition(FlatBufferBuilder builder, int EntityId = 0, float MaxDistance = 0f, float OverMaxCountdown = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOverMaxCountdown(builder, OverMaxCountdown);
		AddMaxDistance(builder, MaxDistance);
		AddEntityId(builder, EntityId);
		return EndIEntityDistanceLimitingCondition(builder);
	}

	public static void StartIEntityDistanceLimitingCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddMaxDistance(FlatBufferBuilder builder, float maxDistance)
	{
		builder.AddFloat(1, maxDistance, 0.0);
	}

	public static void AddOverMaxCountdown(FlatBufferBuilder builder, float overMaxCountdown)
	{
		builder.AddFloat(2, overMaxCountdown, 0.0);
	}

	public static Offset<IEntityDistanceLimitingCondition> EndIEntityDistanceLimitingCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityDistanceLimitingCondition>(builder.EndTable());
	}

	public IEntityDistanceLimitingConditionT UnPack()
	{
		IEntityDistanceLimitingConditionT entityDistanceLimitingConditionT = new IEntityDistanceLimitingConditionT();
		UnPackTo(entityDistanceLimitingConditionT);
		return entityDistanceLimitingConditionT;
	}

	public void UnPackTo(IEntityDistanceLimitingConditionT _o)
	{
		_o.EntityId = EntityId;
		_o.MaxDistance = MaxDistance;
		_o.OverMaxCountdown = OverMaxCountdown;
	}

	public static Offset<IEntityDistanceLimitingCondition> Pack(FlatBufferBuilder builder, IEntityDistanceLimitingConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityDistanceLimitingCondition(builder, _o.EntityId, _o.MaxDistance, _o.OverMaxCountdown);
	}
}
