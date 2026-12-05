using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelStopScreenEffectConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelStopScreenEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelStopScreenEffectType.Persistent;
			}
			return (EVisualNovelStopScreenEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelStopScreenEffectConfigBase GetRootAsIVisualNovelStopScreenEffectConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelStopScreenEffectConfigBase(_bb, default);
	}

	public static IVisualNovelStopScreenEffectConfigBase GetRootAsIVisualNovelStopScreenEffectConfigBase(ByteBuffer _bb, IVisualNovelStopScreenEffectConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelStopScreenEffectConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelStopScreenEffectConfigBase> CreateIVisualNovelStopScreenEffectConfigBase(FlatBufferBuilder builder, EVisualNovelStopScreenEffectType Type = EVisualNovelStopScreenEffectType.Persistent)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelStopScreenEffectConfigBase(builder);
	}

	public static void StartIVisualNovelStopScreenEffectConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelStopScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelStopScreenEffectConfigBase> EndIVisualNovelStopScreenEffectConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelStopScreenEffectConfigBase>(builder.EndTable());
	}

	public IVisualNovelStopScreenEffectConfigBaseT UnPack()
	{
		IVisualNovelStopScreenEffectConfigBaseT visualNovelStopScreenEffectConfigBaseT = new IVisualNovelStopScreenEffectConfigBaseT();
		UnPackTo(visualNovelStopScreenEffectConfigBaseT);
		return visualNovelStopScreenEffectConfigBaseT;
	}

	public void UnPackTo(IVisualNovelStopScreenEffectConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelStopScreenEffectConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelStopScreenEffectConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelStopScreenEffectConfigBase(builder, _o.Type);
	}
}
