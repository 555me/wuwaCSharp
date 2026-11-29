using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IDynamicSummonGongduolaPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public string Id
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EWorldAxisType Gravity
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EWorldAxisType.PositiveX;
			}
			return (EWorldAxisType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicSummonGongduolaPoint GetRootAsIDynamicSummonGongduolaPoint(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSummonGongduolaPoint(_bb, default);
	}

	public static IDynamicSummonGongduolaPoint GetRootAsIDynamicSummonGongduolaPoint(ByteBuffer _bb, IDynamicSummonGongduolaPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSummonGongduolaPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IDynamicSummonGongduolaPoint> CreateIDynamicSummonGongduolaPoint(FlatBufferBuilder builder, int EntityId = 0, StringOffset IdOffset = default(StringOffset), Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), EWorldAxisType Gravity = EWorldAxisType.PositiveX)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRotation(builder, RotationOffset);
		AddPosition(builder, PositionOffset);
		AddId(builder, IdOffset);
		AddEntityId(builder, EntityId);
		AddGravity(builder, Gravity);
		return EndIDynamicSummonGongduolaPoint(builder);
	}

	public static void StartIDynamicSummonGongduolaPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, idOffset.Value, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotationOffset.Value, 0);
	}

	public static void AddGravity(FlatBufferBuilder builder, EWorldAxisType gravity)
	{
		builder.AddByte(4, (byte)gravity, (byte)0);
	}

	public static Offset<IDynamicSummonGongduolaPoint> EndIDynamicSummonGongduolaPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSummonGongduolaPoint>(builder.EndTable());
	}

	public IDynamicSummonGongduolaPointT UnPack()
	{
		IDynamicSummonGongduolaPointT dynamicSummonGongduolaPointT = new IDynamicSummonGongduolaPointT();
		UnPackTo(dynamicSummonGongduolaPointT);
		return dynamicSummonGongduolaPointT;
	}

	public void UnPackTo(IDynamicSummonGongduolaPointT _o)
	{
		_o.EntityId = EntityId;
		_o.Id = Id;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.Gravity = Gravity;
	}

	public static Offset<IDynamicSummonGongduolaPoint> Pack(FlatBufferBuilder builder, IDynamicSummonGongduolaPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		return CreateIDynamicSummonGongduolaPoint(builder, _o.EntityId, idOffset, positionOffset, rotationOffset, _o.Gravity);
	}
}
