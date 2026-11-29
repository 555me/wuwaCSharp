using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Name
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

	public IFindSunSpiritLevelConfig? Level
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFindSunSpiritLevelConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFindSunSpiritConfig GetRootAsIFindSunSpiritConfig(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritConfig(_bb, default);
	}

	public static IFindSunSpiritConfig GetRootAsIFindSunSpiritConfig(ByteBuffer _bb, IFindSunSpiritConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFindSunSpiritConfig> CreateIFindSunSpiritConfig(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), Offset<IFindSunSpiritLevelConfig> LevelOffset = default(Offset<IFindSunSpiritLevelConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevel(builder, LevelOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		return EndIFindSunSpiritConfig(builder);
	}

	public static void StartIFindSunSpiritConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddLevel(FlatBufferBuilder builder, Offset<IFindSunSpiritLevelConfig> levelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelOffset.Value, 0);
	}

	public static Offset<IFindSunSpiritConfig> EndIFindSunSpiritConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritConfig>(builder.EndTable());
	}

	public IFindSunSpiritConfigT UnPack()
	{
		IFindSunSpiritConfigT findSunSpiritConfigT = new IFindSunSpiritConfigT();
		UnPackTo(findSunSpiritConfigT);
		return findSunSpiritConfigT;
	}

	public void UnPackTo(IFindSunSpiritConfigT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.Level = (Level.HasValue ? Level.Value.UnPack() : null);
	}

	public static Offset<IFindSunSpiritConfig> Pack(FlatBufferBuilder builder, IFindSunSpiritConfigT _o)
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
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		Offset<IFindSunSpiritLevelConfig> levelOffset = ((_o.Level == null) ? default(Offset<IFindSunSpiritLevelConfig>) : IFindSunSpiritLevelConfig.Pack(builder, _o.Level));
		return CreateIFindSunSpiritConfig(builder, _o.Id, nameOffset, levelOffset);
	}
}
