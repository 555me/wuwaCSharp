using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorInitialSpawnHandle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Index
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EPathDrivenActorInitialSpawnHandleType HandleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
			}
			return (EPathDrivenActorInitialSpawnHandleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPathDrivenActorInitialSpawnHandle GetRootAsIPathDrivenActorInitialSpawnHandle(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorInitialSpawnHandle(_bb, default);
	}

	public static IPathDrivenActorInitialSpawnHandle GetRootAsIPathDrivenActorInitialSpawnHandle(ByteBuffer _bb, IPathDrivenActorInitialSpawnHandle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorInitialSpawnHandle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathDrivenActorInitialSpawnHandle> CreateIPathDrivenActorInitialSpawnHandle(FlatBufferBuilder builder, int Index = 0, EPathDrivenActorInitialSpawnHandleType HandleType = EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIndex(builder, Index);
		AddHandleType(builder, HandleType);
		return EndIPathDrivenActorInitialSpawnHandle(builder);
	}

	public static void StartIPathDrivenActorInitialSpawnHandle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(0, index, 0);
	}

	public static void AddHandleType(FlatBufferBuilder builder, EPathDrivenActorInitialSpawnHandleType handleType)
	{
		builder.AddByte(1, (byte)handleType, (byte)0);
	}

	public static Offset<IPathDrivenActorInitialSpawnHandle> EndIPathDrivenActorInitialSpawnHandle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorInitialSpawnHandle>(builder.EndTable());
	}

	public IPathDrivenActorInitialSpawnHandleT UnPack()
	{
		IPathDrivenActorInitialSpawnHandleT pathDrivenActorInitialSpawnHandleT = new IPathDrivenActorInitialSpawnHandleT();
		UnPackTo(pathDrivenActorInitialSpawnHandleT);
		return pathDrivenActorInitialSpawnHandleT;
	}

	public void UnPackTo(IPathDrivenActorInitialSpawnHandleT _o)
	{
		_o.Index = Index;
		_o.HandleType = HandleType;
	}

	public static Offset<IPathDrivenActorInitialSpawnHandle> Pack(FlatBufferBuilder builder, IPathDrivenActorInitialSpawnHandleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathDrivenActorInitialSpawnHandle(builder, _o.Index, _o.HandleType);
	}
}
