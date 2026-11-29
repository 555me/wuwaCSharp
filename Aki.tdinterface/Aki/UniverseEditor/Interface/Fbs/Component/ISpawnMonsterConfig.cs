using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterConfig : IFlatbufferObject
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

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TargetsToAwakeLength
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

	public TSpawnMonsterCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TSpawnMonsterCompleteCondition.NONE;
			}
			return (TSpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISpawnMonsterPreDependOnPreceding? PreCondition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPreDependOnPreceding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ISpawnMonsterConfig GetRootAsISpawnMonsterConfig(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterConfig(_bb, default);
	}

	public static ISpawnMonsterConfig GetRootAsISpawnMonsterConfig(ByteBuffer _bb, ISpawnMonsterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TargetsToAwake(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetsToAwakeBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetTargetsToAwakeArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAllKillCondition CompleteConditionAsIAllKillCondition()
	{
		return this.CompleteCondition<IAllKillCondition>().Value;
	}

	public IDurationCondition CompleteConditionAsIDurationCondition()
	{
		return this.CompleteCondition<IDurationCondition>().Value;
	}

	public IQuantityRefillCondition CompleteConditionAsIQuantityRefillCondition()
	{
		return this.CompleteCondition<IQuantityRefillCondition>().Value;
	}

	public static Offset<ISpawnMonsterConfig> CreateISpawnMonsterConfig(FlatBufferBuilder builder, int Id = 0, float DelayTime = 0f, VectorOffset TargetsToAwakeOffset = default(VectorOffset), TSpawnMonsterCompleteCondition CompleteCondition_type = TSpawnMonsterCompleteCondition.NONE, int CompleteConditionOffset = 0, Offset<ISpawnMonsterPreDependOnPreceding> PreConditionOffset = default(Offset<ISpawnMonsterPreDependOnPreceding>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPreCondition(builder, PreConditionOffset);
		AddCompleteCondition(builder, CompleteConditionOffset);
		AddTargetsToAwake(builder, TargetsToAwakeOffset);
		AddDelayTime(builder, DelayTime);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddCompleteConditionType(builder, CompleteCondition_type);
		return EndISpawnMonsterConfig(builder);
	}

	public static void StartISpawnMonsterConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddTargetsToAwake(FlatBufferBuilder builder, VectorOffset targetsToAwakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetsToAwakeOffset.Value, 0);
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

	public static void AddCompleteConditionType(FlatBufferBuilder builder, TSpawnMonsterCompleteCondition completeConditionType)
	{
		builder.AddByte(3, (byte)completeConditionType, (byte)0);
	}

	public static void AddCompleteCondition(FlatBufferBuilder builder, int completeConditionOffset)
	{
		builder.AddOffset(4, completeConditionOffset, 0);
	}

	public static void AddPreCondition(FlatBufferBuilder builder, Offset<ISpawnMonsterPreDependOnPreceding> preConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, preConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISpawnMonsterConfig> EndISpawnMonsterConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnMonsterConfig>(builder.EndTable());
	}

	public ISpawnMonsterConfigT UnPack()
	{
		ISpawnMonsterConfigT spawnMonsterConfigT = new ISpawnMonsterConfigT();
		UnPackTo(spawnMonsterConfigT);
		return spawnMonsterConfigT;
	}

	public void UnPackTo(ISpawnMonsterConfigT _o)
	{
		_o.Id = Id;
		_o.DelayTime = DelayTime;
		_o.TargetsToAwake = new List<int>();
		for (int i = 0; i < TargetsToAwakeLength; i++)
		{
			_o.TargetsToAwake.Add(TargetsToAwake(i));
		}
		_o.CompleteCondition = new TSpawnMonsterCompleteConditionUnion();
		_o.CompleteCondition.Type = CompleteConditionType;
		switch (CompleteConditionType)
		{
		case TSpawnMonsterCompleteCondition.IAllKillCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IAllKillCondition>().HasValue ? this.CompleteCondition<IAllKillCondition>().Value.UnPack() : null);
			break;
		case TSpawnMonsterCompleteCondition.IDurationCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IDurationCondition>().HasValue ? this.CompleteCondition<IDurationCondition>().Value.UnPack() : null);
			break;
		case TSpawnMonsterCompleteCondition.IQuantityRefillCondition:
			_o.CompleteCondition.Value = (this.CompleteCondition<IQuantityRefillCondition>().HasValue ? this.CompleteCondition<IQuantityRefillCondition>().Value.UnPack() : null);
			break;
		}
		_o.PreCondition = (PreCondition.HasValue ? PreCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISpawnMonsterConfig> Pack(FlatBufferBuilder builder, ISpawnMonsterConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset targetsToAwakeOffset = default;
		if (_o.TargetsToAwake != null)
		{
			int[] data = _o.TargetsToAwake.ToArray();
			targetsToAwakeOffset = CreateTargetsToAwakeVector(builder, data);
		}
		TSpawnMonsterCompleteCondition completeCondition_type = ((_o.CompleteCondition != null) ? _o.CompleteCondition.Type : TSpawnMonsterCompleteCondition.NONE);
		int completeConditionOffset = ((_o.CompleteCondition != null) ? TSpawnMonsterCompleteConditionUnion.Pack(builder, _o.CompleteCondition) : 0);
		Offset<ISpawnMonsterPreDependOnPreceding> preConditionOffset = ((_o.PreCondition == null) ? default(Offset<ISpawnMonsterPreDependOnPreceding>) : ISpawnMonsterPreDependOnPreceding.Pack(builder, _o.PreCondition));
		return CreateISpawnMonsterConfig(builder, _o.Id, _o.DelayTime, targetsToAwakeOffset, completeCondition_type, completeConditionOffset, preConditionOffset, _o.NullMask);
	}
}
