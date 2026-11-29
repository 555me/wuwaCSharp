using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelBackgroundClean : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelBackgroundType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelBackgroundType.Load;
			}
			return (EVisualNovelBackgroundType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelBackgroundClean GetRootAsIVisualNovelBackgroundClean(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelBackgroundClean(_bb, default);
	}

	public static IVisualNovelBackgroundClean GetRootAsIVisualNovelBackgroundClean(ByteBuffer _bb, IVisualNovelBackgroundClean obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelBackgroundClean __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelBackgroundClean> CreateIVisualNovelBackgroundClean(FlatBufferBuilder builder, EVisualNovelBackgroundType Type = EVisualNovelBackgroundType.Load)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelBackgroundClean(builder);
	}

	public static void StartIVisualNovelBackgroundClean(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelBackgroundClean> EndIVisualNovelBackgroundClean(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelBackgroundClean>(builder.EndTable());
	}

	public IVisualNovelBackgroundCleanT UnPack()
	{
		IVisualNovelBackgroundCleanT visualNovelBackgroundCleanT = new IVisualNovelBackgroundCleanT();
		UnPackTo(visualNovelBackgroundCleanT);
		return visualNovelBackgroundCleanT;
	}

	public void UnPackTo(IVisualNovelBackgroundCleanT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelBackgroundClean> Pack(FlatBufferBuilder builder, IVisualNovelBackgroundCleanT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelBackgroundClean(builder, _o.Type);
	}
}
