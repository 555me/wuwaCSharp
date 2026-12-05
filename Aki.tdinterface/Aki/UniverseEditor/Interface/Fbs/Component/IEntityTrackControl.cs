using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityTrackControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackControlMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackControlMode.Sequence;
			}
			return (ETrackControlMode)__p.bb.Get(num + __p.bb_pos);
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

	public int ControlPointsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityTrackControl GetRootAsIEntityTrackControl(ByteBuffer _bb)
	{
		return GetRootAsIEntityTrackControl(_bb, default);
	}

	public static IEntityTrackControl GetRootAsIEntityTrackControl(ByteBuffer _bb, IEntityTrackControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTrackControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityTrackControlPoint? ControlPoints(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityTrackControlPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityTrackControl> CreateIEntityTrackControl(FlatBufferBuilder builder, ETrackControlMode Type = ETrackControlMode.Sequence, int EntityId = 0, VectorOffset ControlPointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddControlPoints(builder, ControlPointsOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIEntityTrackControl(builder);
	}

	public static void StartIEntityTrackControl(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackControlMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddControlPoints(FlatBufferBuilder builder, VectorOffset controlPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, controlPointsOffset.Value, 0);
	}

	public static VectorOffset CreateControlPointsVector(FlatBufferBuilder builder, Offset<IEntityTrackControlPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, Offset<IEntityTrackControlPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityTrackControlPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityTrackControlPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityTrackControlPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityTrackControlPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityTrackControl> EndIEntityTrackControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTrackControl>(builder.EndTable());
	}

	public IEntityTrackControlT UnPack()
	{
		IEntityTrackControlT entityTrackControlT = new IEntityTrackControlT();
		UnPackTo(entityTrackControlT);
		return entityTrackControlT;
	}

	public void UnPackTo(IEntityTrackControlT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.ControlPoints = new List<IEntityTrackControlPointT>();
		for (int i = 0; i < ControlPointsLength; i++)
		{
			_o.ControlPoints.Add(ControlPoints(i).HasValue ? ControlPoints(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityTrackControl> Pack(FlatBufferBuilder builder, IEntityTrackControlT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset controlPointsOffset = default;
		if (_o.ControlPoints != null)
		{
			Offset<IEntityTrackControlPoint>[] array = new Offset<IEntityTrackControlPoint>[_o.ControlPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityTrackControlPoint.Pack(builder, _o.ControlPoints[i]);
			}
			controlPointsOffset = CreateControlPointsVector(builder, array);
		}
		return CreateIEntityTrackControl(builder, _o.Type, _o.EntityId, controlPointsOffset);
	}
}
