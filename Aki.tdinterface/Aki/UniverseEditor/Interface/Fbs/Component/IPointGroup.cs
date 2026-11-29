using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPointGroupByLayer? GroupConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPointGroupByLayer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPointGroup GetRootAsIPointGroup(ByteBuffer _bb)
	{
		return GetRootAsIPointGroup(_bb, default);
	}

	public static IPointGroup GetRootAsIPointGroup(ByteBuffer _bb, IPointGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointGroup __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IPointGroup> CreateIPointGroup(FlatBufferBuilder builder, Offset<IPointGroupByLayer> GroupConfigOffset = default(Offset<IPointGroupByLayer>), VectorOffset PointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPoints(builder, PointsOffset);
		AddGroupConfig(builder, GroupConfigOffset);
		return EndIPointGroup(builder);
	}

	public static void StartIPointGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGroupConfig(FlatBufferBuilder builder, Offset<IPointGroupByLayer> groupConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, groupConfigOffset.Value, 0);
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

	public static Offset<IPointGroup> EndIPointGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointGroup>(builder.EndTable());
	}

	public IPointGroupT UnPack()
	{
		IPointGroupT pointGroupT = new IPointGroupT();
		UnPackTo(pointGroupT);
		return pointGroupT;
	}

	public void UnPackTo(IPointGroupT _o)
	{
		_o.GroupConfig = (GroupConfig.HasValue ? GroupConfig.Value.UnPack() : null);
		_o.Points = new List<IVectorInfoT>();
		for (int i = 0; i < PointsLength; i++)
		{
			_o.Points.Add(Points(i).HasValue ? Points(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPointGroup> Pack(FlatBufferBuilder builder, IPointGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPointGroupByLayer> groupConfigOffset = ((_o.GroupConfig == null) ? default(Offset<IPointGroupByLayer>) : IPointGroupByLayer.Pack(builder, _o.GroupConfig));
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
		return CreateIPointGroup(builder, groupConfigOffset, pointsOffset);
	}
}
