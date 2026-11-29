using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackEndType : IFlatbufferObject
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

	public static IFollowTrackEndType GetRootAsIFollowTrackEndType(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackEndType(_bb, default);
	}

	public static IFollowTrackEndType GetRootAsIFollowTrackEndType(ByteBuffer _bb, IFollowTrackEndType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackEndType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowTrackEndType> CreateIFollowTrackEndType(FlatBufferBuilder builder, EFollowTrackEndType Type = EFollowTrackEndType.ToStart)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFollowTrackEndType(builder);
	}

	public static void StartIFollowTrackEndType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowTrackEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFollowTrackEndType> EndIFollowTrackEndType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowTrackEndType>(builder.EndTable());
	}

	public IFollowTrackEndTypeT UnPack()
	{
		IFollowTrackEndTypeT followTrackEndTypeT = new IFollowTrackEndTypeT();
		UnPackTo(followTrackEndTypeT);
		return followTrackEndTypeT;
	}

	public void UnPackTo(IFollowTrackEndTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFollowTrackEndType> Pack(FlatBufferBuilder builder, IFollowTrackEndTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFollowTrackEndType(builder, _o.Type);
	}
}
