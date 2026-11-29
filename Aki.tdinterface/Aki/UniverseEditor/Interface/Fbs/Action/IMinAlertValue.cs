using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMinAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EValueChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EValueChangeType.AddOrSub;
			}
			return (EValueChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMinAlertValue GetRootAsIMinAlertValue(ByteBuffer _bb)
	{
		return GetRootAsIMinAlertValue(_bb, default);
	}

	public static IMinAlertValue GetRootAsIMinAlertValue(ByteBuffer _bb, IMinAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMinAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMinAlertValue> CreateIMinAlertValue(FlatBufferBuilder builder, EValueChangeType Type = EValueChangeType.AddOrSub)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMinAlertValue(builder);
	}

	public static void StartIMinAlertValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EValueChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMinAlertValue> EndIMinAlertValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMinAlertValue>(builder.EndTable());
	}

	public IMinAlertValueT UnPack()
	{
		IMinAlertValueT minAlertValueT = new IMinAlertValueT();
		UnPackTo(minAlertValueT);
		return minAlertValueT;
	}

	public void UnPackTo(IMinAlertValueT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMinAlertValue> Pack(FlatBufferBuilder builder, IMinAlertValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMinAlertValue(builder, _o.Type);
	}
}
