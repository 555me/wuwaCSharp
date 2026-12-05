using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestMonsterHealthScore : IFlatbufferObject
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

	public int TypeConfigsLength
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

	public int EntityConfigsLength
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

	public bool IsStatisticsRecoveredHp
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IQuestMonsterHealthScore GetRootAsIQuestMonsterHealthScore(ByteBuffer _bb)
	{
		return GetRootAsIQuestMonsterHealthScore(_bb, default);
	}

	public static IQuestMonsterHealthScore GetRootAsIQuestMonsterHealthScore(ByteBuffer _bb, IQuestMonsterHealthScore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestMonsterHealthScore __assign(int _i, ByteBuffer _bb)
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

	public IMonsterHpPointTypeConfig? TypeConfigs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterHpPointTypeConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMonsterHpPointEntityConfig? EntityConfigs(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterHpPointEntityConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestMonsterHealthScore> CreateIQuestMonsterHealthScore(FlatBufferBuilder builder, EStatisticsEventType Type = EStatisticsEventType.Collect, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, VectorOffset TypeConfigsOffset = default(VectorOffset), VectorOffset EntityConfigsOffset = default(VectorOffset), bool IsStatisticsRecoveredHp = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddEntityConfigs(builder, EntityConfigsOffset);
		AddTypeConfigs(builder, TypeConfigsOffset);
		AddVar(builder, VarOffset);
		AddNullMask(builder, NullMask);
		AddIsStatisticsRecoveredHp(builder, IsStatisticsRecoveredHp);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIQuestMonsterHealthScore(builder);
	}

	public static void StartIQuestMonsterHealthScore(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddTypeConfigs(FlatBufferBuilder builder, VectorOffset typeConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, typeConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateTypeConfigsVector(FlatBufferBuilder builder, Offset<IMonsterHpPointTypeConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterHpPointTypeConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterHpPointTypeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterHpPointTypeConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterHpPointTypeConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTypeConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterHpPointTypeConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTypeConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityConfigs(FlatBufferBuilder builder, VectorOffset entityConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, entityConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityConfigsVector(FlatBufferBuilder builder, Offset<IMonsterHpPointEntityConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, Offset<IMonsterHpPointEntityConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterHpPointEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterHpPointEntityConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterHpPointEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterHpPointEntityConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsStatisticsRecoveredHp(FlatBufferBuilder builder, bool isStatisticsRecoveredHp)
	{
		builder.AddBool(5, isStatisticsRecoveredHp, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IQuestMonsterHealthScore> EndIQuestMonsterHealthScore(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestMonsterHealthScore>(builder.EndTable());
	}

	public IQuestMonsterHealthScoreT UnPack()
	{
		IQuestMonsterHealthScoreT questMonsterHealthScoreT = new IQuestMonsterHealthScoreT();
		UnPackTo(questMonsterHealthScoreT);
		return questMonsterHealthScoreT;
	}

	public void UnPackTo(IQuestMonsterHealthScoreT _o)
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
		_o.TypeConfigs = new List<IMonsterHpPointTypeConfigT>();
		for (int i = 0; i < TypeConfigsLength; i++)
		{
			_o.TypeConfigs.Add(TypeConfigs(i).HasValue ? TypeConfigs(i).Value.UnPack() : null);
		}
		_o.EntityConfigs = new List<IMonsterHpPointEntityConfigT>();
		for (int j = 0; j < EntityConfigsLength; j++)
		{
			_o.EntityConfigs.Add(EntityConfigs(j).HasValue ? EntityConfigs(j).Value.UnPack() : null);
		}
		_o.IsStatisticsRecoveredHp = IsStatisticsRecoveredHp;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestMonsterHealthScore> Pack(FlatBufferBuilder builder, IQuestMonsterHealthScoreT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		VectorOffset typeConfigsOffset = default;
		if (_o.TypeConfigs != null)
		{
			Offset<IMonsterHpPointTypeConfig>[] array = new Offset<IMonsterHpPointTypeConfig>[_o.TypeConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterHpPointTypeConfig.Pack(builder, _o.TypeConfigs[i]);
			}
			typeConfigsOffset = CreateTypeConfigsVector(builder, array);
		}
		VectorOffset entityConfigsOffset = default;
		if (_o.EntityConfigs != null)
		{
			Offset<IMonsterHpPointEntityConfig>[] array2 = new Offset<IMonsterHpPointEntityConfig>[_o.EntityConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IMonsterHpPointEntityConfig.Pack(builder, _o.EntityConfigs[j]);
			}
			entityConfigsOffset = CreateEntityConfigsVector(builder, array2);
		}
		return CreateIQuestMonsterHealthScore(builder, _o.Type, var_type, varOffset, typeConfigsOffset, entityConfigsOffset, _o.IsStatisticsRecoveredHp, _o.NullMask);
	}
}
