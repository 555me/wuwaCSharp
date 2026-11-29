using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelTransitionType.Location;
			}
			return (EVisualNovelTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelTransitionConfigBase GetRootAsIVisualNovelTransitionConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionConfigBase(_bb, default);
	}

	public static IVisualNovelTransitionConfigBase GetRootAsIVisualNovelTransitionConfigBase(ByteBuffer _bb, IVisualNovelTransitionConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelTransitionConfigBase> CreateIVisualNovelTransitionConfigBase(FlatBufferBuilder builder, EVisualNovelTransitionType Type = EVisualNovelTransitionType.Location)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelTransitionConfigBase(builder);
	}

	public static void StartIVisualNovelTransitionConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelTransitionConfigBase> EndIVisualNovelTransitionConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelTransitionConfigBase>(builder.EndTable());
	}

	public IVisualNovelTransitionConfigBaseT UnPack()
	{
		IVisualNovelTransitionConfigBaseT visualNovelTransitionConfigBaseT = new IVisualNovelTransitionConfigBaseT();
		UnPackTo(visualNovelTransitionConfigBaseT);
		return visualNovelTransitionConfigBaseT;
	}

	public void UnPackTo(IVisualNovelTransitionConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelTransitionConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelTransitionConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelTransitionConfigBase(builder, _o.Type);
	}
}
