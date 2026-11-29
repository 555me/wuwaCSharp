using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEventMusicSubtitle : IFlatbufferObject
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

	public string MusicSubtitleGroupTag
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEndAkEvent
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPostAkEventMusicSubtitle GetRootAsIPostAkEventMusicSubtitle(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEventMusicSubtitle(_bb, default);
	}

	public static IPostAkEventMusicSubtitle GetRootAsIPostAkEventMusicSubtitle(ByteBuffer _bb, IPostAkEventMusicSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEventMusicSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMusicSubtitleGroupTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMusicSubtitleGroupTagArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IPostAkEventMusicSubtitle> CreateIPostAkEventMusicSubtitle(FlatBufferBuilder builder, EPostAkEvent Type = EPostAkEvent.Global, StringOffset MusicSubtitleGroupTagOffset = default(StringOffset), StringOffset AkEventOffset = default(StringOffset), bool IsLoop = false, bool IsEndAkEvent = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAkEvent(builder, AkEventOffset);
		AddMusicSubtitleGroupTag(builder, MusicSubtitleGroupTagOffset);
		AddNullMask(builder, NullMask);
		AddIsEndAkEvent(builder, IsEndAkEvent);
		AddIsLoop(builder, IsLoop);
		AddType(builder, Type);
		return EndIPostAkEventMusicSubtitle(builder);
	}

	public static void StartIPostAkEventMusicSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EPostAkEvent type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMusicSubtitleGroupTag(FlatBufferBuilder builder, StringOffset musicSubtitleGroupTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, musicSubtitleGroupTagOffset.Value, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, akEventOffset.Value, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(3, isLoop, false);
	}

	public static void AddIsEndAkEvent(FlatBufferBuilder builder, bool isEndAkEvent)
	{
		builder.AddBool(4, isEndAkEvent, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPostAkEventMusicSubtitle> EndIPostAkEventMusicSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPostAkEventMusicSubtitle>(builder.EndTable());
	}

	public IPostAkEventMusicSubtitleT UnPack()
	{
		IPostAkEventMusicSubtitleT postAkEventMusicSubtitleT = new IPostAkEventMusicSubtitleT();
		UnPackTo(postAkEventMusicSubtitleT);
		return postAkEventMusicSubtitleT;
	}

	public void UnPackTo(IPostAkEventMusicSubtitleT _o)
	{
		_o.Type = Type;
		_o.MusicSubtitleGroupTag = MusicSubtitleGroupTag;
		_o.AkEvent = AkEvent;
		_o.IsLoop = IsLoop;
		_o.IsEndAkEvent = IsEndAkEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<IPostAkEventMusicSubtitle> Pack(FlatBufferBuilder builder, IPostAkEventMusicSubtitleT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset musicSubtitleGroupTagOffset = ((_o.MusicSubtitleGroupTag == null) ? default(StringOffset) : builder.CreateString(_o.MusicSubtitleGroupTag));
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		return CreateIPostAkEventMusicSubtitle(builder, _o.Type, musicSubtitleGroupTagOffset, akEventOffset, _o.IsLoop, _o.IsEndAkEvent, _o.NullMask);
	}
}
