using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackAreaText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Show
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Tid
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

	public static ITrackAreaText GetRootAsITrackAreaText(ByteBuffer _bb)
	{
		return GetRootAsITrackAreaText(_bb, default);
	}

	public static ITrackAreaText GetRootAsITrackAreaText(ByteBuffer _bb, ITrackAreaText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackAreaText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITrackAreaText> CreateITrackAreaText(FlatBufferBuilder builder, bool Show = false, StringOffset TidOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTid(builder, TidOffset);
		AddShow(builder, Show);
		return EndITrackAreaText(builder);
	}

	public static void StartITrackAreaText(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddShow(FlatBufferBuilder builder, bool show)
	{
		builder.AddBool(0, show, false);
	}

	public static void AddTid(FlatBufferBuilder builder, StringOffset tidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidOffset.Value, 0);
	}

	public static Offset<ITrackAreaText> EndITrackAreaText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackAreaText>(builder.EndTable());
	}

	public ITrackAreaTextT UnPack()
	{
		ITrackAreaTextT trackAreaTextT = new ITrackAreaTextT();
		UnPackTo(trackAreaTextT);
		return trackAreaTextT;
	}

	public void UnPackTo(ITrackAreaTextT _o)
	{
		_o.Show = Show;
		_o.Tid = Tid;
	}

	public static Offset<ITrackAreaText> Pack(FlatBufferBuilder builder, ITrackAreaTextT _o)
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
		StringOffset tidOffset = ((_o.Tid == null) ? default(StringOffset) : builder.CreateString(_o.Tid));
		return CreateITrackAreaText(builder, _o.Show, tidOffset);
	}
}
