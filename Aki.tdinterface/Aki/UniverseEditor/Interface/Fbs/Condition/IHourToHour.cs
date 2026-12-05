using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHourToHour : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IHour? Start
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHour? End
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHourToHour GetRootAsIHourToHour(ByteBuffer _bb)
	{
		return GetRootAsIHourToHour(_bb, default);
	}

	public static IHourToHour GetRootAsIHourToHour(ByteBuffer _bb, IHourToHour obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHourToHour __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHourToHour> CreateIHourToHour(FlatBufferBuilder builder, Offset<IHour> StartOffset = default(Offset<IHour>), Offset<IHour> EndOffset = default(Offset<IHour>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEnd(builder, EndOffset);
		AddStart(builder, StartOffset);
		return EndIHourToHour(builder);
	}

	public static void StartIHourToHour(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStart(FlatBufferBuilder builder, Offset<IHour> startOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, startOffset.Value, 0);
	}

	public static void AddEnd(FlatBufferBuilder builder, Offset<IHour> endOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endOffset.Value, 0);
	}

	public static Offset<IHourToHour> EndIHourToHour(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHourToHour>(builder.EndTable());
	}

	public IHourToHourT UnPack()
	{
		IHourToHourT hourToHourT = new IHourToHourT();
		UnPackTo(hourToHourT);
		return hourToHourT;
	}

	public void UnPackTo(IHourToHourT _o)
	{
		_o.Start = (Start.HasValue ? Start.Value.UnPack() : null);
		_o.End = (End.HasValue ? End.Value.UnPack() : null);
	}

	public static Offset<IHourToHour> Pack(FlatBufferBuilder builder, IHourToHourT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHour> startOffset = ((_o.Start == null) ? default(Offset<IHour>) : IHour.Pack(builder, _o.Start));
		Offset<IHour> endOffset = ((_o.End == null) ? default(Offset<IHour>) : IHour.Pack(builder, _o.End));
		return CreateIHourToHour(builder, startOffset, endOffset);
	}
}
