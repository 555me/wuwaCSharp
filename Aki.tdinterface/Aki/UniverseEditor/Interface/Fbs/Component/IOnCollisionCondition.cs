using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnCollisionCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBulletCreateCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBulletCreateCondition.OnHit;
			}
			return (EBulletCreateCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long BulletId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public ITriggerCountConfig? TriggerCount
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggerCountConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOnCollisionCondition GetRootAsIOnCollisionCondition(ByteBuffer _bb)
	{
		return GetRootAsIOnCollisionCondition(_bb, default);
	}

	public static IOnCollisionCondition GetRootAsIOnCollisionCondition(ByteBuffer _bb, IOnCollisionCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnCollisionCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnCollisionCondition> CreateIOnCollisionCondition(FlatBufferBuilder builder, EBulletCreateCondition Type = EBulletCreateCondition.OnHit, long BulletId = 0L, Offset<ITriggerCountConfig> TriggerCountOffset = default(Offset<ITriggerCountConfig>))
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBulletId(builder, BulletId);
		AddTriggerCount(builder, TriggerCountOffset);
		AddType(builder, Type);
		return EndIOnCollisionCondition(builder);
	}

	public static void StartIOnCollisionCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBulletCreateCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(1, bulletId, 0L);
	}

	public static void AddTriggerCount(FlatBufferBuilder builder, Offset<ITriggerCountConfig> triggerCountOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, triggerCountOffset.Value, 0);
	}

	public static Offset<IOnCollisionCondition> EndIOnCollisionCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnCollisionCondition>(builder.EndTable());
	}

	public IOnCollisionConditionT UnPack()
	{
		IOnCollisionConditionT onCollisionConditionT = new IOnCollisionConditionT();
		UnPackTo(onCollisionConditionT);
		return onCollisionConditionT;
	}

	public void UnPackTo(IOnCollisionConditionT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
		_o.TriggerCount = (TriggerCount.HasValue ? TriggerCount.Value.UnPack() : null);
	}

	public static Offset<IOnCollisionCondition> Pack(FlatBufferBuilder builder, IOnCollisionConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITriggerCountConfig> triggerCountOffset = ((_o.TriggerCount == null) ? default(Offset<ITriggerCountConfig>) : ITriggerCountConfig.Pack(builder, _o.TriggerCount));
		return CreateIOnCollisionCondition(builder, _o.Type, _o.BulletId, triggerCountOffset);
	}
}
