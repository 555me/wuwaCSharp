using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MarkId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string MapBgPath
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

	public static ILevelPlayMark GetRootAsILevelPlayMark(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayMark(_bb, default);
	}

	public static ILevelPlayMark GetRootAsILevelPlayMark(ByteBuffer _bb, ILevelPlayMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMapBgPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMapBgPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILevelPlayMark> CreateILevelPlayMark(FlatBufferBuilder builder, int MarkId = 0, StringOffset MapBgPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMapBgPath(builder, MapBgPathOffset);
		AddMarkId(builder, MarkId);
		return EndILevelPlayMark(builder);
	}

	public static void StartILevelPlayMark(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMarkId(FlatBufferBuilder builder, int markId)
	{
		builder.AddInt(0, markId, 0);
	}

	public static void AddMapBgPath(FlatBufferBuilder builder, StringOffset mapBgPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mapBgPathOffset.Value, 0);
	}

	public static Offset<ILevelPlayMark> EndILevelPlayMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayMark>(builder.EndTable());
	}

	public ILevelPlayMarkT UnPack()
	{
		ILevelPlayMarkT levelPlayMarkT = new ILevelPlayMarkT();
		UnPackTo(levelPlayMarkT);
		return levelPlayMarkT;
	}

	public void UnPackTo(ILevelPlayMarkT _o)
	{
		_o.MarkId = MarkId;
		_o.MapBgPath = MapBgPath;
	}

	public static Offset<ILevelPlayMark> Pack(FlatBufferBuilder builder, ILevelPlayMarkT _o)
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
		StringOffset mapBgPathOffset = ((_o.MapBgPath == null) ? default(StringOffset) : builder.CreateString(_o.MapBgPath));
		return CreateILevelPlayMark(builder, _o.MarkId, mapBgPathOffset);
	}
}
