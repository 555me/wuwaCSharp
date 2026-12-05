using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveUnloadDanmakuConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveDanmakuOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveDanmakuOperationType.Load;
			}
			return (ELiveDanmakuOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELiveDanmakuClearType ClearType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELiveDanmakuClearType.FinishCurrent;
			}
			return (ELiveDanmakuClearType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveUnloadDanmakuConfig GetRootAsILiveUnloadDanmakuConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveUnloadDanmakuConfig(_bb, default);
	}

	public static ILiveUnloadDanmakuConfig GetRootAsILiveUnloadDanmakuConfig(ByteBuffer _bb, ILiveUnloadDanmakuConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveUnloadDanmakuConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveUnloadDanmakuConfig> CreateILiveUnloadDanmakuConfig(FlatBufferBuilder builder, ELiveDanmakuOperationType Type = ELiveDanmakuOperationType.Load, ELiveDanmakuClearType ClearType = ELiveDanmakuClearType.FinishCurrent)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddClearType(builder, ClearType);
		AddType(builder, Type);
		return EndILiveUnloadDanmakuConfig(builder);
	}

	public static void StartILiveUnloadDanmakuConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveDanmakuOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddClearType(FlatBufferBuilder builder, ELiveDanmakuClearType clearType)
	{
		builder.AddByte(1, (byte)clearType, (byte)0);
	}

	public static Offset<ILiveUnloadDanmakuConfig> EndILiveUnloadDanmakuConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveUnloadDanmakuConfig>(builder.EndTable());
	}

	public ILiveUnloadDanmakuConfigT UnPack()
	{
		ILiveUnloadDanmakuConfigT liveUnloadDanmakuConfigT = new ILiveUnloadDanmakuConfigT();
		UnPackTo(liveUnloadDanmakuConfigT);
		return liveUnloadDanmakuConfigT;
	}

	public void UnPackTo(ILiveUnloadDanmakuConfigT _o)
	{
		_o.Type = Type;
		_o.ClearType = ClearType;
	}

	public static Offset<ILiveUnloadDanmakuConfig> Pack(FlatBufferBuilder builder, ILiveUnloadDanmakuConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveUnloadDanmakuConfig(builder, _o.Type, _o.ClearType);
	}
}
