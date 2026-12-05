using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectModeBase : IFlatbufferObject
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

	public static ICircuitConnectModeBase GetRootAsICircuitConnectModeBase(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectModeBase(_bb, default);
	}

	public static ICircuitConnectModeBase GetRootAsICircuitConnectModeBase(ByteBuffer _bb, ICircuitConnectModeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectModeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectModeBase> CreateICircuitConnectModeBase(FlatBufferBuilder builder, ECircuitConnectMode Type = ECircuitConnectMode.TwoRings)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICircuitConnectModeBase(builder);
	}

	public static void StartICircuitConnectModeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICircuitConnectModeBase> EndICircuitConnectModeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectModeBase>(builder.EndTable());
	}

	public ICircuitConnectModeBaseT UnPack()
	{
		ICircuitConnectModeBaseT circuitConnectModeBaseT = new ICircuitConnectModeBaseT();
		UnPackTo(circuitConnectModeBaseT);
		return circuitConnectModeBaseT;
	}

	public void UnPackTo(ICircuitConnectModeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICircuitConnectModeBase> Pack(FlatBufferBuilder builder, ICircuitConnectModeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectModeBase(builder, _o.Type);
	}
}
