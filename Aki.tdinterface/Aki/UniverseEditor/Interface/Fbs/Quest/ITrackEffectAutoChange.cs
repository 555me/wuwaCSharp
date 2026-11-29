using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackEffectAutoChange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackEffectType.AutoChange;
			}
			return (ETrackEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnterRange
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

	public int LeaveRange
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

	public static ITrackEffectAutoChange GetRootAsITrackEffectAutoChange(ByteBuffer _bb)
	{
		return GetRootAsITrackEffectAutoChange(_bb, default);
	}

	public static ITrackEffectAutoChange GetRootAsITrackEffectAutoChange(ByteBuffer _bb, ITrackEffectAutoChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackEffectAutoChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackEffectAutoChange> CreateITrackEffectAutoChange(FlatBufferBuilder builder, ETrackEffectType Type = ETrackEffectType.AutoChange, int EnterRange = 0, int LeaveRange = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLeaveRange(builder, LeaveRange);
		AddEnterRange(builder, EnterRange);
		AddType(builder, Type);
		return EndITrackEffectAutoChange(builder);
	}

	public static void StartITrackEffectAutoChange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnterRange(FlatBufferBuilder builder, int enterRange)
	{
		builder.AddInt(1, enterRange, 0);
	}

	public static void AddLeaveRange(FlatBufferBuilder builder, int leaveRange)
	{
		builder.AddInt(2, leaveRange, 0);
	}

	public static Offset<ITrackEffectAutoChange> EndITrackEffectAutoChange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackEffectAutoChange>(builder.EndTable());
	}

	public ITrackEffectAutoChangeT UnPack()
	{
		ITrackEffectAutoChangeT trackEffectAutoChangeT = new ITrackEffectAutoChangeT();
		UnPackTo(trackEffectAutoChangeT);
		return trackEffectAutoChangeT;
	}

	public void UnPackTo(ITrackEffectAutoChangeT _o)
	{
		_o.Type = Type;
		_o.EnterRange = EnterRange;
		_o.LeaveRange = LeaveRange;
	}

	public static Offset<ITrackEffectAutoChange> Pack(FlatBufferBuilder builder, ITrackEffectAutoChangeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrackEffectAutoChange(builder, _o.Type, _o.EnterRange, _o.LeaveRange);
	}
}
