using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcIntervalExit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPasserbyNpcPerNpcRandomExitInterval? IntervalType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcPerNpcRandomExitInterval).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcIntervalExit GetRootAsIPasserbyNpcIntervalExit(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcIntervalExit(_bb, default);
	}

	public static IPasserbyNpcIntervalExit GetRootAsIPasserbyNpcIntervalExit(ByteBuffer _bb, IPasserbyNpcIntervalExit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcIntervalExit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcIntervalExit> CreateIPasserbyNpcIntervalExit(FlatBufferBuilder builder, Offset<IPasserbyNpcPerNpcRandomExitInterval> IntervalTypeOffset = default(Offset<IPasserbyNpcPerNpcRandomExitInterval>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIntervalType(builder, IntervalTypeOffset);
		return EndIPasserbyNpcIntervalExit(builder);
	}

	public static void StartIPasserbyNpcIntervalExit(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIntervalType(FlatBufferBuilder builder, Offset<IPasserbyNpcPerNpcRandomExitInterval> intervalTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, intervalTypeOffset.Value, 0);
	}

	public static Offset<IPasserbyNpcIntervalExit> EndIPasserbyNpcIntervalExit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcIntervalExit>(builder.EndTable());
	}

	public IPasserbyNpcIntervalExitT UnPack()
	{
		IPasserbyNpcIntervalExitT passerbyNpcIntervalExitT = new IPasserbyNpcIntervalExitT();
		UnPackTo(passerbyNpcIntervalExitT);
		return passerbyNpcIntervalExitT;
	}

	public void UnPackTo(IPasserbyNpcIntervalExitT _o)
	{
		_o.IntervalType = (IntervalType.HasValue ? IntervalType.Value.UnPack() : null);
	}

	public static Offset<IPasserbyNpcIntervalExit> Pack(FlatBufferBuilder builder, IPasserbyNpcIntervalExitT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcPerNpcRandomExitInterval> intervalTypeOffset = ((_o.IntervalType == null) ? default(Offset<IPasserbyNpcPerNpcRandomExitInterval>) : IPasserbyNpcPerNpcRandomExitInterval.Pack(builder, _o.IntervalType));
		return CreateIPasserbyNpcIntervalExit(builder, intervalTypeOffset);
	}
}
