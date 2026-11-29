using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddTrialCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool UseUpdateTrialCharacterLogic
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

	public int CharacterId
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

	public int CharacterGroupLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CharacterGroupNewLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool AutoChange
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

	public bool CreateTempTeam
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CreateAiCharacter
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IActiveRange? ActiveRange
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IActiveRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EnterRangeEntitiesLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool EnableMapAndTeleport
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DungeonListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsRemoveTips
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

	public TVarRef IsDisableRollBackRestoreCharacterType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableSeamlessTeamSwitch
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

	public bool OnlyLowMemoryDeviceExecute
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAddTrialCharacter GetRootAsIAddTrialCharacter(ByteBuffer _bb)
	{
		return GetRootAsIAddTrialCharacter(_bb, default);
	}

	public static IAddTrialCharacter GetRootAsIAddTrialCharacter(ByteBuffer _bb, IAddTrialCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddTrialCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int CharacterGroup(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCharacterGroupBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetCharacterGroupArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public ICharacterGroupNew? CharacterGroupNew(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ICharacterGroupNew).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EnterRangeEntities(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnterRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetEnterRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(20);
	}

	public int DungeonList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonListBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetDungeonListArray()
	{
		return __p.__vector_as_array<int>(24);
	}

	public TTable? IsDisableRollBackRestoreCharacter<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsDisableRollBackRestoreCharacterAsIConstVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsDisableRollBackRestoreCharacterAsIGlobalVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsDisableRollBackRestoreCharacterAsIOtherVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsDisableRollBackRestoreCharacterAsISelfVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsDisableRollBackRestoreCharacterAsISystemVarRef()
	{
		return this.IsDisableRollBackRestoreCharacter<ISystemVarRef>().Value;
	}

	public static Offset<IAddTrialCharacter> CreateIAddTrialCharacter(FlatBufferBuilder builder, bool UseUpdateTrialCharacterLogic = false, int CharacterId = 0, VectorOffset CharacterGroupOffset = default(VectorOffset), VectorOffset CharacterGroupNewOffset = default(VectorOffset), bool AutoChange = false, bool CreateTempTeam = false, bool CreateAiCharacter = false, Offset<IActiveRange> ActiveRangeOffset = default(Offset<IActiveRange>), VectorOffset EnterRangeEntitiesOffset = default(VectorOffset), bool EnableMapAndTeleport = false, VectorOffset DungeonListOffset = default(VectorOffset), bool IsRemoveTips = false, TVarRef IsDisableRollBackRestoreCharacter_type = TVarRef.NONE, int IsDisableRollBackRestoreCharacterOffset = 0, bool EnableSeamlessTeamSwitch = false, bool OnlyLowMemoryDeviceExecute = false, ushort NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddIsDisableRollBackRestoreCharacter(builder, IsDisableRollBackRestoreCharacterOffset);
		AddDungeonList(builder, DungeonListOffset);
		AddEnterRangeEntities(builder, EnterRangeEntitiesOffset);
		AddActiveRange(builder, ActiveRangeOffset);
		AddCharacterGroupNew(builder, CharacterGroupNewOffset);
		AddCharacterGroup(builder, CharacterGroupOffset);
		AddCharacterId(builder, CharacterId);
		AddNullMask(builder, NullMask);
		AddOnlyLowMemoryDeviceExecute(builder, OnlyLowMemoryDeviceExecute);
		AddEnableSeamlessTeamSwitch(builder, EnableSeamlessTeamSwitch);
		AddIsDisableRollBackRestoreCharacterType(builder, IsDisableRollBackRestoreCharacter_type);
		AddIsRemoveTips(builder, IsRemoveTips);
		AddEnableMapAndTeleport(builder, EnableMapAndTeleport);
		AddCreateAiCharacter(builder, CreateAiCharacter);
		AddCreateTempTeam(builder, CreateTempTeam);
		AddAutoChange(builder, AutoChange);
		AddUseUpdateTrialCharacterLogic(builder, UseUpdateTrialCharacterLogic);
		return EndIAddTrialCharacter(builder);
	}

	public static void StartIAddTrialCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddUseUpdateTrialCharacterLogic(FlatBufferBuilder builder, bool useUpdateTrialCharacterLogic)
	{
		builder.AddBool(0, useUpdateTrialCharacterLogic, false);
	}

	public static void AddCharacterId(FlatBufferBuilder builder, int characterId)
	{
		builder.AddInt(1, characterId, 0);
	}

	public static void AddCharacterGroup(FlatBufferBuilder builder, VectorOffset characterGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, characterGroupOffset.Value, 0);
	}

	public static VectorOffset CreateCharacterGroupVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCharacterGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCharacterGroupNew(FlatBufferBuilder builder, VectorOffset characterGroupNewOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, characterGroupNewOffset.Value, 0);
	}

	public static VectorOffset CreateCharacterGroupNewVector(FlatBufferBuilder builder, Offset<ICharacterGroupNew>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, Offset<ICharacterGroupNew>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICharacterGroupNew>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICharacterGroupNew>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICharacterGroupNew>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCharacterGroupNewVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICharacterGroupNew>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCharacterGroupNewVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAutoChange(FlatBufferBuilder builder, bool autoChange)
	{
		builder.AddBool(4, autoChange, false);
	}

	public static void AddCreateTempTeam(FlatBufferBuilder builder, bool createTempTeam)
	{
		builder.AddBool(5, createTempTeam, false);
	}

	public static void AddCreateAiCharacter(FlatBufferBuilder builder, bool createAiCharacter)
	{
		builder.AddBool(6, createAiCharacter, false);
	}

	public static void AddActiveRange(FlatBufferBuilder builder, Offset<IActiveRange> activeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, activeRangeOffset.Value, 0);
	}

	public static void AddEnterRangeEntities(FlatBufferBuilder builder, VectorOffset enterRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, enterRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEnterRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEnableMapAndTeleport(FlatBufferBuilder builder, bool enableMapAndTeleport)
	{
		builder.AddBool(9, enableMapAndTeleport, false);
	}

	public static void AddDungeonList(FlatBufferBuilder builder, VectorOffset dungeonListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, dungeonListOffset.Value, 0);
	}

	public static VectorOffset CreateDungeonListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDungeonListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDungeonListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsRemoveTips(FlatBufferBuilder builder, bool isRemoveTips)
	{
		builder.AddBool(11, isRemoveTips, false);
	}

	public static void AddIsDisableRollBackRestoreCharacterType(FlatBufferBuilder builder, TVarRef isDisableRollBackRestoreCharacterType)
	{
		builder.AddByte(12, (byte)isDisableRollBackRestoreCharacterType, (byte)0);
	}

	public static void AddIsDisableRollBackRestoreCharacter(FlatBufferBuilder builder, int isDisableRollBackRestoreCharacterOffset)
	{
		builder.AddOffset(13, isDisableRollBackRestoreCharacterOffset, 0);
	}

	public static void AddEnableSeamlessTeamSwitch(FlatBufferBuilder builder, bool enableSeamlessTeamSwitch)
	{
		builder.AddBool(14, enableSeamlessTeamSwitch, false);
	}

	public static void AddOnlyLowMemoryDeviceExecute(FlatBufferBuilder builder, bool onlyLowMemoryDeviceExecute)
	{
		builder.AddBool(15, onlyLowMemoryDeviceExecute, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(16, nullMask, (ushort)0);
	}

	public static Offset<IAddTrialCharacter> EndIAddTrialCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddTrialCharacter>(builder.EndTable());
	}

	public IAddTrialCharacterT UnPack()
	{
		IAddTrialCharacterT addTrialCharacterT = new IAddTrialCharacterT();
		UnPackTo(addTrialCharacterT);
		return addTrialCharacterT;
	}

	public void UnPackTo(IAddTrialCharacterT _o)
	{
		_o.UseUpdateTrialCharacterLogic = UseUpdateTrialCharacterLogic;
		_o.CharacterId = CharacterId;
		_o.CharacterGroup = new List<int>();
		for (int i = 0; i < CharacterGroupLength; i++)
		{
			_o.CharacterGroup.Add(CharacterGroup(i));
		}
		_o.CharacterGroupNew = new List<ICharacterGroupNewT>();
		for (int j = 0; j < CharacterGroupNewLength; j++)
		{
			_o.CharacterGroupNew.Add(CharacterGroupNew(j).HasValue ? CharacterGroupNew(j).Value.UnPack() : null);
		}
		_o.AutoChange = AutoChange;
		_o.CreateTempTeam = CreateTempTeam;
		_o.CreateAiCharacter = CreateAiCharacter;
		_o.ActiveRange = (ActiveRange.HasValue ? ActiveRange.Value.UnPack() : null);
		_o.EnterRangeEntities = new List<int>();
		for (int k = 0; k < EnterRangeEntitiesLength; k++)
		{
			_o.EnterRangeEntities.Add(EnterRangeEntities(k));
		}
		_o.EnableMapAndTeleport = EnableMapAndTeleport;
		_o.DungeonList = new List<int>();
		for (int l = 0; l < DungeonListLength; l++)
		{
			_o.DungeonList.Add(DungeonList(l));
		}
		_o.IsRemoveTips = IsRemoveTips;
		_o.IsDisableRollBackRestoreCharacter = new TVarRefUnion();
		_o.IsDisableRollBackRestoreCharacter.Type = IsDisableRollBackRestoreCharacterType;
		switch (IsDisableRollBackRestoreCharacterType)
		{
		case TVarRef.IConstVarRef:
			_o.IsDisableRollBackRestoreCharacter.Value = (this.IsDisableRollBackRestoreCharacter<IConstVarRef>().HasValue ? this.IsDisableRollBackRestoreCharacter<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.IsDisableRollBackRestoreCharacter.Value = (this.IsDisableRollBackRestoreCharacter<IGlobalVarRef>().HasValue ? this.IsDisableRollBackRestoreCharacter<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.IsDisableRollBackRestoreCharacter.Value = (this.IsDisableRollBackRestoreCharacter<IOtherVarRef>().HasValue ? this.IsDisableRollBackRestoreCharacter<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.IsDisableRollBackRestoreCharacter.Value = (this.IsDisableRollBackRestoreCharacter<ISelfVarRef>().HasValue ? this.IsDisableRollBackRestoreCharacter<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.IsDisableRollBackRestoreCharacter.Value = (this.IsDisableRollBackRestoreCharacter<ISystemVarRef>().HasValue ? this.IsDisableRollBackRestoreCharacter<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.EnableSeamlessTeamSwitch = EnableSeamlessTeamSwitch;
		_o.OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute;
		_o.NullMask = NullMask;
	}

	public static Offset<IAddTrialCharacter> Pack(FlatBufferBuilder builder, IAddTrialCharacterT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset characterGroupOffset = default;
		if (_o.CharacterGroup != null)
		{
			int[] data = _o.CharacterGroup.ToArray();
			characterGroupOffset = CreateCharacterGroupVector(builder, data);
		}
		VectorOffset characterGroupNewOffset = default;
		if (_o.CharacterGroupNew != null)
		{
			Offset<ICharacterGroupNew>[] array = new Offset<ICharacterGroupNew>[_o.CharacterGroupNew.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICharacterGroupNew.Pack(builder, _o.CharacterGroupNew[i]);
			}
			characterGroupNewOffset = CreateCharacterGroupNewVector(builder, array);
		}
		Offset<IActiveRange> activeRangeOffset = ((_o.ActiveRange == null) ? default(Offset<IActiveRange>) : IActiveRange.Pack(builder, _o.ActiveRange));
		VectorOffset enterRangeEntitiesOffset = default;
		if (_o.EnterRangeEntities != null)
		{
			int[] data2 = _o.EnterRangeEntities.ToArray();
			enterRangeEntitiesOffset = CreateEnterRangeEntitiesVector(builder, data2);
		}
		VectorOffset dungeonListOffset = default;
		if (_o.DungeonList != null)
		{
			int[] data3 = _o.DungeonList.ToArray();
			dungeonListOffset = CreateDungeonListVector(builder, data3);
		}
		TVarRef isDisableRollBackRestoreCharacter_type = ((_o.IsDisableRollBackRestoreCharacter != null) ? _o.IsDisableRollBackRestoreCharacter.Type : TVarRef.NONE);
		int isDisableRollBackRestoreCharacterOffset = ((_o.IsDisableRollBackRestoreCharacter != null) ? TVarRefUnion.Pack(builder, _o.IsDisableRollBackRestoreCharacter) : 0);
		return CreateIAddTrialCharacter(builder, _o.UseUpdateTrialCharacterLogic, _o.CharacterId, characterGroupOffset, characterGroupNewOffset, _o.AutoChange, _o.CreateTempTeam, _o.CreateAiCharacter, activeRangeOffset, enterRangeEntitiesOffset, _o.EnableMapAndTeleport, dungeonListOffset, _o.IsRemoveTips, isDisableRollBackRestoreCharacter_type, isDisableRollBackRestoreCharacterOffset, _o.EnableSeamlessTeamSwitch, _o.OnlyLowMemoryDeviceExecute, _o.NullMask);
	}
}
