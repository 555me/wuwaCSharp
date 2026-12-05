using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerNewSplineStopTarget : IFlatbufferObject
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

	public static IPlayerNewSplineStopTarget GetRootAsIPlayerNewSplineStopTarget(ByteBuffer _bb)
	{
		return GetRootAsIPlayerNewSplineStopTarget(_bb, default);
	}

	public static IPlayerNewSplineStopTarget GetRootAsIPlayerNewSplineStopTarget(ByteBuffer _bb, IPlayerNewSplineStopTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerNewSplineStopTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerNewSplineStopTarget> CreateIPlayerNewSplineStopTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerNewSplineStopTarget(builder);
	}

	public static void StartIPlayerNewSplineStopTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerNewSplineStopTarget> EndIPlayerNewSplineStopTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerNewSplineStopTarget>(builder.EndTable());
	}

	public IPlayerNewSplineStopTargetT UnPack()
	{
		IPlayerNewSplineStopTargetT playerNewSplineStopTargetT = new IPlayerNewSplineStopTargetT();
		UnPackTo(playerNewSplineStopTargetT);
		return playerNewSplineStopTargetT;
	}

	public void UnPackTo(IPlayerNewSplineStopTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerNewSplineStopTarget> Pack(FlatBufferBuilder builder, IPlayerNewSplineStopTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerNewSplineStopTarget(builder, _o.Type);
	}
}
