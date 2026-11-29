using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareMinAlertValue : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareMinAlertValue GetRootAsICompareMinAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICompareMinAlertValue(_bb, default);
	}

	public static ICompareMinAlertValue GetRootAsICompareMinAlertValue(ByteBuffer _bb, ICompareMinAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareMinAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareMinAlertValue> CreateICompareMinAlertValue(FlatBufferBuilder builder, EComparedAlertValueType Type = EComparedAlertValueType.Min)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICompareMinAlertValue(builder);
	}

	public static void StartICompareMinAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EComparedAlertValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICompareMinAlertValue> EndICompareMinAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareMinAlertValue>(builder.EndTable());
	}

	public ICompareMinAlertValueT UnPack()
	{
		ICompareMinAlertValueT compareMinAlertValueT = new ICompareMinAlertValueT();
		UnPackTo(compareMinAlertValueT);
		return compareMinAlertValueT;
	}

	public void UnPackTo(ICompareMinAlertValueT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICompareMinAlertValue> Pack(FlatBufferBuilder builder, ICompareMinAlertValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareMinAlertValue(builder, _o.Type);
	}
}
