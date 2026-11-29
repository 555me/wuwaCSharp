using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICycleMoveToPoints : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return (EMoveSceneItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointsLength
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float StopTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TMoveToPointType MoveMotionType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TMoveToPointType.NONE;
			}
			return (TMoveToPointType)__p.bb.Get(num + __p.bb_pos);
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

	public static ICycleMoveToPoints GetRootAsICycleMoveToPoints(ByteBuffer _bb)
	{
		return GetRootAsICycleMoveToPoints(_bb, default);
	}

	public static ICycleMoveToPoints GetRootAsICycleMoveToPoints(ByteBuffer _bb, ICycleMoveToPoints obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICycleMoveToPoints __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVectorInfo? Points(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IVectorInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? MoveMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUniformMotion MoveMotionAsIUniformMotion()
	{
		return this.MoveMotion<IUniformMotion>().Value;
	}

	public IVariableMotion MoveMotionAsIVariableMotion()
	{
		return this.MoveMotion<IVariableMotion>().Value;
	}

	public static Offset<ICycleMoveToPoints> CreateICycleMoveToPoints(FlatBufferBuilder builder, EMoveSceneItemType Type = EMoveSceneItemType.MoveToPoint, VectorOffset PointsOffset = default(VectorOffset), bool IsLoop = false, float StopTime = 0f, TMoveToPointType MoveMotion_type = TMoveToPointType.NONE, int MoveMotionOffset = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddMoveMotion(builder, MoveMotionOffset);
		AddStopTime(builder, StopTime);
		AddPoints(builder, PointsOffset);
		AddNullMask(builder, NullMask);
		AddMoveMotionType(builder, MoveMotion_type);
		AddIsLoop(builder, IsLoop);
		AddType(builder, Type);
		return EndICycleMoveToPoints(builder);
	}

	public static void StartICycleMoveToPoints(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveSceneItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPoints(FlatBufferBuilder builder, VectorOffset pointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointsOffset.Value, 0);
	}

	public static VectorOffset CreatePointsVector(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, Offset<IVectorInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVectorInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVectorInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVectorInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(2, isLoop, false);
	}

	public static void AddStopTime(FlatBufferBuilder builder, float stopTime)
	{
		builder.AddFloat(3, stopTime, 0.0);
	}

	public static void AddMoveMotionType(FlatBufferBuilder builder, TMoveToPointType moveMotionType)
	{
		builder.AddByte(4, (byte)moveMotionType, (byte)0);
	}

	public static void AddMoveMotion(FlatBufferBuilder builder, int moveMotionOffset)
	{
		builder.AddOffset(5, moveMotionOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ICycleMoveToPoints> EndICycleMoveToPoints(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICycleMoveToPoints>(builder.EndTable());
	}

	public ICycleMoveToPointsT UnPack()
	{
		ICycleMoveToPointsT cycleMoveToPointsT = new ICycleMoveToPointsT();
		UnPackTo(cycleMoveToPointsT);
		return cycleMoveToPointsT;
	}

	public void UnPackTo(ICycleMoveToPointsT _o)
	{
		_o.Type = Type;
		_o.Points = new List<IVectorInfoT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
		_o.IsLoop = IsLoop;
		_o.StopTime = StopTime;
		_o.MoveMotion = new TMoveToPointTypeUnion();
		_o.MoveMotion.Type = MoveMotionType;
		switch (MoveMotionType)
		{
		case TMoveToPointType.IUniformMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IUniformMotion>().HasValue ? this.MoveMotion<IUniformMotion>().Value.UnPack() : null);
			break;
		case TMoveToPointType.IVariableMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IVariableMotion>().HasValue ? this.MoveMotion<IVariableMotion>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICycleMoveToPoints> Pack(FlatBufferBuilder builder, ICycleMoveToPointsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pointsOffset = default;
		if (_o.Points != null)
		{
			Offset<IVectorInfo>[] array = new Offset<IVectorInfo>[_o.Points.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVectorInfo.Pack(builder, _o.Points[i]);
			}
			pointsOffset = CreatePointsVector(builder, array);
		}
		TMoveToPointType moveMotion_type = ((_o.MoveMotion != null) ? _o.MoveMotion.Type : TMoveToPointType.NONE);
		int moveMotionOffset = ((_o.MoveMotion != null) ? TMoveToPointTypeUnion.Pack(builder, _o.MoveMotion) : 0);
		return CreateICycleMoveToPoints(builder, _o.Type, pointsOffset, _o.IsLoop, _o.StopTime, moveMotion_type, moveMotionOffset, _o.NullMask);
	}
}
