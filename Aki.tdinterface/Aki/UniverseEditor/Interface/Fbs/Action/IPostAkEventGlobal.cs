using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEventGlobal : IFlatbufferObject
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

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPostAkEventGlobal GetRootAsIPostAkEventGlobal(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEventGlobal(_bb, default);
	}

	public static IPostAkEventGlobal GetRootAsIPostAkEventGlobal(ByteBuffer _bb, IPostAkEventGlobal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEventGlobal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPostAkEventGlobal> CreateIPostAkEventGlobal(FlatBufferBuilder builder, EPostAkEvent Type = EPostAkEvent.Global, StringOffset AkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAkEvent(builder, AkEventOffset);
		AddType(builder, Type);
		return EndIPostAkEventGlobal(builder);
	}

	public static void StartIPostAkEventGlobal(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPostAkEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, akEventOffset.Value, 0);
	}

	public static Offset<IPostAkEventGlobal> EndIPostAkEventGlobal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPostAkEventGlobal>(builder.EndTable());
	}

	public IPostAkEventGlobalT UnPack()
	{
		IPostAkEventGlobalT postAkEventGlobalT = new IPostAkEventGlobalT();
		UnPackTo(postAkEventGlobalT);
		return postAkEventGlobalT;
	}

	public void UnPackTo(IPostAkEventGlobalT _o)
	{
		_o.Type = Type;
		_o.AkEvent = AkEvent;
	}

	public static Offset<IPostAkEventGlobal> Pack(FlatBufferBuilder builder, IPostAkEventGlobalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIPostAkEventGlobal(builder, _o.Type, akEventOffset);
	}
}
