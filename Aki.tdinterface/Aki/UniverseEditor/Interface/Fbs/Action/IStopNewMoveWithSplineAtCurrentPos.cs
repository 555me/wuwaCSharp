using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopNewMoveWithSplineAtCurrentPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStopNewMoveWithSplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStopNewMoveWithSplineType.StopAtCurrentPos;
			}
			return (EStopNewMoveWithSplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStopNewMoveWithSplineAtCurrentPos GetRootAsIStopNewMoveWithSplineAtCurrentPos(ByteBuffer _bb)
	{
		return GetRootAsIStopNewMoveWithSplineAtCurrentPos(_bb, default);
	}

	public static IStopNewMoveWithSplineAtCurrentPos GetRootAsIStopNewMoveWithSplineAtCurrentPos(ByteBuffer _bb, IStopNewMoveWithSplineAtCurrentPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopNewMoveWithSplineAtCurrentPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopNewMoveWithSplineAtCurrentPos> CreateIStopNewMoveWithSplineAtCurrentPos(FlatBufferBuilder builder, EStopNewMoveWithSplineType Type = EStopNewMoveWithSplineType.StopAtCurrentPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStopNewMoveWithSplineAtCurrentPos(builder);
	}

	public static void StartIStopNewMoveWithSplineAtCurrentPos(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EStopNewMoveWithSplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStopNewMoveWithSplineAtCurrentPos> EndIStopNewMoveWithSplineAtCurrentPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopNewMoveWithSplineAtCurrentPos>(builder.EndTable());
	}

	public IStopNewMoveWithSplineAtCurrentPosT UnPack()
	{
		IStopNewMoveWithSplineAtCurrentPosT stopNewMoveWithSplineAtCurrentPosT = new IStopNewMoveWithSplineAtCurrentPosT();
		UnPackTo(stopNewMoveWithSplineAtCurrentPosT);
		return stopNewMoveWithSplineAtCurrentPosT;
	}

	public void UnPackTo(IStopNewMoveWithSplineAtCurrentPosT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStopNewMoveWithSplineAtCurrentPos> Pack(FlatBufferBuilder builder, IStopNewMoveWithSplineAtCurrentPosT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStopNewMoveWithSplineAtCurrentPos(builder, _o.Type);
	}
}
