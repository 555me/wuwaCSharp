using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveUiPauseConfig : IFlatbufferObject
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

	public static ILiveUiPauseConfig GetRootAsILiveUiPauseConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveUiPauseConfig(_bb, default);
	}

	public static ILiveUiPauseConfig GetRootAsILiveUiPauseConfig(ByteBuffer _bb, ILiveUiPauseConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveUiPauseConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveUiPauseConfig> CreateILiveUiPauseConfig(FlatBufferBuilder builder, ELiveUiType Type = ELiveUiType.Start)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILiveUiPauseConfig(builder);
	}

	public static void StartILiveUiPauseConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILiveUiPauseConfig> EndILiveUiPauseConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveUiPauseConfig>(builder.EndTable());
	}

	public ILiveUiPauseConfigT UnPack()
	{
		ILiveUiPauseConfigT liveUiPauseConfigT = new ILiveUiPauseConfigT();
		UnPackTo(liveUiPauseConfigT);
		return liveUiPauseConfigT;
	}

	public void UnPackTo(ILiveUiPauseConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILiveUiPauseConfig> Pack(FlatBufferBuilder builder, ILiveUiPauseConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveUiPauseConfig(builder, _o.Type);
	}
}
