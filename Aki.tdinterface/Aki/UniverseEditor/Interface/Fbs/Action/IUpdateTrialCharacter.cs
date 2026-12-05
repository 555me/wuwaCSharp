using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUpdateTrialCharacter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharacterGroupNewLength
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static IUpdateTrialCharacter GetRootAsIUpdateTrialCharacter(ByteBuffer _bb)
	{
		return GetRootAsIUpdateTrialCharacter(_bb, default);
	}

	public static IUpdateTrialCharacter GetRootAsIUpdateTrialCharacter(ByteBuffer _bb, IUpdateTrialCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUpdateTrialCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICharacterGroupNew? CharacterGroupNew(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ICharacterGroupNew).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EnterRangeEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnterRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetEnterRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public int DungeonList(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDungeonListBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetDungeonListArray()
	{
		return __p.__vector_as_array<int>(16);
	}

	public TTable? IsDisableRollBackRestoreCharacter<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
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

	public static Offset<IUpdateTrialCharacter> CreateIUpdateTrialCharacter(FlatBufferBuilder builder, VectorOffset CharacterGroupNewOffset = default(VectorOffset), bool AutoChange = false, bool CreateTempTeam = false, Offset<IActiveRange> ActiveRangeOffset = default(Offset<IActiveRange>), VectorOffset EnterRangeEntitiesOffset = default(VectorOffset), bool EnableMapAndTeleport = false, VectorOffset DungeonListOffset = default(VectorOffset), bool IsRemoveTips = false, TVarRef IsDisableRollBackRestoreCharacter_type = TVarRef.NONE, int IsDisableRollBackRestoreCharacterOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddIsDisableRollBackRestoreCharacter(builder, IsDisableRollBackRestoreCharacterOffset);
		AddDungeonList(builder, DungeonListOffset);
		AddEnterRangeEntities(builder, EnterRangeEntitiesOffset);
		AddActiveRange(builder, ActiveRangeOffset);
		AddCharacterGroupNew(builder, CharacterGroupNewOffset);
		AddNullMask(builder, NullMask);
		AddIsDisableRollBackRestoreCharacterType(builder, IsDisableRollBackRestoreCharacter_type);
		AddIsRemoveTips(builder, IsRemoveTips);
		AddEnableMapAndTeleport(builder, EnableMapAndTeleport);
		AddCreateTempTeam(builder, CreateTempTeam);
		AddAutoChange(builder, AutoChange);
		return EndIUpdateTrialCharacter(builder);
	}

	public static void StartIUpdateTrialCharacter(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddCharacterGroupNew(FlatBufferBuilder builder, VectorOffset characterGroupNewOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, characterGroupNewOffset.Value, 0);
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
		builder.AddBool(1, autoChange, false);
	}

	public static void AddCreateTempTeam(FlatBufferBuilder builder, bool createTempTeam)
	{
		builder.AddBool(2, createTempTeam, false);
	}

	public static void AddActiveRange(FlatBufferBuilder builder, Offset<IActiveRange> activeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, activeRangeOffset.Value, 0);
	}

	public static void AddEnterRangeEntities(FlatBufferBuilder builder, VectorOffset enterRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enterRangeEntitiesOffset.Value, 0);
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
		builder.AddBool(5, enableMapAndTeleport, false);
	}

	public static void AddDungeonList(FlatBufferBuilder builder, VectorOffset dungeonListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, dungeonListOffset.Value, 0);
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
		builder.AddBool(7, isRemoveTips, false);
	}

	public static void AddIsDisableRollBackRestoreCharacterType(FlatBufferBuilder builder, TVarRef isDisableRollBackRestoreCharacterType)
	{
		builder.AddByte(8, (byte)isDisableRollBackRestoreCharacterType, (byte)0);
	}

	public static void AddIsDisableRollBackRestoreCharacter(FlatBufferBuilder builder, int isDisableRollBackRestoreCharacterOffset)
	{
		builder.AddOffset(9, isDisableRollBackRestoreCharacterOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IUpdateTrialCharacter> EndIUpdateTrialCharacter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUpdateTrialCharacter>(builder.EndTable());
	}

	public IUpdateTrialCharacterT UnPack()
	{
		IUpdateTrialCharacterT updateTrialCharacterT = new IUpdateTrialCharacterT();
		UnPackTo(updateTrialCharacterT);
		return updateTrialCharacterT;
	}

	public void UnPackTo(IUpdateTrialCharacterT _o)
	{
		_o.CharacterGroupNew = new List<ICharacterGroupNewT>();
		for (int i = 0; i < CharacterGroupNewLength; i++)
		{
			_o.CharacterGroupNew.Add(CharacterGroupNew(i).HasValue ? CharacterGroupNew(i).Value.UnPack() : null);
		}
		_o.AutoChange = AutoChange;
		_o.CreateTempTeam = CreateTempTeam;
		_o.ActiveRange = (ActiveRange.HasValue ? ActiveRange.Value.UnPack() : null);
		_o.EnterRangeEntities = new List<int>();
		for (int j = 0; j < EnterRangeEntitiesLength; j++)
		{
			_o.EnterRangeEntities.Add(EnterRangeEntities(j));
		}
		_o.EnableMapAndTeleport = EnableMapAndTeleport;
		_o.DungeonList = new List<int>();
		for (int k = 0; k < DungeonListLength; k++)
		{
			_o.DungeonList.Add(DungeonList(k));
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
		_o.NullMask = NullMask;
	}

	public static Offset<IUpdateTrialCharacter> Pack(FlatBufferBuilder builder, IUpdateTrialCharacterT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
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
			int[] data = _o.EnterRangeEntities.ToArray();
			enterRangeEntitiesOffset = CreateEnterRangeEntitiesVector(builder, data);
		}
		VectorOffset dungeonListOffset = default;
		if (_o.DungeonList != null)
		{
			int[] data2 = _o.DungeonList.ToArray();
			dungeonListOffset = CreateDungeonListVector(builder, data2);
		}
		TVarRef isDisableRollBackRestoreCharacter_type = ((_o.IsDisableRollBackRestoreCharacter != null) ? _o.IsDisableRollBackRestoreCharacter.Type : TVarRef.NONE);
		int isDisableRollBackRestoreCharacterOffset = ((_o.IsDisableRollBackRestoreCharacter != null) ? TVarRefUnion.Pack(builder, _o.IsDisableRollBackRestoreCharacter) : 0);
		return CreateIUpdateTrialCharacter(builder, characterGroupNewOffset, _o.AutoChange, _o.CreateTempTeam, activeRangeOffset, enterRangeEntitiesOffset, _o.EnableMapAndTeleport, dungeonListOffset, _o.IsRemoveTips, isDisableRollBackRestoreCharacter_type, isDisableRollBackRestoreCharacterOffset, _o.NullMask);
	}
}
