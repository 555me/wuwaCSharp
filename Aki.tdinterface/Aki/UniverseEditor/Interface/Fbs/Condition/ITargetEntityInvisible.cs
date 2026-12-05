using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITargetEntityInvisible : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisibleCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisibleCondition.Weather;
			}
			return (EVisibleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITargetEntityInvisible GetRootAsITargetEntityInvisible(ByteBuffer _bb)
	{
		return GetRootAsITargetEntityInvisible(_bb, default);
	}

	public static ITargetEntityInvisible GetRootAsITargetEntityInvisible(ByteBuffer _bb, ITargetEntityInvisible obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetEntityInvisible __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetEntityInvisible> CreateITargetEntityInvisible(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq, int EntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndITargetEntityInvisible(builder);
	}

	public static void StartITargetEntityInvisible(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisibleCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static Offset<ITargetEntityInvisible> EndITargetEntityInvisible(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetEntityInvisible>(builder.EndTable());
	}

	public ITargetEntityInvisibleT UnPack()
	{
		ITargetEntityInvisibleT targetEntityInvisibleT = new ITargetEntityInvisibleT();
		UnPackTo(targetEntityInvisibleT);
		return targetEntityInvisibleT;
	}

	public void UnPackTo(ITargetEntityInvisibleT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.EntityId = EntityId;
	}

	public static Offset<ITargetEntityInvisible> Pack(FlatBufferBuilder builder, ITargetEntityInvisibleT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetEntityInvisible(builder, _o.Type, _o.Compare, _o.EntityId);
	}
}
