using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareCustomAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EComparedAlertValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EComparedAlertValueType.Min;
			}
			return (EComparedAlertValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float CompareValue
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

	public static ICompareCustomAlertValue GetRootAsICompareCustomAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICompareCustomAlertValue(_bb, default);
	}

	public static ICompareCustomAlertValue GetRootAsICompareCustomAlertValue(ByteBuffer _bb, ICompareCustomAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareCustomAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareCustomAlertValue> CreateICompareCustomAlertValue(FlatBufferBuilder builder, EComparedAlertValueType Type = EComparedAlertValueType.Min, float CompareValue = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCompareValue(builder, CompareValue);
		AddType(builder, Type);
		return EndICompareCustomAlertValue(builder);
	}

	public static void StartICompareCustomAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EComparedAlertValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompareValue(FlatBufferBuilder builder, float compareValue)
	{
		builder.AddFloat(1, compareValue, 0.0);
	}

	public static Offset<ICompareCustomAlertValue> EndICompareCustomAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareCustomAlertValue>(builder.EndTable());
	}

	public ICompareCustomAlertValueT UnPack()
	{
		ICompareCustomAlertValueT compareCustomAlertValueT = new ICompareCustomAlertValueT();
		UnPackTo(compareCustomAlertValueT);
		return compareCustomAlertValueT;
	}

	public void UnPackTo(ICompareCustomAlertValueT _o)
	{
		_o.Type = Type;
		_o.CompareValue = CompareValue;
	}

	public static Offset<ICompareCustomAlertValue> Pack(FlatBufferBuilder builder, ICompareCustomAlertValueT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareCustomAlertValue(builder, _o.Type, _o.CompareValue);
	}
}
