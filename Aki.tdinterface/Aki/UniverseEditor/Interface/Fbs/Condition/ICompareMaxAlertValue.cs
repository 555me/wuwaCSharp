using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareMaxAlertValue : IFlatbufferObject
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

	public static ICompareMaxAlertValue GetRootAsICompareMaxAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICompareMaxAlertValue(_bb, default);
	}

	public static ICompareMaxAlertValue GetRootAsICompareMaxAlertValue(ByteBuffer _bb, ICompareMaxAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareMaxAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareMaxAlertValue> CreateICompareMaxAlertValue(FlatBufferBuilder builder, EComparedAlertValueType Type = EComparedAlertValueType.Min)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICompareMaxAlertValue(builder);
	}

	public static void StartICompareMaxAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EComparedAlertValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICompareMaxAlertValue> EndICompareMaxAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareMaxAlertValue>(builder.EndTable());
	}

	public ICompareMaxAlertValueT UnPack()
	{
		ICompareMaxAlertValueT compareMaxAlertValueT = new ICompareMaxAlertValueT();
		UnPackTo(compareMaxAlertValueT);
		return compareMaxAlertValueT;
	}

	public void UnPackTo(ICompareMaxAlertValueT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICompareMaxAlertValue> Pack(FlatBufferBuilder builder, ICompareMaxAlertValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareMaxAlertValue(builder, _o.Type);
	}
}
