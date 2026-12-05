using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWaySplineCommonPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWaySplinePointType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWaySplinePointType.Common;
			}
			return (EWaySplinePointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWaySplineCommonPoint GetRootAsIWaySplineCommonPoint(ByteBuffer _bb)
	{
		return GetRootAsIWaySplineCommonPoint(_bb, default);
	}

	public static IWaySplineCommonPoint GetRootAsIWaySplineCommonPoint(ByteBuffer _bb, IWaySplineCommonPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaySplineCommonPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWaySplineCommonPoint> CreateIWaySplineCommonPoint(FlatBufferBuilder builder, EWaySplinePointType Type = EWaySplinePointType.Common)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWaySplineCommonPoint(builder);
	}

	public static void StartIWaySplineCommonPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWaySplinePointType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWaySplineCommonPoint> EndIWaySplineCommonPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaySplineCommonPoint>(builder.EndTable());
	}

	public IWaySplineCommonPointT UnPack()
	{
		IWaySplineCommonPointT waySplineCommonPointT = new IWaySplineCommonPointT();
		UnPackTo(waySplineCommonPointT);
		return waySplineCommonPointT;
	}

	public void UnPackTo(IWaySplineCommonPointT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWaySplineCommonPoint> Pack(FlatBufferBuilder builder, IWaySplineCommonPointT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWaySplineCommonPoint(builder, _o.Type);
	}
}
