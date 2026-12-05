using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TimeScheduleTag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TargetEntityIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITimeScheduleGenerateDynamicEntity? GenerateDynamicEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScheduleGenerateDynamicEntity).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleConfig GetRootAsITimeScheduleConfig(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleConfig(_bb, default);
	}

	public static ITimeScheduleConfig GetRootAsITimeScheduleConfig(ByteBuffer _bb, ITimeScheduleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTimeScheduleTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTimeScheduleTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public int TargetEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetTargetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ITimeScheduleConfig> CreateITimeScheduleConfig(FlatBufferBuilder builder, StringOffset TimeScheduleTagOffset = default(StringOffset), VectorOffset TargetEntityIdsOffset = default(VectorOffset), Offset<ITimeScheduleGenerateDynamicEntity> GenerateDynamicEntityOffset = default(Offset<ITimeScheduleGenerateDynamicEntity>), Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConditions(builder, ConditionsOffset);
		AddGenerateDynamicEntity(builder, GenerateDynamicEntityOffset);
		AddTargetEntityIds(builder, TargetEntityIdsOffset);
		AddTimeScheduleTag(builder, TimeScheduleTagOffset);
		return EndITimeScheduleConfig(builder);
	}

	public static void StartITimeScheduleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTimeScheduleTag(FlatBufferBuilder builder, StringOffset timeScheduleTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, timeScheduleTagOffset.Value, 0);
	}

	public static void AddTargetEntityIds(FlatBufferBuilder builder, VectorOffset targetEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTargetEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddGenerateDynamicEntity(FlatBufferBuilder builder, Offset<ITimeScheduleGenerateDynamicEntity> generateDynamicEntityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, generateDynamicEntityOffset.Value, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, conditionsOffset.Value, 0);
	}

	public static Offset<ITimeScheduleConfig> EndITimeScheduleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleConfig>(builder.EndTable());
	}

	public ITimeScheduleConfigT UnPack()
	{
		ITimeScheduleConfigT timeScheduleConfigT = new ITimeScheduleConfigT();
		UnPackTo(timeScheduleConfigT);
		return timeScheduleConfigT;
	}

	public void UnPackTo(ITimeScheduleConfigT _o)
	{
		_o.TimeScheduleTag = TimeScheduleTag;
		_o.TargetEntityIds = new List<int>();
		for (int i = 0; i < TargetEntityIdsLength; i++)
		{
			_o.TargetEntityIds.Add(TargetEntityIds(i));
		}
		_o.GenerateDynamicEntity = (GenerateDynamicEntity.HasValue ? GenerateDynamicEntity.Value.UnPack() : null);
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
	}

	public static Offset<ITimeScheduleConfig> Pack(FlatBufferBuilder builder, ITimeScheduleConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset timeScheduleTagOffset = ((_o.TimeScheduleTag == null) ? default(StringOffset) : builder.CreateString(_o.TimeScheduleTag));
		VectorOffset targetEntityIdsOffset = default;
		if (_o.TargetEntityIds != null)
		{
			int[] data = _o.TargetEntityIds.ToArray();
			targetEntityIdsOffset = CreateTargetEntityIdsVector(builder, data);
		}
		Offset<ITimeScheduleGenerateDynamicEntity> generateDynamicEntityOffset = ((_o.GenerateDynamicEntity == null) ? default(Offset<ITimeScheduleGenerateDynamicEntity>) : ITimeScheduleGenerateDynamicEntity.Pack(builder, _o.GenerateDynamicEntity));
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		return CreateITimeScheduleConfig(builder, timeScheduleTagOffset, targetEntityIdsOffset, generateDynamicEntityOffset, conditionsOffset);
	}
}
