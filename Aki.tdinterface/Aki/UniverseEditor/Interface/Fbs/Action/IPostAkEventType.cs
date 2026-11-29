using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEventType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPostAkEvent Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPostAkEvent.Global;
			}
			return (EPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPostAkEventType GetRootAsIPostAkEventType(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEventType(_bb, default);
	}

	public static IPostAkEventType GetRootAsIPostAkEventType(ByteBuffer _bb, IPostAkEventType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEventType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPostAkEventType> CreateIPostAkEventType(FlatBufferBuilder builder, EPostAkEvent Type = EPostAkEvent.Global)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPostAkEventType(builder);
	}

	public static void StartIPostAkEventType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPostAkEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPostAkEventType> EndIPostAkEventType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPostAkEventType>(builder.EndTable());
	}

	public IPostAkEventTypeT UnPack()
	{
		IPostAkEventTypeT postAkEventTypeT = new IPostAkEventTypeT();
		UnPackTo(postAkEventTypeT);
		return postAkEventTypeT;
	}

	public void UnPackTo(IPostAkEventTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPostAkEventType> Pack(FlatBufferBuilder builder, IPostAkEventTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPostAkEventType(builder, _o.Type);
	}
}
