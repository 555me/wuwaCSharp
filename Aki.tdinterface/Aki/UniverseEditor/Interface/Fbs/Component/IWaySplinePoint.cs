using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaySplinePoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? ArriveTangent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? LeaveTangent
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

	public ESplineLine LineType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ESplineLine.Linear;
			}
			return (ESplineLine)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rotation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TWaySplinePointType PointTypeType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return TWaySplinePointType.NONE;
			}
			return (TWaySplinePointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWaySplinePoint GetRootAsIWaySplinePoint(ByteBuffer _bb)
	{
		return GetRootAsIWaySplinePoint(_bb, default);
	}

	public static IWaySplinePoint GetRootAsIWaySplinePoint(ByteBuffer _bb, IWaySplinePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaySplinePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PointType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IWaySplineCommonPoint PointTypeAsIWaySplineCommonPoint()
	{
		return this.PointType<IWaySplineCommonPoint>().Value;
	}

	public IWaySplineStartPoint PointTypeAsIWaySplineStartPoint()
	{
		return this.PointType<IWaySplineStartPoint>().Value;
	}

	public static Offset<IWaySplinePoint> CreateIWaySplinePoint(FlatBufferBuilder builder, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArriveTangentOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> LeaveTangentOffset = default(Offset<IVectorInfo>), ESplineLine LineType = ESplineLine.Linear, Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), TWaySplinePointType PointType_type = TWaySplinePointType.NONE, int PointTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddPointType(builder, PointTypeOffset);
		AddRotation(builder, RotationOffset);
		AddLeaveTangent(builder, LeaveTangentOffset);
		AddArriveTangent(builder, ArriveTangentOffset);
		AddPosition(builder, PositionOffset);
		AddPointTypeType(builder, PointType_type);
		AddLineType(builder, LineType);
		return EndIWaySplinePoint(builder);
	}

	public static void StartIWaySplinePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddArriveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> arriveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, arriveTangentOffset.Value, 0);
	}

	public static void AddLeaveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> leaveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, leaveTangentOffset.Value, 0);
	}

	public static void AddLineType(FlatBufferBuilder builder, ESplineLine lineType)
	{
		builder.AddByte(3, (byte)lineType, (byte)0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotationOffset.Value, 0);
	}

	public static void AddPointTypeType(FlatBufferBuilder builder, TWaySplinePointType pointTypeType)
	{
		builder.AddByte(5, (byte)pointTypeType, (byte)0);
	}

	public static void AddPointType(FlatBufferBuilder builder, int pointTypeOffset)
	{
		builder.AddOffset(6, pointTypeOffset, 0);
	}

	public static Offset<IWaySplinePoint> EndIWaySplinePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaySplinePoint>(builder.EndTable());
	}

	public IWaySplinePointT UnPack()
	{
		IWaySplinePointT waySplinePointT = new IWaySplinePointT();
		UnPackTo(waySplinePointT);
		return waySplinePointT;
	}

	public void UnPackTo(IWaySplinePointT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.ArriveTangent = (ArriveTangent.HasValue ? ArriveTangent.Value.UnPack() : null);
		_o.LeaveTangent = (LeaveTangent.HasValue ? LeaveTangent.Value.UnPack() : null);
		_o.LineType = LineType;
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.PointType = new TWaySplinePointTypeUnion();
		_o.PointType.Type = PointTypeType;
		switch (PointTypeType)
		{
		case TWaySplinePointType.IWaySplineCommonPoint:
			_o.PointType.Value = (this.PointType<IWaySplineCommonPoint>().HasValue ? this.PointType<IWaySplineCommonPoint>().Value.UnPack() : null);
			break;
		case TWaySplinePointType.IWaySplineStartPoint:
			_o.PointType.Value = (this.PointType<IWaySplineStartPoint>().HasValue ? this.PointType<IWaySplineStartPoint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IWaySplinePoint> Pack(FlatBufferBuilder builder, IWaySplinePointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> arriveTangentOffset = ((_o.ArriveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ArriveTangent));
		Offset<IVectorInfo> leaveTangentOffset = ((_o.LeaveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LeaveTangent));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		TWaySplinePointType pointType_type = ((_o.PointType != null) ? _o.PointType.Type : TWaySplinePointType.NONE);
		int pointTypeOffset = ((_o.PointType != null) ? TWaySplinePointTypeUnion.Pack(builder, _o.PointType) : 0);
		return CreateIWaySplinePoint(builder, positionOffset, arriveTangentOffset, leaveTangentOffset, _o.LineType, rotationOffset, pointType_type, pointTypeOffset);
	}
}
