using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ICircuitConnectStraightAsset : IFlatbufferObject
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

	public static ICircuitConnectStraightAsset GetRootAsICircuitConnectStraightAsset(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectStraightAsset(_bb, default);
	}

	public static ICircuitConnectStraightAsset GetRootAsICircuitConnectStraightAsset(ByteBuffer _bb, ICircuitConnectStraightAsset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectStraightAsset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectStraightAsset> CreateICircuitConnectStraightAsset(FlatBufferBuilder builder, ECircuitConnectElementType Type = ECircuitConnectElementType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICircuitConnectStraightAsset(builder);
	}

	public static void StartICircuitConnectStraightAsset(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectElementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICircuitConnectStraightAsset> EndICircuitConnectStraightAsset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectStraightAsset>(builder.EndTable());
	}

	public ICircuitConnectStraightAssetT UnPack()
	{
		ICircuitConnectStraightAssetT circuitConnectStraightAssetT = new ICircuitConnectStraightAssetT();
		UnPackTo(circuitConnectStraightAssetT);
		return circuitConnectStraightAssetT;
	}

	public void UnPackTo(ICircuitConnectStraightAssetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICircuitConnectStraightAsset> Pack(FlatBufferBuilder builder, ICircuitConnectStraightAssetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectStraightAsset(builder, _o.Type);
	}
}
