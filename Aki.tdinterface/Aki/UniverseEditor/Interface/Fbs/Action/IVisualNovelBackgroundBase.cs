using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelBackgroundBase : IFlatbufferObject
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

	public static IVisualNovelBackgroundBase GetRootAsIVisualNovelBackgroundBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelBackgroundBase(_bb, default);
	}

	public static IVisualNovelBackgroundBase GetRootAsIVisualNovelBackgroundBase(ByteBuffer _bb, IVisualNovelBackgroundBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelBackgroundBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelBackgroundBase> CreateIVisualNovelBackgroundBase(FlatBufferBuilder builder, EVisualNovelBackgroundType Type = EVisualNovelBackgroundType.Load)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelBackgroundBase(builder);
	}

	public static void StartIVisualNovelBackgroundBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelBackgroundType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelBackgroundBase> EndIVisualNovelBackgroundBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelBackgroundBase>(builder.EndTable());
	}

	public IVisualNovelBackgroundBaseT UnPack()
	{
		IVisualNovelBackgroundBaseT visualNovelBackgroundBaseT = new IVisualNovelBackgroundBaseT();
		UnPackTo(visualNovelBackgroundBaseT);
		return visualNovelBackgroundBaseT;
	}

	public void UnPackTo(IVisualNovelBackgroundBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelBackgroundBase> Pack(FlatBufferBuilder builder, IVisualNovelBackgroundBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelBackgroundBase(builder, _o.Type);
	}
}
