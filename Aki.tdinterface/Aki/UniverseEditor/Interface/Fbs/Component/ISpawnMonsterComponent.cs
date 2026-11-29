using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterComponent : IFlatbufferObject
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

	public TSpawnMonsterStartCondition ActiveTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSpawnMonsterStartCondition.NONE;
			}
			return (TSpawnMonsterStartCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpawnMonsterConfigsLength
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

	public bool IssharedHatred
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

	public ISpawnMonsterConstraintAnnularSector? SpawnMonsterConstraintType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterConstraintAnnularSector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ISpawnMonsterComponent GetRootAsISpawnMonsterComponent(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterComponent(_bb, default);
	}

	public static ISpawnMonsterComponent GetRootAsISpawnMonsterComponent(ByteBuffer _bb, ISpawnMonsterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ActiveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IImmediateStartCondition ActiveTypeAsIImmediateStartCondition()
	{
		return this.ActiveType<IImmediateStartCondition>().Value;
	}

	public ITriggerRangeStartCondition ActiveTypeAsITriggerRangeStartCondition()
	{
		return this.ActiveType<ITriggerRangeStartCondition>().Value;
	}

	public ISpawnMonsterConfig? SpawnMonsterConfigs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ISpawnMonsterConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISpawnMonsterComponent> CreateISpawnMonsterComponent(FlatBufferBuilder builder, bool Disabled = false, TSpawnMonsterStartCondition ActiveType_type = TSpawnMonsterStartCondition.NONE, int ActiveTypeOffset = 0, VectorOffset SpawnMonsterConfigsOffset = default(VectorOffset), bool IssharedHatred = false, Offset<ISpawnMonsterConstraintAnnularSector> SpawnMonsterConstraintTypeOffset = default(Offset<ISpawnMonsterConstraintAnnularSector>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSpawnMonsterConstraintType(builder, SpawnMonsterConstraintTypeOffset);
		AddSpawnMonsterConfigs(builder, SpawnMonsterConfigsOffset);
		AddActiveType(builder, ActiveTypeOffset);
		AddNullMask(builder, NullMask);
		AddIssharedHatred(builder, IssharedHatred);
		AddActiveTypeType(builder, ActiveType_type);
		AddDisabled(builder, Disabled);
		return EndISpawnMonsterComponent(builder);
	}

	public static void StartISpawnMonsterComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddActiveTypeType(FlatBufferBuilder builder, TSpawnMonsterStartCondition activeTypeType)
	{
		builder.AddByte(1, (byte)activeTypeType, (byte)0);
	}

	public static void AddActiveType(FlatBufferBuilder builder, int activeTypeOffset)
	{
		builder.AddOffset(2, activeTypeOffset, 0);
	}

	public static void AddSpawnMonsterConfigs(FlatBufferBuilder builder, VectorOffset spawnMonsterConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, spawnMonsterConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateSpawnMonsterConfigsVector(FlatBufferBuilder builder, Offset<ISpawnMonsterConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonsterConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISpawnMonsterConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISpawnMonsterConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonsterConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISpawnMonsterConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISpawnMonsterConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonsterConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISpawnMonsterConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpawnMonsterConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIssharedHatred(FlatBufferBuilder builder, bool issharedHatred)
	{
		builder.AddBool(4, issharedHatred, false);
	}

	public static void AddSpawnMonsterConstraintType(FlatBufferBuilder builder, Offset<ISpawnMonsterConstraintAnnularSector> spawnMonsterConstraintTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, spawnMonsterConstraintTypeOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISpawnMonsterComponent> EndISpawnMonsterComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterComponent>(builder.EndTable());
	}

	public ISpawnMonsterComponentT UnPack()
	{
		ISpawnMonsterComponentT spawnMonsterComponentT = new ISpawnMonsterComponentT();
		UnPackTo(spawnMonsterComponentT);
		return spawnMonsterComponentT;
	}

	public void UnPackTo(ISpawnMonsterComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ActiveType = new TSpawnMonsterStartConditionUnion();
		_o.ActiveType.Type = ActiveTypeType;
		switch (ActiveTypeType)
		{
		case TSpawnMonsterStartCondition.IImmediateStartCondition:
			_o.ActiveType.Value = (this.ActiveType<IImmediateStartCondition>().HasValue ? this.ActiveType<IImmediateStartCondition>().Value.UnPack() : null);
			break;
		case TSpawnMonsterStartCondition.ITriggerRangeStartCondition:
			_o.ActiveType.Value = (this.ActiveType<ITriggerRangeStartCondition>().HasValue ? this.ActiveType<ITriggerRangeStartCondition>().Value.UnPack() : null);
			break;
		}
		_o.SpawnMonsterConfigs = new List<ISpawnMonsterConfigT>();
		for (int i = 0; i < SpawnMonsterConfigsLength; i++)
		{
			_o.SpawnMonsterConfigs.Add(SpawnMonsterConfigs(i).HasValue ? SpawnMonsterConfigs(i).Value.UnPack() : null);
		}
		_o.IssharedHatred = IssharedHatred;
		_o.SpawnMonsterConstraintType = (SpawnMonsterConstraintType.HasValue ? SpawnMonsterConstraintType.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISpawnMonsterComponent> Pack(FlatBufferBuilder builder, ISpawnMonsterComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSpawnMonsterStartCondition activeType_type = ((_o.ActiveType != null) ? _o.ActiveType.Type : TSpawnMonsterStartCondition.NONE);
		int activeTypeOffset = ((_o.ActiveType != null) ? TSpawnMonsterStartConditionUnion.Pack(builder, _o.ActiveType) : 0);
		VectorOffset spawnMonsterConfigsOffset = default;
		if (_o.SpawnMonsterConfigs != null)
		{
			Offset<ISpawnMonsterConfig>[] array = new Offset<ISpawnMonsterConfig>[_o.SpawnMonsterConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISpawnMonsterConfig.Pack(builder, _o.SpawnMonsterConfigs[i]);
			}
			spawnMonsterConfigsOffset = CreateSpawnMonsterConfigsVector(builder, array);
		}
		Offset<ISpawnMonsterConstraintAnnularSector> spawnMonsterConstraintTypeOffset = ((_o.SpawnMonsterConstraintType == null) ? default(Offset<ISpawnMonsterConstraintAnnularSector>) : ISpawnMonsterConstraintAnnularSector.Pack(builder, _o.SpawnMonsterConstraintType));
		return CreateISpawnMonsterComponent(builder, _o.Disabled, activeType_type, activeTypeOffset, spawnMonsterConfigsOffset, _o.IssharedHatred, spawnMonsterConstraintTypeOffset, _o.NullMask);
	}
}
