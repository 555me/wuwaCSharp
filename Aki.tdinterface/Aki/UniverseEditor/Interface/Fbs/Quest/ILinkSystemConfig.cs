using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILinkSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LinkDataId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILinkSystemConfig GetRootAsILinkSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsILinkSystemConfig(_bb, default);
	}

	public static ILinkSystemConfig GetRootAsILinkSystemConfig(ByteBuffer _bb, ILinkSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILinkSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILinkSystemConfig> CreateILinkSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem, int LinkDataId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLinkDataId(builder, LinkDataId);
		AddType(builder, Type);
		return EndILinkSystemConfig(builder);
	}

	public static void StartILinkSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkDataId(FlatBufferBuilder builder, int linkDataId)
	{
		builder.AddInt(1, linkDataId, 0);
	}

	public static Offset<ILinkSystemConfig> EndILinkSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILinkSystemConfig>(builder.EndTable());
	}

	public ILinkSystemConfigT UnPack()
	{
		ILinkSystemConfigT linkSystemConfigT = new ILinkSystemConfigT();
		UnPackTo(linkSystemConfigT);
		return linkSystemConfigT;
	}

	public void UnPackTo(ILinkSystemConfigT _o)
	{
		_o.Type = Type;
		_o.LinkDataId = LinkDataId;
	}

	public static Offset<ILinkSystemConfig> Pack(FlatBufferBuilder builder, ILinkSystemConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILinkSystemConfig(builder, _o.Type, _o.LinkDataId);
	}
}
