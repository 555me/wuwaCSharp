using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEventMap : IFlatbufferObject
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

	public IPlayMapMusic? MapEventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayMapMusic).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string AkEvent
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPostAkEventMap GetRootAsIPostAkEventMap(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEventMap(_bb, default);
	}

	public static IPostAkEventMap GetRootAsIPostAkEventMap(ByteBuffer _bb, IPostAkEventMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEventMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IPostAkEventMap> CreateIPostAkEventMap(FlatBufferBuilder builder, EPostAkEvent Type = EPostAkEvent.Global, Offset<IPlayMapMusic> MapEventTypeOffset = default(Offset<IPlayMapMusic>), StringOffset AkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAkEvent(builder, AkEventOffset);
		AddMapEventType(builder, MapEventTypeOffset);
		AddType(builder, Type);
		return EndIPostAkEventMap(builder);
	}

	public static void StartIPostAkEventMap(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPostAkEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMapEventType(FlatBufferBuilder builder, Offset<IPlayMapMusic> mapEventTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mapEventTypeOffset.Value, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, akEventOffset.Value, 0);
	}

	public static Offset<IPostAkEventMap> EndIPostAkEventMap(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPostAkEventMap>(builder.EndTable());
	}

	public IPostAkEventMapT UnPack()
	{
		IPostAkEventMapT postAkEventMapT = new IPostAkEventMapT();
		UnPackTo(postAkEventMapT);
		return postAkEventMapT;
	}

	public void UnPackTo(IPostAkEventMapT _o)
	{
		_o.Type = Type;
		_o.MapEventType = (MapEventType.HasValue ? MapEventType.Value.UnPack() : null);
		_o.AkEvent = AkEvent;
	}

	public static Offset<IPostAkEventMap> Pack(FlatBufferBuilder builder, IPostAkEventMapT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayMapMusic> mapEventTypeOffset = ((_o.MapEventType == null) ? default(Offset<IPlayMapMusic>) : IPlayMapMusic.Pack(builder, _o.MapEventType));
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIPostAkEventMap(builder, _o.Type, mapEventTypeOffset, akEventOffset);
	}
}
