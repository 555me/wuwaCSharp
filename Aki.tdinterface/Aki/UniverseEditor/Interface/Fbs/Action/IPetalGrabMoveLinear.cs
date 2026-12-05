using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPetalGrabMoveLinear : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPetalGrabMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPetalGrabMoveType.Linear;
			}
			return (EPetalGrabMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StartHalfWidth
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

	public int EndHalfWidth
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

	public static IPetalGrabMoveLinear GetRootAsIPetalGrabMoveLinear(ByteBuffer _bb)
	{
		return GetRootAsIPetalGrabMoveLinear(_bb, default);
	}

	public static IPetalGrabMoveLinear GetRootAsIPetalGrabMoveLinear(ByteBuffer _bb, IPetalGrabMoveLinear obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPetalGrabMoveLinear __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPetalGrabMoveLinear> CreateIPetalGrabMoveLinear(FlatBufferBuilder builder, EPetalGrabMoveType Type = EPetalGrabMoveType.Linear, int StartHalfWidth = 0, int EndHalfWidth = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndHalfWidth(builder, EndHalfWidth);
		AddStartHalfWidth(builder, StartHalfWidth);
		AddType(builder, Type);
		return EndIPetalGrabMoveLinear(builder);
	}

	public static void StartIPetalGrabMoveLinear(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPetalGrabMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartHalfWidth(FlatBufferBuilder builder, int startHalfWidth)
	{
		builder.AddInt(1, startHalfWidth, 0);
	}

	public static void AddEndHalfWidth(FlatBufferBuilder builder, int endHalfWidth)
	{
		builder.AddInt(2, endHalfWidth, 0);
	}

	public static Offset<IPetalGrabMoveLinear> EndIPetalGrabMoveLinear(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPetalGrabMoveLinear>(builder.EndTable());
	}

	public IPetalGrabMoveLinearT UnPack()
	{
		IPetalGrabMoveLinearT petalGrabMoveLinearT = new IPetalGrabMoveLinearT();
		UnPackTo(petalGrabMoveLinearT);
		return petalGrabMoveLinearT;
	}

	public void UnPackTo(IPetalGrabMoveLinearT _o)
	{
		_o.Type = Type;
		_o.StartHalfWidth = StartHalfWidth;
		_o.EndHalfWidth = EndHalfWidth;
	}

	public static Offset<IPetalGrabMoveLinear> Pack(FlatBufferBuilder builder, IPetalGrabMoveLinearT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPetalGrabMoveLinear(builder, _o.Type, _o.StartHalfWidth, _o.EndHalfWidth);
	}
}
