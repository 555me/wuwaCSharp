using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IMonsterCreatorQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidMonsterGroupName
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

	public int MonsterCreatorEntityIdsLength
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

	public TVarRef PrefabVarType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ShowMonsterMergedHpBar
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

	public IMonsterMergedHpBarSettings? MonsterMergedHpBarSettings
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterMergedHpBarSettings).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SpecificMonsterDeadPositionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IMonsterCreatorQuestCondition GetRootAsIMonsterCreatorQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIMonsterCreatorQuestCondition(_bb, default);
	}

	public static IMonsterCreatorQuestCondition GetRootAsIMonsterCreatorQuestCondition(ByteBuffer _bb, IMonsterCreatorQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterCreatorQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidMonsterGroupNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidMonsterGroupNameArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public int MonsterCreatorEntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterCreatorEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMonsterCreatorEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public TTable? PrefabVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef PrefabVarAsIConstVarRef()
	{
		return this.PrefabVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef PrefabVarAsIGlobalVarRef()
	{
		return this.PrefabVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef PrefabVarAsIOtherVarRef()
	{
		return this.PrefabVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef PrefabVarAsISelfVarRef()
	{
		return this.PrefabVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef PrefabVarAsISystemVarRef()
	{
		return this.PrefabVar<ISystemVarRef>().Value;
	}

	public ISpecificMonsterDeadPosition? SpecificMonsterDeadPositions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(ISpecificMonsterDeadPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMonsterCreatorQuestCondition> CreateIMonsterCreatorQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), StringOffset TidMonsterGroupNameOffset = default(StringOffset), VectorOffset MonsterCreatorEntityIdsOffset = default(VectorOffset), TVarRef PrefabVar_type = TVarRef.NONE, int PrefabVarOffset = 0, bool ShowMonsterMergedHpBar = false, Offset<IMonsterMergedHpBarSettings> MonsterMergedHpBarSettingsOffset = default(Offset<IMonsterMergedHpBarSettings>), VectorOffset SpecificMonsterDeadPositionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddSpecificMonsterDeadPositions(builder, SpecificMonsterDeadPositionsOffset);
		AddMonsterMergedHpBarSettings(builder, MonsterMergedHpBarSettingsOffset);
		AddPrefabVar(builder, PrefabVarOffset);
		AddMonsterCreatorEntityIds(builder, MonsterCreatorEntityIdsOffset);
		AddTidMonsterGroupName(builder, TidMonsterGroupNameOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddShowMonsterMergedHpBar(builder, ShowMonsterMergedHpBar);
		AddPrefabVarType(builder, PrefabVar_type);
		AddType(builder, Type);
		return EndIMonsterCreatorQuestCondition(builder);
	}

	public static void StartIMonsterCreatorQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddTidMonsterGroupName(FlatBufferBuilder builder, StringOffset tidMonsterGroupNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidMonsterGroupNameOffset.Value, 0);
	}

	public static void AddMonsterCreatorEntityIds(FlatBufferBuilder builder, VectorOffset monsterCreatorEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, monsterCreatorEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateMonsterCreatorEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterCreatorEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterCreatorEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterCreatorEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonsterCreatorEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPrefabVarType(FlatBufferBuilder builder, TVarRef prefabVarType)
	{
		builder.AddByte(4, (byte)prefabVarType, (byte)0);
	}

	public static void AddPrefabVar(FlatBufferBuilder builder, int prefabVarOffset)
	{
		builder.AddOffset(5, prefabVarOffset, 0);
	}

	public static void AddShowMonsterMergedHpBar(FlatBufferBuilder builder, bool showMonsterMergedHpBar)
	{
		builder.AddBool(6, showMonsterMergedHpBar, false);
	}

	public static void AddMonsterMergedHpBarSettings(FlatBufferBuilder builder, Offset<IMonsterMergedHpBarSettings> monsterMergedHpBarSettingsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, monsterMergedHpBarSettingsOffset.Value, 0);
	}

	public static void AddSpecificMonsterDeadPositions(FlatBufferBuilder builder, VectorOffset specificMonsterDeadPositionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, specificMonsterDeadPositionsOffset.Value, 0);
	}

	public static VectorOffset CreateSpecificMonsterDeadPositionsVector(FlatBufferBuilder builder, Offset<ISpecificMonsterDeadPosition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificMonsterDeadPositionsVectorBlock(FlatBufferBuilder builder, Offset<ISpecificMonsterDeadPosition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISpecificMonsterDeadPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificMonsterDeadPositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISpecificMonsterDeadPosition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISpecificMonsterDeadPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificMonsterDeadPositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISpecificMonsterDeadPosition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecificMonsterDeadPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IMonsterCreatorQuestCondition> EndIMonsterCreatorQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterCreatorQuestCondition>(builder.EndTable());
	}

	public IMonsterCreatorQuestConditionT UnPack()
	{
		IMonsterCreatorQuestConditionT monsterCreatorQuestConditionT = new IMonsterCreatorQuestConditionT();
		UnPackTo(monsterCreatorQuestConditionT);
		return monsterCreatorQuestConditionT;
	}

	public void UnPackTo(IMonsterCreatorQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.TidMonsterGroupName = TidMonsterGroupName;
		_o.MonsterCreatorEntityIds = new List<int>();
		for (int i = 0; i < MonsterCreatorEntityIdsLength; i++)
		{
			_o.MonsterCreatorEntityIds.Add(MonsterCreatorEntityIds(i));
		}
		_o.PrefabVar = new TVarRefUnion();
		_o.PrefabVar.Type = PrefabVarType;
		switch (PrefabVarType)
		{
		case TVarRef.IConstVarRef:
			_o.PrefabVar.Value = (this.PrefabVar<IConstVarRef>().HasValue ? this.PrefabVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.PrefabVar.Value = (this.PrefabVar<IGlobalVarRef>().HasValue ? this.PrefabVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.PrefabVar.Value = (this.PrefabVar<IOtherVarRef>().HasValue ? this.PrefabVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.PrefabVar.Value = (this.PrefabVar<ISelfVarRef>().HasValue ? this.PrefabVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.PrefabVar.Value = (this.PrefabVar<ISystemVarRef>().HasValue ? this.PrefabVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.ShowMonsterMergedHpBar = ShowMonsterMergedHpBar;
		_o.MonsterMergedHpBarSettings = (MonsterMergedHpBarSettings.HasValue ? MonsterMergedHpBarSettings.Value.UnPack() : null);
		_o.SpecificMonsterDeadPositions = new List<ISpecificMonsterDeadPositionT>();
		for (int j = 0; j < SpecificMonsterDeadPositionsLength; j++)
		{
			_o.SpecificMonsterDeadPositions.Add(SpecificMonsterDeadPositions(j).HasValue ? SpecificMonsterDeadPositions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterCreatorQuestCondition> Pack(FlatBufferBuilder builder, IMonsterCreatorQuestConditionT _o)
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
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		StringOffset tidMonsterGroupNameOffset = ((_o.TidMonsterGroupName == null) ? default(StringOffset) : builder.CreateString(_o.TidMonsterGroupName));
		VectorOffset monsterCreatorEntityIdsOffset = default;
		if (_o.MonsterCreatorEntityIds != null)
		{
			int[] data = _o.MonsterCreatorEntityIds.ToArray();
			monsterCreatorEntityIdsOffset = CreateMonsterCreatorEntityIdsVector(builder, data);
		}
		TVarRef prefabVar_type = ((_o.PrefabVar != null) ? _o.PrefabVar.Type : TVarRef.NONE);
		int prefabVarOffset = ((_o.PrefabVar != null) ? TVarRefUnion.Pack(builder, _o.PrefabVar) : 0);
		Offset<IMonsterMergedHpBarSettings> monsterMergedHpBarSettingsOffset = ((_o.MonsterMergedHpBarSettings == null) ? default(Offset<IMonsterMergedHpBarSettings>) : IMonsterMergedHpBarSettings.Pack(builder, _o.MonsterMergedHpBarSettings));
		VectorOffset specificMonsterDeadPositionsOffset = default;
		if (_o.SpecificMonsterDeadPositions != null)
		{
			Offset<ISpecificMonsterDeadPosition>[] array = new Offset<ISpecificMonsterDeadPosition>[_o.SpecificMonsterDeadPositions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISpecificMonsterDeadPosition.Pack(builder, _o.SpecificMonsterDeadPositions[i]);
			}
			specificMonsterDeadPositionsOffset = CreateSpecificMonsterDeadPositionsVector(builder, array);
		}
		return CreateIMonsterCreatorQuestCondition(builder, _o.Type, preConditionsOffset, tidMonsterGroupNameOffset, monsterCreatorEntityIdsOffset, prefabVar_type, prefabVarOffset, _o.ShowMonsterMergedHpBar, monsterMergedHpBarSettingsOffset, specificMonsterDeadPositionsOffset, _o.NullMask);
	}
}
