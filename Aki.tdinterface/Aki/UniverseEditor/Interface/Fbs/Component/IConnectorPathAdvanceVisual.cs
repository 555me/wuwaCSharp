using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPathAdvanceVisual : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConnectorPathAdvanceVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return (EConnectorPathAdvanceVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConnectorPathAdvanceVisual GetRootAsIConnectorPathAdvanceVisual(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPathAdvanceVisual(_bb, default);
	}

	public static IConnectorPathAdvanceVisual GetRootAsIConnectorPathAdvanceVisual(ByteBuffer _bb, IConnectorPathAdvanceVisual obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPathAdvanceVisual __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConnectorPathAdvanceVisual> CreateIConnectorPathAdvanceVisual(FlatBufferBuilder builder, EConnectorPathAdvanceVisualType Type = EConnectorPathAdvanceVisualType.VasePlant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConnectorPathAdvanceVisual(builder);
	}

	public static void StartIConnectorPathAdvanceVisual(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConnectorPathAdvanceVisualType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConnectorPathAdvanceVisual> EndIConnectorPathAdvanceVisual(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorPathAdvanceVisual>(builder.EndTable());
	}

	public IConnectorPathAdvanceVisualT UnPack()
	{
		IConnectorPathAdvanceVisualT connectorPathAdvanceVisualT = new IConnectorPathAdvanceVisualT();
		UnPackTo(connectorPathAdvanceVisualT);
		return connectorPathAdvanceVisualT;
	}

	public void UnPackTo(IConnectorPathAdvanceVisualT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConnectorPathAdvanceVisual> Pack(FlatBufferBuilder builder, IConnectorPathAdvanceVisualT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConnectorPathAdvanceVisual(builder, _o.Type);
	}
}
