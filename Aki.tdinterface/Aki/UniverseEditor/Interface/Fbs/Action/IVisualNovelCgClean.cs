using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelCgClean : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelCgType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelCgType.LoadPrefab;
			}
			return (EVisualNovelCgType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelCgClean GetRootAsIVisualNovelCgClean(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelCgClean(_bb, default);
	}

	public static IVisualNovelCgClean GetRootAsIVisualNovelCgClean(ByteBuffer _bb, IVisualNovelCgClean obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelCgClean __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelCgClean> CreateIVisualNovelCgClean(FlatBufferBuilder builder, EVisualNovelCgType Type = EVisualNovelCgType.LoadPrefab)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelCgClean(builder);
	}

	public static void StartIVisualNovelCgClean(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelCgType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelCgClean> EndIVisualNovelCgClean(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelCgClean>(builder.EndTable());
	}

	public IVisualNovelCgCleanT UnPack()
	{
		IVisualNovelCgCleanT visualNovelCgCleanT = new IVisualNovelCgCleanT();
		UnPackTo(visualNovelCgCleanT);
		return visualNovelCgCleanT;
	}

	public void UnPackTo(IVisualNovelCgCleanT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelCgClean> Pack(FlatBufferBuilder builder, IVisualNovelCgCleanT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelCgClean(builder, _o.Type);
	}
}
