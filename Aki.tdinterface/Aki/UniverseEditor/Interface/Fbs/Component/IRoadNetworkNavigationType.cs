using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoadNetworkNavigationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoadNetworkNavigationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoadNetworkNavigationType.Traffic;
			}
			return (ERoadNetworkNavigationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoadNetworkNavigationType GetRootAsIRoadNetworkNavigationType(ByteBuffer _bb)
	{
		return GetRootAsIRoadNetworkNavigationType(_bb, default);
	}

	public static IRoadNetworkNavigationType GetRootAsIRoadNetworkNavigationType(ByteBuffer _bb, IRoadNetworkNavigationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoadNetworkNavigationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoadNetworkNavigationType> CreateIRoadNetworkNavigationType(FlatBufferBuilder builder, ERoadNetworkNavigationType Type = ERoadNetworkNavigationType.Traffic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoadNetworkNavigationType(builder);
	}

	public static void StartIRoadNetworkNavigationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoadNetworkNavigationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoadNetworkNavigationType> EndIRoadNetworkNavigationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoadNetworkNavigationType>(builder.EndTable());
	}

	public IRoadNetworkNavigationTypeT UnPack()
	{
		IRoadNetworkNavigationTypeT roadNetworkNavigationTypeT = new IRoadNetworkNavigationTypeT();
		UnPackTo(roadNetworkNavigationTypeT);
		return roadNetworkNavigationTypeT;
	}

	public void UnPackTo(IRoadNetworkNavigationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoadNetworkNavigationType> Pack(FlatBufferBuilder builder, IRoadNetworkNavigationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoadNetworkNavigationType(builder, _o.Type);
	}
}
