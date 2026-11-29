using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorMoveBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPathDrivenActorMoveBase GetRootAsIPathDrivenActorMoveBase(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorMoveBase(_bb, default);
	}

	public static IPathDrivenActorMoveBase GetRootAsIPathDrivenActorMoveBase(ByteBuffer _bb, IPathDrivenActorMoveBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorMoveBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathDrivenActorMoveBase> CreateIPathDrivenActorMoveBase(FlatBufferBuilder builder, EPathDrivenActorMoveType Type = EPathDrivenActorMoveType.Spline)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPathDrivenActorMoveBase(builder);
	}

	public static void StartIPathDrivenActorMoveBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPathDrivenActorMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPathDrivenActorMoveBase> EndIPathDrivenActorMoveBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorMoveBase>(builder.EndTable());
	}

	public IPathDrivenActorMoveBaseT UnPack()
	{
		IPathDrivenActorMoveBaseT pathDrivenActorMoveBaseT = new IPathDrivenActorMoveBaseT();
		UnPackTo(pathDrivenActorMoveBaseT);
		return pathDrivenActorMoveBaseT;
	}

	public void UnPackTo(IPathDrivenActorMoveBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPathDrivenActorMoveBase> Pack(FlatBufferBuilder builder, IPathDrivenActorMoveBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathDrivenActorMoveBase(builder, _o.Type);
	}
}
