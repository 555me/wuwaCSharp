using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKillChildQuestCondition : IFlatbufferObject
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

	public int ExistTargetsLength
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

	public int TargetsToAwakeLength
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

	public int EntityDeadPositionsLength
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

	public int SpecificMonsterDeadPositionsLength
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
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

	public static IKillChildQuestCondition GetRootAsIKillChildQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIKillChildQuestCondition(_bb, default);
	}

	public static IKillChildQuestCondition GetRootAsIKillChildQuestCondition(ByteBuffer _bb, IKillChildQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKillChildQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExistTargets(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExistTargetsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetExistTargetsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int TargetsToAwake(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetsToAwakeBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetTargetsToAwakeArray()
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

	public IEntityDeadPosition? EntityDeadPositions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityDeadPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISpecificMonsterDeadPosition? SpecificMonsterDeadPositions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(ISpecificMonsterDeadPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IKillChildQuestCondition> CreateIKillChildQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), VectorOffset ExistTargetsOffset = default(VectorOffset), VectorOffset TargetsToAwakeOffset = default(VectorOffset), TVarRef PrefabVar_type = TVarRef.NONE, int PrefabVarOffset = 0, VectorOffset EntityDeadPositionsOffset = default(VectorOffset), VectorOffset SpecificMonsterDeadPositionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddSpecificMonsterDeadPositions(builder, SpecificMonsterDeadPositionsOffset);
		AddEntityDeadPositions(builder, EntityDeadPositionsOffset);
		AddPrefabVar(builder, PrefabVarOffset);
		AddTargetsToAwake(builder, TargetsToAwakeOffset);
		AddExistTargets(builder, ExistTargetsOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddPrefabVarType(builder, PrefabVar_type);
		AddType(builder, Type);
		return EndIKillChildQuestCondition(builder);
	}

	public static void StartIKillChildQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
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

	public static void AddExistTargets(FlatBufferBuilder builder, VectorOffset existTargetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, existTargetsOffset.Value, 0);
	}

	public static VectorOffset CreateExistTargetsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExistTargetsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExistTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExistTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExistTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetsToAwake(FlatBufferBuilder builder, VectorOffset targetsToAwakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, targetsToAwakeOffset.Value, 0);
	}

	public static VectorOffset CreateTargetsToAwakeVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsToAwakeVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsToAwakeVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetsToAwakeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetsToAwakeVector(FlatBufferBuilder builder, int numElems)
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

	public static void AddEntityDeadPositions(FlatBufferBuilder builder, VectorOffset entityDeadPositionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, entityDeadPositionsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityDeadPositionsVector(FlatBufferBuilder builder, Offset<IEntityDeadPosition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDeadPositionsVectorBlock(FlatBufferBuilder builder, Offset<IEntityDeadPosition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityDeadPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDeadPositionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityDeadPosition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityDeadPosition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityDeadPositionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityDeadPosition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityDeadPositionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSpecificMonsterDeadPositions(FlatBufferBuilder builder, VectorOffset specificMonsterDeadPositionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, specificMonsterDeadPositionsOffset.Value, 0);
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
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IKillChildQuestCondition> EndIKillChildQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKillChildQuestCondition>(builder.EndTable());
	}

	public IKillChildQuestConditionT UnPack()
	{
		IKillChildQuestConditionT killChildQuestConditionT = new IKillChildQuestConditionT();
		UnPackTo(killChildQuestConditionT);
		return killChildQuestConditionT;
	}

	public void UnPackTo(IKillChildQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.ExistTargets = new List<int>();
		for (int i = 0; i < ExistTargetsLength; i++)
		{
			_o.ExistTargets.Add(ExistTargets(i));
		}
		_o.TargetsToAwake = new List<int>();
		for (int j = 0; j < TargetsToAwakeLength; j++)
		{
			_o.TargetsToAwake.Add(TargetsToAwake(j));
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
		_o.EntityDeadPositions = new List<IEntityDeadPositionT>();
		for (int k = 0; k < EntityDeadPositionsLength; k++)
		{
			_o.EntityDeadPositions.Add(EntityDeadPositions(k).HasValue ? EntityDeadPositions(k).Value.UnPack() : null);
		}
		_o.SpecificMonsterDeadPositions = new List<ISpecificMonsterDeadPositionT>();
		for (int l = 0; l < SpecificMonsterDeadPositionsLength; l++)
		{
			_o.SpecificMonsterDeadPositions.Add(SpecificMonsterDeadPositions(l).HasValue ? SpecificMonsterDeadPositions(l).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IKillChildQuestCondition> Pack(FlatBufferBuilder builder, IKillChildQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		VectorOffset existTargetsOffset = default;
		if (_o.ExistTargets != null)
		{
			int[] data = _o.ExistTargets.ToArray();
			existTargetsOffset = CreateExistTargetsVector(builder, data);
		}
		VectorOffset targetsToAwakeOffset = default;
		if (_o.TargetsToAwake != null)
		{
			int[] data2 = _o.TargetsToAwake.ToArray();
			targetsToAwakeOffset = CreateTargetsToAwakeVector(builder, data2);
		}
		TVarRef prefabVar_type = ((_o.PrefabVar != null) ? _o.PrefabVar.Type : TVarRef.NONE);
		int prefabVarOffset = ((_o.PrefabVar != null) ? TVarRefUnion.Pack(builder, _o.PrefabVar) : 0);
		VectorOffset entityDeadPositionsOffset = default;
		if (_o.EntityDeadPositions != null)
		{
			Offset<IEntityDeadPosition>[] array = new Offset<IEntityDeadPosition>[_o.EntityDeadPositions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityDeadPosition.Pack(builder, _o.EntityDeadPositions[i]);
			}
			entityDeadPositionsOffset = CreateEntityDeadPositionsVector(builder, array);
		}
		VectorOffset specificMonsterDeadPositionsOffset = default;
		if (_o.SpecificMonsterDeadPositions != null)
		{
			Offset<ISpecificMonsterDeadPosition>[] array2 = new Offset<ISpecificMonsterDeadPosition>[_o.SpecificMonsterDeadPositions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ISpecificMonsterDeadPosition.Pack(builder, _o.SpecificMonsterDeadPositions[j]);
			}
			specificMonsterDeadPositionsOffset = CreateSpecificMonsterDeadPositionsVector(builder, array2);
		}
		return CreateIKillChildQuestCondition(builder, _o.Type, preConditionsOffset, existTargetsOffset, targetsToAwakeOffset, prefabVar_type, prefabVarOffset, entityDeadPositionsOffset, specificMonsterDeadPositionsOffset, _o.NullMask);
	}
}
