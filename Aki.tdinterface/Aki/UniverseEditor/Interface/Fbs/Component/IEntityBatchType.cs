using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityBatchType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityBatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityBatchType.EntityList;
			}
			return (EEntityBatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityBatchType GetRootAsIEntityBatchType(ByteBuffer _bb)
	{
		return GetRootAsIEntityBatchType(_bb, default);
	}

	public static IEntityBatchType GetRootAsIEntityBatchType(ByteBuffer _bb, IEntityBatchType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityBatchType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityBatchType> CreateIEntityBatchType(FlatBufferBuilder builder, EEntityBatchType Type = EEntityBatchType.EntityList)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEntityBatchType(builder);
	}

	public static void StartIEntityBatchType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityBatchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEntityBatchType> EndIEntityBatchType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityBatchType>(builder.EndTable());
	}

	public IEntityBatchTypeT UnPack()
	{
		IEntityBatchTypeT entityBatchTypeT = new IEntityBatchTypeT();
		UnPackTo(entityBatchTypeT);
		return entityBatchTypeT;
	}

	public void UnPackTo(IEntityBatchTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEntityBatchType> Pack(FlatBufferBuilder builder, IEntityBatchTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityBatchType(builder, _o.Type);
	}
}
