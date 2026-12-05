using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IEllipseConeRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float HorizontalAngle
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

	public float VerticalAngle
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

	public static IEllipseConeRange GetRootAsIEllipseConeRange(ByteBuffer _bb)
	{
		return GetRootAsIEllipseConeRange(_bb, default);
	}

	public static IEllipseConeRange GetRootAsIEllipseConeRange(ByteBuffer _bb, IEllipseConeRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEllipseConeRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEllipseConeRange> CreateIEllipseConeRange(FlatBufferBuilder builder, float HorizontalAngle = 0f, float VerticalAngle = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVerticalAngle(builder, VerticalAngle);
		AddHorizontalAngle(builder, HorizontalAngle);
		return EndIEllipseConeRange(builder);
	}

	public static void StartIEllipseConeRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddHorizontalAngle(FlatBufferBuilder builder, float horizontalAngle)
	{
		builder.AddFloat(0, horizontalAngle, 0.0);
	}

	public static void AddVerticalAngle(FlatBufferBuilder builder, float verticalAngle)
	{
		builder.AddFloat(1, verticalAngle, 0.0);
	}

	public static Offset<IEllipseConeRange> EndIEllipseConeRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEllipseConeRange>(builder.EndTable());
	}

	public IEllipseConeRangeT UnPack()
	{
		IEllipseConeRangeT ellipseConeRangeT = new IEllipseConeRangeT();
		UnPackTo(ellipseConeRangeT);
		return ellipseConeRangeT;
	}

	public void UnPackTo(IEllipseConeRangeT _o)
	{
		_o.HorizontalAngle = HorizontalAngle;
		_o.VerticalAngle = VerticalAngle;
	}

	public static Offset<IEllipseConeRange> Pack(FlatBufferBuilder builder, IEllipseConeRangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEllipseConeRange(builder, _o.HorizontalAngle, _o.VerticalAngle);
	}
}
