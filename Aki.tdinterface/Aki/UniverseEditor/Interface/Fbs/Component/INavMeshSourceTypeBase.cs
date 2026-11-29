using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INavMeshSourceTypeBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INavMeshSourceTypeBase GetRootAsINavMeshSourceTypeBase(ByteBuffer _bb)
	{
		return GetRootAsINavMeshSourceTypeBase(_bb, default);
	}

	public static INavMeshSourceTypeBase GetRootAsINavMeshSourceTypeBase(ByteBuffer _bb, INavMeshSourceTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INavMeshSourceTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INavMeshSourceTypeBase> CreateINavMeshSourceTypeBase(FlatBufferBuilder builder, ENavMeshSourceType Type = ENavMeshSourceType.AkiEntitySource)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINavMeshSourceTypeBase(builder);
	}

	public static void StartINavMeshSourceTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENavMeshSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INavMeshSourceTypeBase> EndINavMeshSourceTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INavMeshSourceTypeBase>(builder.EndTable());
	}

	public INavMeshSourceTypeBaseT UnPack()
	{
		INavMeshSourceTypeBaseT navMeshSourceTypeBaseT = new INavMeshSourceTypeBaseT();
		UnPackTo(navMeshSourceTypeBaseT);
		return navMeshSourceTypeBaseT;
	}

	public void UnPackTo(INavMeshSourceTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INavMeshSourceTypeBase> Pack(FlatBufferBuilder builder, INavMeshSourceTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINavMeshSourceTypeBase(builder, _o.Type);
	}
}
