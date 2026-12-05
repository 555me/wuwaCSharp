using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDartInteractTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartInteractType.Machine;
			}
			return (EDartInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartInteractTypeBase GetRootAsIDartInteractTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIDartInteractTypeBase(_bb, default);
	}

	public static IDartInteractTypeBase GetRootAsIDartInteractTypeBase(ByteBuffer _bb, IDartInteractTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartInteractTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDartInteractTypeBase> CreateIDartInteractTypeBase(FlatBufferBuilder builder, EDartInteractType Type = EDartInteractType.Machine)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDartInteractTypeBase(builder);
	}

	public static void StartIDartInteractTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDartInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDartInteractTypeBase> EndIDartInteractTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartInteractTypeBase>(builder.EndTable());
	}

	public IDartInteractTypeBaseT UnPack()
	{
		IDartInteractTypeBaseT dartInteractTypeBaseT = new IDartInteractTypeBaseT();
		UnPackTo(dartInteractTypeBaseT);
		return dartInteractTypeBaseT;
	}

	public void UnPackTo(IDartInteractTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDartInteractTypeBase> Pack(FlatBufferBuilder builder, IDartInteractTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDartInteractTypeBase(builder, _o.Type);
	}
}
