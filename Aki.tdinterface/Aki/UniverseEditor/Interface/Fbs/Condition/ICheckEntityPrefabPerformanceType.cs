using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityPrefabPerformanceType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public string PerformanceTag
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckEntityPrefabPerformanceType GetRootAsICheckEntityPrefabPerformanceType(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityPrefabPerformanceType(_bb, default);
	}

	public static ICheckEntityPrefabPerformanceType GetRootAsICheckEntityPrefabPerformanceType(ByteBuffer _bb, ICheckEntityPrefabPerformanceType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityPrefabPerformanceType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPerformanceTagBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPerformanceTagArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ICheckEntityPrefabPerformanceType> CreateICheckEntityPrefabPerformanceType(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, StringOffset PerformanceTagOffset = default(StringOffset), ECompare Compare = ECompare.Eq)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddEntityId(builder, EntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckEntityPrefabPerformanceType(builder);
	}

	public static void StartICheckEntityPrefabPerformanceType(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPerformanceTag(FlatBufferBuilder builder, StringOffset performanceTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, performanceTagOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static Offset<ICheckEntityPrefabPerformanceType> EndICheckEntityPrefabPerformanceType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityPrefabPerformanceType>(builder.EndTable());
	}

	public ICheckEntityPrefabPerformanceTypeT UnPack()
	{
		ICheckEntityPrefabPerformanceTypeT checkEntityPrefabPerformanceTypeT = new ICheckEntityPrefabPerformanceTypeT();
		UnPackTo(checkEntityPrefabPerformanceTypeT);
		return checkEntityPrefabPerformanceTypeT;
	}

	public void UnPackTo(ICheckEntityPrefabPerformanceTypeT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PerformanceTag = PerformanceTag;
		_o.Compare = Compare;
	}

	public static Offset<ICheckEntityPrefabPerformanceType> Pack(FlatBufferBuilder builder, ICheckEntityPrefabPerformanceTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset performanceTagOffset = ((_o.PerformanceTag == null) ? default(StringOffset) : builder.CreateString(_o.PerformanceTag));
		return CreateICheckEntityPrefabPerformanceType(builder, _o.Type, _o.EntityId, performanceTagOffset, _o.Compare);
	}
}
