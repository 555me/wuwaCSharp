using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoRenderPortalMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENoRenderPortalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENoRenderPortalType.Static;
			}
			return (ENoRenderPortalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPortalModel.A;
			}
			return (EPortalModel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INoRenderPortalMode GetRootAsINoRenderPortalMode(ByteBuffer _bb)
	{
		return GetRootAsINoRenderPortalMode(_bb, default);
	}

	public static INoRenderPortalMode GetRootAsINoRenderPortalMode(ByteBuffer _bb, INoRenderPortalMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoRenderPortalMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INoRenderPortalMode> CreateINoRenderPortalMode(FlatBufferBuilder builder, ENoRenderPortalType Type = ENoRenderPortalType.Static, EPortalModel PortalModel = EPortalModel.A)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPortalModel(builder, PortalModel);
		AddType(builder, Type);
		return EndINoRenderPortalMode(builder);
	}

	public static void StartINoRenderPortalMode(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENoRenderPortalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPortalModel(FlatBufferBuilder builder, EPortalModel portalModel)
	{
		builder.AddByte(1, (byte)portalModel, (byte)0);
	}

	public static Offset<INoRenderPortalMode> EndINoRenderPortalMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoRenderPortalMode>(builder.EndTable());
	}

	public INoRenderPortalModeT UnPack()
	{
		INoRenderPortalModeT noRenderPortalModeT = new INoRenderPortalModeT();
		UnPackTo(noRenderPortalModeT);
		return noRenderPortalModeT;
	}

	public void UnPackTo(INoRenderPortalModeT _o)
	{
		_o.Type = Type;
		_o.PortalModel = PortalModel;
	}

	public static Offset<INoRenderPortalMode> Pack(FlatBufferBuilder builder, INoRenderPortalModeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINoRenderPortalMode(builder, _o.Type, _o.PortalModel);
	}
}
