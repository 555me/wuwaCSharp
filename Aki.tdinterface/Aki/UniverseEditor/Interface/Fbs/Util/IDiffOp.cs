using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Util;

public struct IDiffOp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDiffOp Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDiffOp.Same;
			}
			return (EDiffOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Length
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IDiffOp? PreOp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDiffOp).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDiffOp GetRootAsIDiffOp(ByteBuffer _bb)
	{
		return GetRootAsIDiffOp(_bb, default);
	}

	public static IDiffOp GetRootAsIDiffOp(ByteBuffer _bb, IDiffOp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDiffOp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDiffOp> CreateIDiffOp(FlatBufferBuilder builder, EDiffOp Type = EDiffOp.Same, int Length = 0, Offset<IDiffOp> PreOpOffset = default(Offset<IDiffOp>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPreOp(builder, PreOpOffset);
		AddLength(builder, Length);
		AddType(builder, Type);
		return EndIDiffOp(builder);
	}

	public static void StartIDiffOp(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EDiffOp type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(1, length, 0);
	}

	public static void AddPreOp(FlatBufferBuilder builder, Offset<IDiffOp> preOpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, preOpOffset.Value, 0);
	}

	public static Offset<IDiffOp> EndIDiffOp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDiffOp>(builder.EndTable());
	}

	public IDiffOpT UnPack()
	{
		IDiffOpT diffOpT = new IDiffOpT();
		UnPackTo(diffOpT);
		return diffOpT;
	}

	public void UnPackTo(IDiffOpT _o)
	{
		_o.Type = Type;
		_o.Length = Length;
		_o.PreOp = (PreOp.HasValue ? PreOp.Value.UnPack() : null);
	}

	public static Offset<IDiffOp> Pack(FlatBufferBuilder builder, IDiffOpT _o)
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
		Offset<IDiffOp> preOpOffset = ((_o.PreOp == null) ? default(Offset<IDiffOp>) : Pack(builder, _o.PreOp));
		return CreateIDiffOp(builder, _o.Type, _o.Length, preOpOffset);
	}
}
