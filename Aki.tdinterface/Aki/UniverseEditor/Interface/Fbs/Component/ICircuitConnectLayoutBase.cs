using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectLayoutBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECircuitConnectElementType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECircuitConnectElementType.Straight;
			}
			return (ECircuitConnectElementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectLayoutBase GetRootAsICircuitConnectLayoutBase(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectLayoutBase(_bb, default);
	}

	public static ICircuitConnectLayoutBase GetRootAsICircuitConnectLayoutBase(ByteBuffer _bb, ICircuitConnectLayoutBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectLayoutBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectLayoutBase> CreateICircuitConnectLayoutBase(FlatBufferBuilder builder, ECircuitConnectElementType Type = ECircuitConnectElementType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICircuitConnectLayoutBase(builder);
	}

	public static void StartICircuitConnectLayoutBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectElementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICircuitConnectLayoutBase> EndICircuitConnectLayoutBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectLayoutBase>(builder.EndTable());
	}

	public ICircuitConnectLayoutBaseT UnPack()
	{
		ICircuitConnectLayoutBaseT circuitConnectLayoutBaseT = new ICircuitConnectLayoutBaseT();
		UnPackTo(circuitConnectLayoutBaseT);
		return circuitConnectLayoutBaseT;
	}

	public void UnPackTo(ICircuitConnectLayoutBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICircuitConnectLayoutBase> Pack(FlatBufferBuilder builder, ICircuitConnectLayoutBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectLayoutBase(builder, _o.Type);
	}
}
