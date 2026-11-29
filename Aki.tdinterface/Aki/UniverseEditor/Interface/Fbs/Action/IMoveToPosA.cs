using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveToPosA : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Timeout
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

	public IPosA? Pos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveToPosA GetRootAsIMoveToPosA(ByteBuffer _bb)
	{
		return GetRootAsIMoveToPosA(_bb, default);
	}

	public static IMoveToPosA GetRootAsIMoveToPosA(ByteBuffer _bb, IMoveToPosA obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveToPosA __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveToPosA> CreateIMoveToPosA(FlatBufferBuilder builder, float Timeout = 0f, Offset<IPosA> PosOffset = default(Offset<IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPos(builder, PosOffset);
		AddTimeout(builder, Timeout);
		return EndIMoveToPosA(builder);
	}

	public static void StartIMoveToPosA(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTimeout(FlatBufferBuilder builder, float timeout)
	{
		builder.AddFloat(0, timeout, 0.0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IPosA> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static Offset<IMoveToPosA> EndIMoveToPosA(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveToPosA>(builder.EndTable());
	}

	public IMoveToPosAT UnPack()
	{
		IMoveToPosAT moveToPosAT = new IMoveToPosAT();
		UnPackTo(moveToPosAT);
		return moveToPosAT;
	}

	public void UnPackTo(IMoveToPosAT _o)
	{
		_o.Timeout = Timeout;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
	}

	public static Offset<IMoveToPosA> Pack(FlatBufferBuilder builder, IMoveToPosAT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> posOffset = ((_o.Pos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.Pos));
		return CreateIMoveToPosA(builder, _o.Timeout, posOffset);
	}
}
