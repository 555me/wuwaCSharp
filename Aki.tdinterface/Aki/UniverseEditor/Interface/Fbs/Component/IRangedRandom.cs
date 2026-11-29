using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangedRandom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Left
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Right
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRangedRandom GetRootAsIRangedRandom(ByteBuffer _bb)
	{
		return GetRootAsIRangedRandom(_bb, default);
	}

	public static IRangedRandom GetRootAsIRangedRandom(ByteBuffer _bb, IRangedRandom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangedRandom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRangedRandom> CreateIRangedRandom(FlatBufferBuilder builder, float Left = 0f, float Right = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRight(builder, Right);
		AddLeft(builder, Left);
		return EndIRangedRandom(builder);
	}

	public static void StartIRangedRandom(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLeft(FlatBufferBuilder builder, float left)
	{
		builder.AddFloat(0, left, 0.0);
	}

	public static void AddRight(FlatBufferBuilder builder, float right)
	{
		builder.AddFloat(1, right, 0.0);
	}

	public static Offset<IRangedRandom> EndIRangedRandom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangedRandom>(builder.EndTable());
	}

	public IRangedRandomT UnPack()
	{
		IRangedRandomT rangedRandomT = new IRangedRandomT();
		UnPackTo(rangedRandomT);
		return rangedRandomT;
	}

	public void UnPackTo(IRangedRandomT _o)
	{
		_o.Left = Left;
		_o.Right = Right;
	}

	public static Offset<IRangedRandom> Pack(FlatBufferBuilder builder, IRangedRandomT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRangedRandom(builder, _o.Left, _o.Right);
	}
}
