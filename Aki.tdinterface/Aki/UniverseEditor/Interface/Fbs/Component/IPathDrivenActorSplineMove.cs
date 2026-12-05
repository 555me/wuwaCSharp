using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathDrivenActorMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathDrivenActorMoveType.Spline;
			}
			return (EPathDrivenActorMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityIdsLength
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

	public bool IsRandomSpline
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

	public bool IsChainedSpline
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLoop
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

	public bool IsFollowSplineDir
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

	public static IPathDrivenActorSplineMove GetRootAsIPathDrivenActorSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorSplineMove(_bb, default);
	}

	public static IPathDrivenActorSplineMove GetRootAsIPathDrivenActorSplineMove(ByteBuffer _bb, IPathDrivenActorSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SplineEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSplineEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetSplineEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IPathDrivenActorSplineMove> CreateIPathDrivenActorSplineMove(FlatBufferBuilder builder, EPathDrivenActorMoveType Type = EPathDrivenActorMoveType.Spline, VectorOffset SplineEntityIdsOffset = default(VectorOffset), bool IsRandomSpline = false, bool IsChainedSpline = false, bool IsLoop = false, bool IsFollowSplineDir = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddSplineEntityIds(builder, SplineEntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddIsFollowSplineDir(builder, IsFollowSplineDir);
		AddIsLoop(builder, IsLoop);
		AddIsChainedSpline(builder, IsChainedSpline);
		AddIsRandomSpline(builder, IsRandomSpline);
		AddType(builder, Type);
		return EndIPathDrivenActorSplineMove(builder);
	}

	public static void StartIPathDrivenActorSplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EPathDrivenActorMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityIds(FlatBufferBuilder builder, VectorOffset splineEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, splineEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateSplineEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSplineEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSplineEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsRandomSpline(FlatBufferBuilder builder, bool isRandomSpline)
	{
		builder.AddBool(2, isRandomSpline, false);
	}

	public static void AddIsChainedSpline(FlatBufferBuilder builder, bool isChainedSpline)
	{
		builder.AddBool(3, isChainedSpline, false);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(4, isLoop, false);
	}

	public static void AddIsFollowSplineDir(FlatBufferBuilder builder, bool isFollowSplineDir)
	{
		builder.AddBool(5, isFollowSplineDir, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPathDrivenActorSplineMove> EndIPathDrivenActorSplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorSplineMove>(builder.EndTable());
	}

	public IPathDrivenActorSplineMoveT UnPack()
	{
		IPathDrivenActorSplineMoveT pathDrivenActorSplineMoveT = new IPathDrivenActorSplineMoveT();
		UnPackTo(pathDrivenActorSplineMoveT);
		return pathDrivenActorSplineMoveT;
	}

	public void UnPackTo(IPathDrivenActorSplineMoveT _o)
	{
		_o.Type = Type;
		_o.SplineEntityIds = new List<int>();
		for (int i = 0; i < SplineEntityIdsLength; i++)
		{
			_o.SplineEntityIds.Add(SplineEntityIds(i));
		}
		_o.IsRandomSpline = IsRandomSpline;
		_o.IsChainedSpline = IsChainedSpline;
		_o.IsLoop = IsLoop;
		_o.IsFollowSplineDir = IsFollowSplineDir;
		_o.NullMask = NullMask;
	}

	public static Offset<IPathDrivenActorSplineMove> Pack(FlatBufferBuilder builder, IPathDrivenActorSplineMoveT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset splineEntityIdsOffset = default;
		if (_o.SplineEntityIds != null)
		{
			int[] data = _o.SplineEntityIds.ToArray();
			splineEntityIdsOffset = CreateSplineEntityIdsVector(builder, data);
		}
		return CreateIPathDrivenActorSplineMove(builder, _o.Type, splineEntityIdsOffset, _o.IsRandomSpline, _o.IsChainedSpline, _o.IsLoop, _o.IsFollowSplineDir, _o.NullMask);
	}
}
