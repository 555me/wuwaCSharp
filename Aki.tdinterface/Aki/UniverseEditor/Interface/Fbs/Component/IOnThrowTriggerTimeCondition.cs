using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnThrowTriggerTimeCondition : IFlatbufferObject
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

	public float TriggerTime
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

	public static IOnThrowTriggerTimeCondition GetRootAsIOnThrowTriggerTimeCondition(ByteBuffer _bb)
	{
		return GetRootAsIOnThrowTriggerTimeCondition(_bb, default);
	}

	public static IOnThrowTriggerTimeCondition GetRootAsIOnThrowTriggerTimeCondition(ByteBuffer _bb, IOnThrowTriggerTimeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnThrowTriggerTimeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOnThrowTriggerTimeCondition> CreateIOnThrowTriggerTimeCondition(FlatBufferBuilder builder, EBulletCreateCondition Type = EBulletCreateCondition.OnHit, long BulletId = 0L, float TriggerTime = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBulletId(builder, BulletId);
		AddTriggerTime(builder, TriggerTime);
		AddType(builder, Type);
		return EndIOnThrowTriggerTimeCondition(builder);
	}

	public static void StartIOnThrowTriggerTimeCondition(FlatBufferBuilder builder)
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

	public static void AddTriggerTime(FlatBufferBuilder builder, float triggerTime)
	{
		builder.AddFloat(2, triggerTime, 0.0);
	}

	public static Offset<IOnThrowTriggerTimeCondition> EndIOnThrowTriggerTimeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnThrowTriggerTimeCondition>(builder.EndTable());
	}

	public IOnThrowTriggerTimeConditionT UnPack()
	{
		IOnThrowTriggerTimeConditionT onThrowTriggerTimeConditionT = new IOnThrowTriggerTimeConditionT();
		UnPackTo(onThrowTriggerTimeConditionT);
		return onThrowTriggerTimeConditionT;
	}

	public void UnPackTo(IOnThrowTriggerTimeConditionT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
		_o.TriggerTime = TriggerTime;
	}

	public static Offset<IOnThrowTriggerTimeCondition> Pack(FlatBufferBuilder builder, IOnThrowTriggerTimeConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOnThrowTriggerTimeCondition(builder, _o.Type, _o.BulletId, _o.TriggerTime);
	}
}
