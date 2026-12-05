using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechEscortFly : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetEntity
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

	public int TargetSpline
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EscortPointsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMechEscortFly GetRootAsIMechEscortFly(ByteBuffer _bb)
	{
		return GetRootAsIMechEscortFly(_bb, default);
	}

	public static IMechEscortFly GetRootAsIMechEscortFly(ByteBuffer _bb, IMechEscortFly obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechEscortFly __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMechEscortPoint? EscortPoints(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IMechEscortPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMechEscortFly> CreateIMechEscortFly(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int TargetEntity = 0, int TargetSpline = 0, VectorOffset EscortPointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEscortPoints(builder, EscortPointsOffset);
		AddTargetSpline(builder, TargetSpline);
		AddTargetEntity(builder, TargetEntity);
		AddType(builder, Type);
		return EndIMechEscortFly(builder);
	}

	public static void StartIMechEscortFly(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntity(FlatBufferBuilder builder, int targetEntity)
	{
		builder.AddInt(1, targetEntity, 0);
	}

	public static void AddTargetSpline(FlatBufferBuilder builder, int targetSpline)
	{
		builder.AddInt(2, targetSpline, 0);
	}

	public static void AddEscortPoints(FlatBufferBuilder builder, VectorOffset escortPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, escortPointsOffset.Value, 0);
	}

	public static VectorOffset CreateEscortPointsVector(FlatBufferBuilder builder, Offset<IMechEscortPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEscortPointsVectorBlock(FlatBufferBuilder builder, Offset<IMechEscortPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMechEscortPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEscortPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMechEscortPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMechEscortPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEscortPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMechEscortPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEscortPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IMechEscortFly> EndIMechEscortFly(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechEscortFly>(builder.EndTable());
	}

	public IMechEscortFlyT UnPack()
	{
		IMechEscortFlyT mechEscortFlyT = new IMechEscortFlyT();
		UnPackTo(mechEscortFlyT);
		return mechEscortFlyT;
	}

	public void UnPackTo(IMechEscortFlyT _o)
	{
		_o.Type = Type;
		_o.TargetEntity = TargetEntity;
		_o.TargetSpline = TargetSpline;
		_o.EscortPoints = new List<IMechEscortPointT>();
		for (int i = 0; i < EscortPointsLength; i++)
		{
			_o.EscortPoints.Add(EscortPoints(i).HasValue ? EscortPoints(i).Value.UnPack() : null);
		}
	}

	public static Offset<IMechEscortFly> Pack(FlatBufferBuilder builder, IMechEscortFlyT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset escortPointsOffset = default;
		if (_o.EscortPoints != null)
		{
			Offset<IMechEscortPoint>[] array = new Offset<IMechEscortPoint>[_o.EscortPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMechEscortPoint.Pack(builder, _o.EscortPoints[i]);
			}
			escortPointsOffset = CreateEscortPointsVector(builder, array);
		}
		return CreateIMechEscortFly(builder, _o.Type, _o.TargetEntity, _o.TargetSpline, escortPointsOffset);
	}
}
