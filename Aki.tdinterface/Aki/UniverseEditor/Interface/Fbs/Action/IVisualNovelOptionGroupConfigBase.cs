using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelOptionGroupConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelOptionGroupType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelOptionGroupType.Normal;
			}
			return (EVisualNovelOptionGroupType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelOptionGroupConfigBase GetRootAsIVisualNovelOptionGroupConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelOptionGroupConfigBase(_bb, default);
	}

	public static IVisualNovelOptionGroupConfigBase GetRootAsIVisualNovelOptionGroupConfigBase(ByteBuffer _bb, IVisualNovelOptionGroupConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelOptionGroupConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelOptionGroupConfigBase> CreateIVisualNovelOptionGroupConfigBase(FlatBufferBuilder builder, EVisualNovelOptionGroupType Type = EVisualNovelOptionGroupType.Normal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelOptionGroupConfigBase(builder);
	}

	public static void StartIVisualNovelOptionGroupConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelOptionGroupType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelOptionGroupConfigBase> EndIVisualNovelOptionGroupConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelOptionGroupConfigBase>(builder.EndTable());
	}

	public IVisualNovelOptionGroupConfigBaseT UnPack()
	{
		IVisualNovelOptionGroupConfigBaseT visualNovelOptionGroupConfigBaseT = new IVisualNovelOptionGroupConfigBaseT();
		UnPackTo(visualNovelOptionGroupConfigBaseT);
		return visualNovelOptionGroupConfigBaseT;
	}

	public void UnPackTo(IVisualNovelOptionGroupConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelOptionGroupConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelOptionGroupConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelOptionGroupConfigBase(builder, _o.Type);
	}
}
