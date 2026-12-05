using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackToStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowTrackEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowTrackEndType.ToStart;
			}
			return (EFollowTrackEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowTrackToStart GetRootAsIFollowTrackToStart(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackToStart(_bb, default);
	}

	public static IFollowTrackToStart GetRootAsIFollowTrackToStart(ByteBuffer _bb, IFollowTrackToStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackToStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowTrackToStart> CreateIFollowTrackToStart(FlatBufferBuilder builder, EFollowTrackEndType Type = EFollowTrackEndType.ToStart)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowTrackToStart(builder);
	}

	public static void StartIFollowTrackToStart(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowTrackEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowTrackToStart> EndIFollowTrackToStart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowTrackToStart>(builder.EndTable());
	}

	public IFollowTrackToStartT UnPack()
	{
		IFollowTrackToStartT followTrackToStartT = new IFollowTrackToStartT();
		UnPackTo(followTrackToStartT);
		return followTrackToStartT;
	}

	public void UnPackTo(IFollowTrackToStartT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowTrackToStart> Pack(FlatBufferBuilder builder, IFollowTrackToStartT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowTrackToStart(builder, _o.Type);
	}
}
