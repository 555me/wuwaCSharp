using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INewSplineStopTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return (ENewSplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INewSplineStopTarget GetRootAsINewSplineStopTarget(ByteBuffer _bb)
	{
		return GetRootAsINewSplineStopTarget(_bb, default);
	}

	public static INewSplineStopTarget GetRootAsINewSplineStopTarget(ByteBuffer _bb, INewSplineStopTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewSplineStopTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INewSplineStopTarget> CreateINewSplineStopTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINewSplineStopTarget(builder);
	}

	public static void StartINewSplineStopTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INewSplineStopTarget> EndINewSplineStopTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INewSplineStopTarget>(builder.EndTable());
	}

	public INewSplineStopTargetT UnPack()
	{
		INewSplineStopTargetT newSplineStopTargetT = new INewSplineStopTargetT();
		UnPackTo(newSplineStopTargetT);
		return newSplineStopTargetT;
	}

	public void UnPackTo(INewSplineStopTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INewSplineStopTarget> Pack(FlatBufferBuilder builder, INewSplineStopTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINewSplineStopTarget(builder, _o.Type);
	}
}
