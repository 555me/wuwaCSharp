using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INavMeshAkiEntitySource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENavMeshSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENavMeshSourceType.AkiEntitySource;
			}
			return (ENavMeshSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SourceId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INavMeshAkiEntitySource GetRootAsINavMeshAkiEntitySource(ByteBuffer _bb)
	{
		return GetRootAsINavMeshAkiEntitySource(_bb, default);
	}

	public static INavMeshAkiEntitySource GetRootAsINavMeshAkiEntitySource(ByteBuffer _bb, INavMeshAkiEntitySource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INavMeshAkiEntitySource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INavMeshAkiEntitySource> CreateINavMeshAkiEntitySource(FlatBufferBuilder builder, ENavMeshSourceType Type = ENavMeshSourceType.AkiEntitySource, int SourceId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSourceId(builder, SourceId);
		AddType(builder, Type);
		return EndINavMeshAkiEntitySource(builder);
	}

	public static void StartINavMeshAkiEntitySource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENavMeshSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSourceId(FlatBufferBuilder builder, int sourceId)
	{
		builder.AddInt(1, sourceId, 0);
	}

	public static Offset<INavMeshAkiEntitySource> EndINavMeshAkiEntitySource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INavMeshAkiEntitySource>(builder.EndTable());
	}

	public INavMeshAkiEntitySourceT UnPack()
	{
		INavMeshAkiEntitySourceT navMeshAkiEntitySourceT = new INavMeshAkiEntitySourceT();
		UnPackTo(navMeshAkiEntitySourceT);
		return navMeshAkiEntitySourceT;
	}

	public void UnPackTo(INavMeshAkiEntitySourceT _o)
	{
		_o.Type = Type;
		_o.SourceId = SourceId;
	}

	public static Offset<INavMeshAkiEntitySource> Pack(FlatBufferBuilder builder, INavMeshAkiEntitySourceT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINavMeshAkiEntitySource(builder, _o.Type, _o.SourceId);
	}
}
