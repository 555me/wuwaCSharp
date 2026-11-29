using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectThreeRings : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECircuitConnectMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECircuitConnectMode.TwoRings;
			}
			return (ECircuitConnectMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectThreeRings GetRootAsICircuitConnectThreeRings(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectThreeRings(_bb, default);
	}

	public static ICircuitConnectThreeRings GetRootAsICircuitConnectThreeRings(ByteBuffer _bb, ICircuitConnectThreeRings obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectThreeRings __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectThreeRings> CreateICircuitConnectThreeRings(FlatBufferBuilder builder, ECircuitConnectMode Type = ECircuitConnectMode.TwoRings)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICircuitConnectThreeRings(builder);
	}

	public static void StartICircuitConnectThreeRings(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICircuitConnectThreeRings> EndICircuitConnectThreeRings(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectThreeRings>(builder.EndTable());
	}

	public ICircuitConnectThreeRingsT UnPack()
	{
		ICircuitConnectThreeRingsT circuitConnectThreeRingsT = new ICircuitConnectThreeRingsT();
		UnPackTo(circuitConnectThreeRingsT);
		return circuitConnectThreeRingsT;
	}

	public void UnPackTo(ICircuitConnectThreeRingsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICircuitConnectThreeRings> Pack(FlatBufferBuilder builder, ICircuitConnectThreeRingsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectThreeRings(builder, _o.Type);
	}
}
