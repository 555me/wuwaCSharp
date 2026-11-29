using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPortraitPosPreset : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PosX
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PosY
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelPortraitPosPreset GetRootAsIVisualNovelPortraitPosPreset(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPortraitPosPreset(_bb, default);
	}

	public static IVisualNovelPortraitPosPreset GetRootAsIVisualNovelPortraitPosPreset(ByteBuffer _bb, IVisualNovelPortraitPosPreset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPortraitPosPreset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IVisualNovelPortraitPosPreset> CreateIVisualNovelPortraitPosPreset(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), int PosX = 0, int PosY = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPosY(builder, PosY);
		AddPosX(builder, PosX);
		AddName(builder, NameOffset);
		return EndIVisualNovelPortraitPosPreset(builder);
	}

	public static void StartIVisualNovelPortraitPosPreset(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddPosX(FlatBufferBuilder builder, int posX)
	{
		builder.AddInt(1, posX, 0);
	}

	public static void AddPosY(FlatBufferBuilder builder, int posY)
	{
		builder.AddInt(2, posY, 0);
	}

	public static Offset<IVisualNovelPortraitPosPreset> EndIVisualNovelPortraitPosPreset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPortraitPosPreset>(builder.EndTable());
	}

	public IVisualNovelPortraitPosPresetT UnPack()
	{
		IVisualNovelPortraitPosPresetT visualNovelPortraitPosPresetT = new IVisualNovelPortraitPosPresetT();
		UnPackTo(visualNovelPortraitPosPresetT);
		return visualNovelPortraitPosPresetT;
	}

	public void UnPackTo(IVisualNovelPortraitPosPresetT _o)
	{
		_o.Name = Name;
		_o.PosX = PosX;
		_o.PosY = PosY;
	}

	public static Offset<IVisualNovelPortraitPosPreset> Pack(FlatBufferBuilder builder, IVisualNovelPortraitPosPresetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		return CreateIVisualNovelPortraitPosPreset(builder, nameOffset, _o.PosX, _o.PosY);
	}
}
