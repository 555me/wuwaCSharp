using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestMonsterPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStatisticsEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStatisticsEventType.Collect;
			}
			return (EStatisticsEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EElementCategory DamageElementType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EElementCategory.Element0;
			}
			return (EElementCategory)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESkillCategory SkillCategory
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ESkillCategory.Normal;
			}
			return (ESkillCategory)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public int KillByEntitiesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool KilledByAny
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

	public int TypeConfigsLength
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

	public int EntityConfigsLength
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

	public bool OnlyCountThisTreeAwakeEntities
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

	public IBindCrossSceneSyncKillMonster? BindCrossSceneSyncKillMonster
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IBindCrossSceneSyncKillMonster).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(26);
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

	public static IQuestMonsterPoint GetRootAsIQuestMonsterPoint(ByteBuffer _bb)
	{
		return GetRootAsIQuestMonsterPoint(_bb, default);
	}

	public static IQuestMonsterPoint GetRootAsIQuestMonsterPoint(ByteBuffer _bb, IQuestMonsterPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestMonsterPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public int KillByEntities(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetKillByEntitiesBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetKillByEntitiesArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public IMonsterPointTypeConfig? TypeConfigs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterPointTypeConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMonsterPointEntityConfig? EntityConfigs(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterPointEntityConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestMonsterPoint> CreateIQuestMonsterPoint(FlatBufferBuilder builder, EStatisticsEventType Type = EStatisticsEventType.Collect, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, EElementCategory DamageElementType = EElementCategory.Element0, ESkillCategory SkillCategory = ESkillCategory.Normal, VectorOffset KillByEntitiesOffset = default(VectorOffset), bool KilledByAny = false, VectorOffset TypeConfigsOffset = default(VectorOffset), VectorOffset EntityConfigsOffset = default(VectorOffset), bool OnlyCountThisTreeAwakeEntities = false, Offset<IBindCrossSceneSyncKillMonster> BindCrossSceneSyncKillMonsterOffset = default(Offset<IBindCrossSceneSyncKillMonster>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddBindCrossSceneSyncKillMonster(builder, BindCrossSceneSyncKillMonsterOffset);
		AddEntityConfigs(builder, EntityConfigsOffset);
		AddTypeConfigs(builder, TypeConfigsOffset);
		AddKillByEntities(builder, KillByEntitiesOffset);
		AddVar(builder, VarOffset);
		AddNullMask(builder, NullMask);
		AddOnlyCountThisTreeAwakeEntities(builder, OnlyCountThisTreeAwakeEntities);
		AddKilledByAny(builder, KilledByAny);
		AddSkillCategory(builder, SkillCategory);
		AddDamageElementType(builder, DamageElementType);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIQuestMonsterPoint(builder);
	}

	public static void StartIQuestMonsterPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddType(FlatBufferBuilder builder, EStatisticsEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddDamageElementType(FlatBufferBuilder builder, EElementCategory damageElementType)
	{
		builder.AddByte(3, (byte)damageElementType, (byte)0);
	}

	public static void AddSkillCategory(FlatBufferBuilder builder, ESkillCategory skillCategory)
	{
		builder.AddSbyte(4, (sbyte)skillCategory, (sbyte)0);
	}

	public static void AddKillByEntities(FlatBufferBuilder builder, VectorOffset killByEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, killByEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateKillByEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKillByEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKillByEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKillByEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKillByEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKilledByAny(FlatBufferBuilder builder, bool killedByAny)
	{
		builder.AddBool(6, killedByAny, false);
	}

	public static void AddTypeConfigs(FlatBufferBuilder builder, VectorOffset typeConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, typeConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateTypeConfigsVector(FlatBufferBuilder builder, Offset<IMonsterPointTypeConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterPointTypeConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterPointTypeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterPointTypeConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterPointTypeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterPointTypeConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTypeConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityConfigs(FlatBufferBuilder builder, VectorOffset entityConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, entityConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityConfigsVector(FlatBufferBuilder builder, Offset<IMonsterPointEntityConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterPointEntityConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterPointEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterPointEntityConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterPointEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterPointEntityConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnlyCountThisTreeAwakeEntities(FlatBufferBuilder builder, bool onlyCountThisTreeAwakeEntities)
	{
		builder.AddBool(9, onlyCountThisTreeAwakeEntities, false);
	}

	public static void AddBindCrossSceneSyncKillMonster(FlatBufferBuilder builder, Offset<IBindCrossSceneSyncKillMonster> bindCrossSceneSyncKillMonsterOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, bindCrossSceneSyncKillMonsterOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IQuestMonsterPoint> EndIQuestMonsterPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestMonsterPoint>(builder.EndTable());
	}

	public IQuestMonsterPointT UnPack()
	{
		IQuestMonsterPointT questMonsterPointT = new IQuestMonsterPointT();
		UnPackTo(questMonsterPointT);
		return questMonsterPointT;
	}

	public void UnPackTo(IQuestMonsterPointT _o)
	{
		_o.Type = Type;
		_o.Var = new TVarRefUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TVarRef.IConstVarRef:
			_o.Var.Value = (this.Var<IConstVarRef>().HasValue ? this.Var<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var.Value = (this.Var<IGlobalVarRef>().HasValue ? this.Var<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var.Value = (this.Var<IOtherVarRef>().HasValue ? this.Var<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var.Value = (this.Var<ISelfVarRef>().HasValue ? this.Var<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var.Value = (this.Var<ISystemVarRef>().HasValue ? this.Var<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.DamageElementType = DamageElementType;
		_o.SkillCategory = SkillCategory;
		_o.KillByEntities = new List<int>();
		for (int i = 0; i < KillByEntitiesLength; i++)
		{
			_o.KillByEntities.Add(KillByEntities(i));
		}
		_o.KilledByAny = KilledByAny;
		_o.TypeConfigs = new List<IMonsterPointTypeConfigT>();
		for (int j = 0; j < TypeConfigsLength; j++)
		{
			_o.TypeConfigs.Add(TypeConfigs(j).HasValue ? TypeConfigs(j).Value.UnPack() : null);
		}
		_o.EntityConfigs = new List<IMonsterPointEntityConfigT>();
		for (int k = 0; k < EntityConfigsLength; k++)
		{
			_o.EntityConfigs.Add(EntityConfigs(k).HasValue ? EntityConfigs(k).Value.UnPack() : null);
		}
		_o.OnlyCountThisTreeAwakeEntities = OnlyCountThisTreeAwakeEntities;
		_o.BindCrossSceneSyncKillMonster = (BindCrossSceneSyncKillMonster.HasValue ? BindCrossSceneSyncKillMonster.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestMonsterPoint> Pack(FlatBufferBuilder builder, IQuestMonsterPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		VectorOffset killByEntitiesOffset = default;
		if (_o.KillByEntities != null)
		{
			int[] data = _o.KillByEntities.ToArray();
			killByEntitiesOffset = CreateKillByEntitiesVector(builder, data);
		}
		VectorOffset typeConfigsOffset = default;
		if (_o.TypeConfigs != null)
		{
			Offset<IMonsterPointTypeConfig>[] array = new Offset<IMonsterPointTypeConfig>[_o.TypeConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterPointTypeConfig.Pack(builder, _o.TypeConfigs[i]);
			}
			typeConfigsOffset = CreateTypeConfigsVector(builder, array);
		}
		VectorOffset entityConfigsOffset = default;
		if (_o.EntityConfigs != null)
		{
			Offset<IMonsterPointEntityConfig>[] array2 = new Offset<IMonsterPointEntityConfig>[_o.EntityConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IMonsterPointEntityConfig.Pack(builder, _o.EntityConfigs[j]);
			}
			entityConfigsOffset = CreateEntityConfigsVector(builder, array2);
		}
		Offset<IBindCrossSceneSyncKillMonster> bindCrossSceneSyncKillMonsterOffset = ((_o.BindCrossSceneSyncKillMonster == null) ? default(Offset<IBindCrossSceneSyncKillMonster>) : IBindCrossSceneSyncKillMonster.Pack(builder, _o.BindCrossSceneSyncKillMonster));
		return CreateIQuestMonsterPoint(builder, _o.Type, var_type, varOffset, _o.DamageElementType, _o.SkillCategory, killByEntitiesOffset, _o.KilledByAny, typeConfigsOffset, entityConfigsOffset, _o.OnlyCountThisTreeAwakeEntities, bindCrossSceneSyncKillMonsterOffset, _o.NullMask);
	}
}
