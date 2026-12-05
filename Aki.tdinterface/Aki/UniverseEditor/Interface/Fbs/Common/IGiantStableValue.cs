using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantStableValueBoundary Boundary
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantStableValueBoundary.Open;
			}
			return (EGiantStableValueBoundary)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantStableValue GetRootAsIGiantStableValue(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValue(_bb, default);
	}

	public static IGiantStableValue GetRootAsIGiantStableValue(ByteBuffer _bb, IGiantStableValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantStableValue> CreateIGiantStableValue(FlatBufferBuilder builder, EGiantStableValueBoundary Boundary = EGiantStableValueBoundary.Open, int Value = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, Value);
		AddBoundary(builder, Boundary);
		return EndIGiantStableValue(builder);
	}

	public static void StartIGiantStableValue(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBoundary(FlatBufferBuilder builder, EGiantStableValueBoundary boundary)
	{
		builder.AddByte(0, (byte)boundary, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int value)
	{
		builder.AddInt(1, value, 0);
	}

	public static Offset<IGiantStableValue> EndIGiantStableValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantStableValue>(builder.EndTable());
	}

	public IGiantStableValueT UnPack()
	{
		IGiantStableValueT giantStableValueT = new IGiantStableValueT();
		UnPackTo(giantStableValueT);
		return giantStableValueT;
	}

	public void UnPackTo(IGiantStableValueT _o)
	{
		_o.Boundary = Boundary;
		_o.Value = Value;
	}

	public static Offset<IGiantStableValue> Pack(FlatBufferBuilder builder, IGiantStableValueT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantStableValue(builder, _o.Boundary, _o.Value);
	}
}
