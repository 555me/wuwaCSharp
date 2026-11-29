using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IGraph3dNormal? GraphConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGraph3dNormal).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGraph3dComponent GetRootAsIGraph3dComponent(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dComponent(_bb, default);
	}

	public static IGraph3dComponent GetRootAsIGraph3dComponent(ByteBuffer _bb, IGraph3dComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGraph3dComponent> CreateIGraph3dComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IGraph3dNormal> GraphConfigOffset = default(Offset<IGraph3dNormal>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGraphConfig(builder, GraphConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIGraph3dComponent(builder);
	}

	public static void StartIGraph3dComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddGraphConfig(FlatBufferBuilder builder, Offset<IGraph3dNormal> graphConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, graphConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IGraph3dComponent> EndIGraph3dComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGraph3dComponent>(builder.EndTable());
	}

	public IGraph3dComponentT UnPack()
	{
		IGraph3dComponentT graph3dComponentT = new IGraph3dComponentT();
		UnPackTo(graph3dComponentT);
		return graph3dComponentT;
	}

	public void UnPackTo(IGraph3dComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.GraphConfig = (GraphConfig.HasValue ? GraphConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGraph3dComponent> Pack(FlatBufferBuilder builder, IGraph3dComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGraph3dNormal> graphConfigOffset = ((_o.GraphConfig == null) ? default(Offset<IGraph3dNormal>) : IGraph3dNormal.Pack(builder, _o.GraphConfig));
		return CreateIGraph3dComponent(builder, _o.Disabled, graphConfigOffset, _o.NullMask);
	}
}
