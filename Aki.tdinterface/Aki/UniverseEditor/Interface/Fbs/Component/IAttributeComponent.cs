using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttributeComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int PropertyId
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

	public int MonsterPropExtraRateId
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

	public int MonsterPropGrowthId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Level
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MoraleLevel
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HonamiStoryMonsterGrowth
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FlagChallengeMonsterLevel
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RageModeId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HardnessModeId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WorldLevelBonusId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IgnoreFightMusic
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IFightMusicsSwitchByTagList? FightMusics
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IFightMusicsSwitchByTagList).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string FightMusic
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool FightMusicBanRadioMusic
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int AppendBuffIdsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TWorldLevelBonus WorldLevelBonusTypeType
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return TWorldLevelBonus.NONE;
			}
			return (TWorldLevelBonus)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(40);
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

	public static IAttributeComponent GetRootAsIAttributeComponent(ByteBuffer _bb)
	{
		return GetRootAsIAttributeComponent(_bb, default);
	}

	public static IAttributeComponent GetRootAsIAttributeComponent(ByteBuffer _bb, IAttributeComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttributeComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFightMusicBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetFightMusicArray()
	{
		return __p.__vector_as_array<byte>(30);
	}

	public long AppendBuffIds(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetAppendBuffIdsBytes()
	{
		return __p.__vector_as_span<long>(34, 8);
	}

	public long[] GetAppendBuffIdsArray()
	{
		return __p.__vector_as_array<long>(34);
	}

	public TTable? WorldLevelBonusType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAreaBouns WorldLevelBonusTypeAsIAreaBouns()
	{
		return this.WorldLevelBonusType<IAreaBouns>().Value;
	}

	public IWorldLevelTable WorldLevelBonusTypeAsIWorldLevelTable()
	{
		return this.WorldLevelBonusType<IWorldLevelTable>().Value;
	}

	public static Offset<IAttributeComponent> CreateIAttributeComponent(FlatBufferBuilder builder, bool Disabled = false, int PropertyId = 0, int MonsterPropExtraRateId = 0, int MonsterPropGrowthId = 0, int Level = 0, int MoraleLevel = 0, int HonamiStoryMonsterGrowth = 0, int FlagChallengeMonsterLevel = 0, int RageModeId = 0, int HardnessModeId = 0, int WorldLevelBonusId = 0, bool IgnoreFightMusic = false, Offset<IFightMusicsSwitchByTagList> FightMusicsOffset = default(Offset<IFightMusicsSwitchByTagList>), StringOffset FightMusicOffset = default(StringOffset), bool FightMusicBanRadioMusic = false, VectorOffset AppendBuffIdsOffset = default(VectorOffset), TWorldLevelBonus WorldLevelBonusType_type = TWorldLevelBonus.NONE, int WorldLevelBonusTypeOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(19);
		AddWorldLevelBonusType(builder, WorldLevelBonusTypeOffset);
		AddAppendBuffIds(builder, AppendBuffIdsOffset);
		AddFightMusic(builder, FightMusicOffset);
		AddFightMusics(builder, FightMusicsOffset);
		AddWorldLevelBonusId(builder, WorldLevelBonusId);
		AddHardnessModeId(builder, HardnessModeId);
		AddRageModeId(builder, RageModeId);
		AddFlagChallengeMonsterLevel(builder, FlagChallengeMonsterLevel);
		AddHonamiStoryMonsterGrowth(builder, HonamiStoryMonsterGrowth);
		AddMoraleLevel(builder, MoraleLevel);
		AddLevel(builder, Level);
		AddMonsterPropGrowthId(builder, MonsterPropGrowthId);
		AddMonsterPropExtraRateId(builder, MonsterPropExtraRateId);
		AddPropertyId(builder, PropertyId);
		AddNullMask(builder, NullMask);
		AddWorldLevelBonusTypeType(builder, WorldLevelBonusType_type);
		AddFightMusicBanRadioMusic(builder, FightMusicBanRadioMusic);
		AddIgnoreFightMusic(builder, IgnoreFightMusic);
		AddDisabled(builder, Disabled);
		return EndIAttributeComponent(builder);
	}

	public static void StartIAttributeComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(19);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddPropertyId(FlatBufferBuilder builder, int propertyId)
	{
		builder.AddInt(1, propertyId, 0);
	}

	public static void AddMonsterPropExtraRateId(FlatBufferBuilder builder, int monsterPropExtraRateId)
	{
		builder.AddInt(2, monsterPropExtraRateId, 0);
	}

	public static void AddMonsterPropGrowthId(FlatBufferBuilder builder, int monsterPropGrowthId)
	{
		builder.AddInt(3, monsterPropGrowthId, 0);
	}

	public static void AddLevel(FlatBufferBuilder builder, int level)
	{
		builder.AddInt(4, level, 0);
	}

	public static void AddMoraleLevel(FlatBufferBuilder builder, int moraleLevel)
	{
		builder.AddInt(5, moraleLevel, 0);
	}

	public static void AddHonamiStoryMonsterGrowth(FlatBufferBuilder builder, int honamiStoryMonsterGrowth)
	{
		builder.AddInt(6, honamiStoryMonsterGrowth, 0);
	}

	public static void AddFlagChallengeMonsterLevel(FlatBufferBuilder builder, int flagChallengeMonsterLevel)
	{
		builder.AddInt(7, flagChallengeMonsterLevel, 0);
	}

	public static void AddRageModeId(FlatBufferBuilder builder, int rageModeId)
	{
		builder.AddInt(8, rageModeId, 0);
	}

	public static void AddHardnessModeId(FlatBufferBuilder builder, int hardnessModeId)
	{
		builder.AddInt(9, hardnessModeId, 0);
	}

	public static void AddWorldLevelBonusId(FlatBufferBuilder builder, int worldLevelBonusId)
	{
		builder.AddInt(10, worldLevelBonusId, 0);
	}

	public static void AddIgnoreFightMusic(FlatBufferBuilder builder, bool ignoreFightMusic)
	{
		builder.AddBool(11, ignoreFightMusic, false);
	}

	public static void AddFightMusics(FlatBufferBuilder builder, Offset<IFightMusicsSwitchByTagList> fightMusicsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, fightMusicsOffset.Value, 0);
	}

	public static void AddFightMusic(FlatBufferBuilder builder, StringOffset fightMusicOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, fightMusicOffset.Value, 0);
	}

	public static void AddFightMusicBanRadioMusic(FlatBufferBuilder builder, bool fightMusicBanRadioMusic)
	{
		builder.AddBool(14, fightMusicBanRadioMusic, false);
	}

	public static void AddAppendBuffIds(FlatBufferBuilder builder, VectorOffset appendBuffIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, appendBuffIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAppendBuffIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAppendBuffIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAppendBuffIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static void AddWorldLevelBonusTypeType(FlatBufferBuilder builder, TWorldLevelBonus worldLevelBonusTypeType)
	{
		builder.AddByte(16, (byte)worldLevelBonusTypeType, (byte)0);
	}

	public static void AddWorldLevelBonusType(FlatBufferBuilder builder, int worldLevelBonusTypeOffset)
	{
		builder.AddOffset(17, worldLevelBonusTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(18, nullMask, (byte)0);
	}

	public static Offset<IAttributeComponent> EndIAttributeComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttributeComponent>(builder.EndTable());
	}

	public IAttributeComponentT UnPack()
	{
		IAttributeComponentT attributeComponentT = new IAttributeComponentT();
		UnPackTo(attributeComponentT);
		return attributeComponentT;
	}

	public void UnPackTo(IAttributeComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.PropertyId = PropertyId;
		_o.MonsterPropExtraRateId = MonsterPropExtraRateId;
		_o.MonsterPropGrowthId = MonsterPropGrowthId;
		_o.Level = Level;
		_o.MoraleLevel = MoraleLevel;
		_o.HonamiStoryMonsterGrowth = HonamiStoryMonsterGrowth;
		_o.FlagChallengeMonsterLevel = FlagChallengeMonsterLevel;
		_o.RageModeId = RageModeId;
		_o.HardnessModeId = HardnessModeId;
		_o.WorldLevelBonusId = WorldLevelBonusId;
		_o.IgnoreFightMusic = IgnoreFightMusic;
		_o.FightMusics = (FightMusics.HasValue ? FightMusics.Value.UnPack() : null);
		_o.FightMusic = FightMusic;
		_o.FightMusicBanRadioMusic = FightMusicBanRadioMusic;
		_o.AppendBuffIds = new List<long>();
		for (int i = 0; i < AppendBuffIdsLength; i++)
		{
			_o.AppendBuffIds.Add(AppendBuffIds(i));
		}
		_o.WorldLevelBonusType = new TWorldLevelBonusUnion();
		_o.WorldLevelBonusType.Type = WorldLevelBonusTypeType;
		switch (WorldLevelBonusTypeType)
		{
		case TWorldLevelBonus.IAreaBouns:
			_o.WorldLevelBonusType.Value = (this.WorldLevelBonusType<IAreaBouns>().HasValue ? this.WorldLevelBonusType<IAreaBouns>().Value.UnPack() : null);
			break;
		case TWorldLevelBonus.IWorldLevelTable:
			_o.WorldLevelBonusType.Value = (this.WorldLevelBonusType<IWorldLevelTable>().HasValue ? this.WorldLevelBonusType<IWorldLevelTable>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAttributeComponent> Pack(FlatBufferBuilder builder, IAttributeComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFightMusicsSwitchByTagList> fightMusicsOffset = ((_o.FightMusics == null) ? default(Offset<IFightMusicsSwitchByTagList>) : IFightMusicsSwitchByTagList.Pack(builder, _o.FightMusics));
		StringOffset fightMusicOffset = ((_o.FightMusic == null) ? default(StringOffset) : builder.CreateString(_o.FightMusic));
		VectorOffset appendBuffIdsOffset = default;
		if (_o.AppendBuffIds != null)
		{
			long[] data = _o.AppendBuffIds.ToArray();
			appendBuffIdsOffset = CreateAppendBuffIdsVector(builder, data);
		}
		TWorldLevelBonus worldLevelBonusType_type = ((_o.WorldLevelBonusType != null) ? _o.WorldLevelBonusType.Type : TWorldLevelBonus.NONE);
		int worldLevelBonusTypeOffset = ((_o.WorldLevelBonusType != null) ? TWorldLevelBonusUnion.Pack(builder, _o.WorldLevelBonusType) : 0);
		return CreateIAttributeComponent(builder, _o.Disabled, _o.PropertyId, _o.MonsterPropExtraRateId, _o.MonsterPropGrowthId, _o.Level, _o.MoraleLevel, _o.HonamiStoryMonsterGrowth, _o.FlagChallengeMonsterLevel, _o.RageModeId, _o.HardnessModeId, _o.WorldLevelBonusId, _o.IgnoreFightMusic, fightMusicsOffset, fightMusicOffset, _o.FightMusicBanRadioMusic, appendBuffIdsOffset, worldLevelBonusType_type, worldLevelBonusTypeOffset, _o.NullMask);
	}
}
