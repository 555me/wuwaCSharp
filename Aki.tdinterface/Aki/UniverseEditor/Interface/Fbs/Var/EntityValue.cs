using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct EntityValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static EntityValue GetRootAsEntityValue(ByteBuffer _bb)
	{
		return GetRootAsEntityValue(_bb, default);
	}

	public static EntityValue GetRootAsEntityValue(ByteBuffer _bb, EntityValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public EntityValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<EntityValue> CreateEntityValue(FlatBufferBuilder builder, int value = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndEntityValue(builder);
	}

	public static void StartEntityValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(0, value, 0);
	}

	public static Offset<EntityValue> EndEntityValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<EntityValue>(builder.EndTable());
	}

	public EntityValueT UnPack()
	{
		EntityValueT entityValueT = new EntityValueT();
		UnPackTo(entityValueT);
		return entityValueT;
	}

	public void UnPackTo(EntityValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<EntityValue> Pack(FlatBufferBuilder builder, EntityValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateEntityValue(builder, _o.Value);
	}
}
