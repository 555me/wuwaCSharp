using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPlayScreenEffectConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelScreenEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelScreenEffectType.OneShot;
			}
			return (EVisualNovelScreenEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelPlayScreenEffectConfigBase GetRootAsIVisualNovelPlayScreenEffectConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPlayScreenEffectConfigBase(_bb, default);
	}

	public static IVisualNovelPlayScreenEffectConfigBase GetRootAsIVisualNovelPlayScreenEffectConfigBase(ByteBuffer _bb, IVisualNovelPlayScreenEffectConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPlayScreenEffectConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPlayScreenEffectConfigBase> CreateIVisualNovelPlayScreenEffectConfigBase(FlatBufferBuilder builder, EVisualNovelScreenEffectType Type = EVisualNovelScreenEffectType.OneShot)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelPlayScreenEffectConfigBase(builder);
	}

	public static void StartIVisualNovelPlayScreenEffectConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelPlayScreenEffectConfigBase> EndIVisualNovelPlayScreenEffectConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPlayScreenEffectConfigBase>(builder.EndTable());
	}

	public IVisualNovelPlayScreenEffectConfigBaseT UnPack()
	{
		IVisualNovelPlayScreenEffectConfigBaseT visualNovelPlayScreenEffectConfigBaseT = new IVisualNovelPlayScreenEffectConfigBaseT();
		UnPackTo(visualNovelPlayScreenEffectConfigBaseT);
		return visualNovelPlayScreenEffectConfigBaseT;
	}

	public void UnPackTo(IVisualNovelPlayScreenEffectConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelPlayScreenEffectConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelPlayScreenEffectConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelPlayScreenEffectConfigBase(builder, _o.Type);
	}
}
