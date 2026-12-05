using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorSpawnBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathDrivenActorSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathDrivenActorSpawnType.IntervalSplineSpawn;
			}
			return (EPathDrivenActorSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPathDrivenActorSpawnBase GetRootAsIPathDrivenActorSpawnBase(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorSpawnBase(_bb, default);
	}

	public static IPathDrivenActorSpawnBase GetRootAsIPathDrivenActorSpawnBase(ByteBuffer _bb, IPathDrivenActorSpawnBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorSpawnBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathDrivenActorSpawnBase> CreateIPathDrivenActorSpawnBase(FlatBufferBuilder builder, EPathDrivenActorSpawnType Type = EPathDrivenActorSpawnType.IntervalSplineSpawn)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPathDrivenActorSpawnBase(builder);
	}

	public static void StartIPathDrivenActorSpawnBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPathDrivenActorSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPathDrivenActorSpawnBase> EndIPathDrivenActorSpawnBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorSpawnBase>(builder.EndTable());
	}

	public IPathDrivenActorSpawnBaseT UnPack()
	{
		IPathDrivenActorSpawnBaseT pathDrivenActorSpawnBaseT = new IPathDrivenActorSpawnBaseT();
		UnPackTo(pathDrivenActorSpawnBaseT);
		return pathDrivenActorSpawnBaseT;
	}

	public void UnPackTo(IPathDrivenActorSpawnBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPathDrivenActorSpawnBase> Pack(FlatBufferBuilder builder, IPathDrivenActorSpawnBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathDrivenActorSpawnBase(builder, _o.Type);
	}
}
