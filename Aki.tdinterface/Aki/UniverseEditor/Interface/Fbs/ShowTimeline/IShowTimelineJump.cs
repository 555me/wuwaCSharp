using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineJump : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineActionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineActionType.Skill;
			}
			return (EShowTimelineActionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTimelineJump GetRootAsIShowTimelineJump(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineJump(_bb, default);
	}

	public static IShowTimelineJump GetRootAsIShowTimelineJump(ByteBuffer _bb, IShowTimelineJump obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineJump __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTimelineJump> CreateIShowTimelineJump(FlatBufferBuilder builder, EShowTimelineActionType Type = EShowTimelineActionType.Skill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIShowTimelineJump(builder);
	}

	public static void StartIShowTimelineJump(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTimelineActionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IShowTimelineJump> EndIShowTimelineJump(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineJump>(builder.EndTable());
	}

	public IShowTimelineJumpT UnPack()
	{
		IShowTimelineJumpT showTimelineJumpT = new IShowTimelineJumpT();
		UnPackTo(showTimelineJumpT);
		return showTimelineJumpT;
	}

	public void UnPackTo(IShowTimelineJumpT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IShowTimelineJump> Pack(FlatBufferBuilder builder, IShowTimelineJumpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTimelineJump(builder, _o.Type);
	}
}
