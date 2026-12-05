using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveUiShowConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveUiType.Start;
			}
			return (ELiveUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveUiShowConfig GetRootAsILiveUiShowConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveUiShowConfig(_bb, default);
	}

	public static ILiveUiShowConfig GetRootAsILiveUiShowConfig(ByteBuffer _bb, ILiveUiShowConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveUiShowConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveUiShowConfig> CreateILiveUiShowConfig(FlatBufferBuilder builder, ELiveUiType Type = ELiveUiType.Start)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiveUiShowConfig(builder);
	}

	public static void StartILiveUiShowConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiveUiShowConfig> EndILiveUiShowConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveUiShowConfig>(builder.EndTable());
	}

	public ILiveUiShowConfigT UnPack()
	{
		ILiveUiShowConfigT liveUiShowConfigT = new ILiveUiShowConfigT();
		UnPackTo(liveUiShowConfigT);
		return liveUiShowConfigT;
	}

	public void UnPackTo(ILiveUiShowConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiveUiShowConfig> Pack(FlatBufferBuilder builder, ILiveUiShowConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveUiShowConfig(builder, _o.Type);
	}
}
