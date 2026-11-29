using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IResetEntitiesPosComponent : IFlatbufferObject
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

	public TTriggerShape RangeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTriggerShape.NONE;
			}
			return (TTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityIdsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IResetEntitiesPosComponent GetRootAsIResetEntitiesPosComponent(ByteBuffer _bb)
	{
		return GetRootAsIResetEntitiesPosComponent(_bb, default);
	}

	public static IResetEntitiesPosComponent GetRootAsIResetEntitiesPosComponent(ByteBuffer _bb, IResetEntitiesPosComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetEntitiesPosComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape RangeAsIActorCollisionTriggerShape()
	{
		return this.Range<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume RangeAsIActorRefVolume()
	{
		return this.Range<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape RangeAsIBoxTriggerShape()
	{
		return this.Range<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape RangeAsICombinationTriggerShape()
	{
		return this.Range<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape RangeAsIConeTriggerShape()
	{
		return this.Range<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape RangeAsICylinderTriggerShape()
	{
		return this.Range<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape RangeAsIHollowCylinderTriggerShape()
	{
		return this.Range<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape RangeAsIHollowSphereTriggerShape()
	{
		return this.Range<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape RangeAsISphereTriggerShape()
	{
		return this.Range<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape RangeAsISpotlightTriggerShape()
	{
		return this.Range<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape RangeAsIVolumeTriggerShape()
	{
		return this.Range<IVolumeTriggerShape>().Value;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IResetEntitiesPosComponent> CreateIResetEntitiesPosComponent(FlatBufferBuilder builder, bool Disabled = false, TTriggerShape Range_type = TTriggerShape.NONE, int RangeOffset = 0, VectorOffset EntityIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEntityIds(builder, EntityIdsOffset);
		AddRange(builder, RangeOffset);
		AddNullMask(builder, NullMask);
		AddRangeType(builder, Range_type);
		AddDisabled(builder, Disabled);
		return EndIResetEntitiesPosComponent(builder);
	}

	public static void StartIResetEntitiesPosComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRangeType(FlatBufferBuilder builder, TTriggerShape rangeType)
	{
		builder.AddByte(1, (byte)rangeType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int rangeOffset)
	{
		builder.AddOffset(2, rangeOffset, 0);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IResetEntitiesPosComponent> EndIResetEntitiesPosComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetEntitiesPosComponent>(builder.EndTable());
	}

	public IResetEntitiesPosComponentT UnPack()
	{
		IResetEntitiesPosComponentT resetEntitiesPosComponentT = new IResetEntitiesPosComponentT();
		UnPackTo(resetEntitiesPosComponentT);
		return resetEntitiesPosComponentT;
	}

	public void UnPackTo(IResetEntitiesPosComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = new TTriggerShapeUnion();
		_o.Range.Type = RangeType;
		switch (RangeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.Range.Value = (this.Range<IActorCollisionTriggerShape>().HasValue ? this.Range<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.Range.Value = (this.Range<IActorRefVolume>().HasValue ? this.Range<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.Range.Value = (this.Range<IBoxTriggerShape>().HasValue ? this.Range<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.Range.Value = (this.Range<ICombinationTriggerShape>().HasValue ? this.Range<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.Range.Value = (this.Range<IConeTriggerShape>().HasValue ? this.Range<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.Range.Value = (this.Range<ICylinderTriggerShape>().HasValue ? this.Range<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.Range.Value = (this.Range<IHollowCylinderTriggerShape>().HasValue ? this.Range<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.Range.Value = (this.Range<IHollowSphereTriggerShape>().HasValue ? this.Range<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.Range.Value = (this.Range<ISphereTriggerShape>().HasValue ? this.Range<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.Range.Value = (this.Range<ISpotlightTriggerShape>().HasValue ? this.Range<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.Range.Value = (this.Range<IVolumeTriggerShape>().HasValue ? this.Range<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IResetEntitiesPosComponent> Pack(FlatBufferBuilder builder, IResetEntitiesPosComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTriggerShape range_type = ((_o.Range != null) ? _o.Range.Type : TTriggerShape.NONE);
		int rangeOffset = ((_o.Range != null) ? TTriggerShapeUnion.Pack(builder, _o.Range) : 0);
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		return CreateIResetEntitiesPosComponent(builder, _o.Disabled, range_type, rangeOffset, entityIdsOffset, _o.NullMask);
	}
}
