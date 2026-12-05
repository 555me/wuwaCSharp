using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPlayScreenEffectCustom : IFlatbufferObject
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

	public EVisualNovelScreenEffectCustomType CustomType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVisualNovelScreenEffectCustomType.BurstEye;
			}
			return (EVisualNovelScreenEffectCustomType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelPlayScreenEffectCustom GetRootAsIVisualNovelPlayScreenEffectCustom(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPlayScreenEffectCustom(_bb, default);
	}

	public static IVisualNovelPlayScreenEffectCustom GetRootAsIVisualNovelPlayScreenEffectCustom(ByteBuffer _bb, IVisualNovelPlayScreenEffectCustom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPlayScreenEffectCustom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelPlayScreenEffectCustom> CreateIVisualNovelPlayScreenEffectCustom(FlatBufferBuilder builder, EVisualNovelScreenEffectType Type = EVisualNovelScreenEffectType.OneShot, EVisualNovelScreenEffectCustomType CustomType = EVisualNovelScreenEffectCustomType.BurstEye)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCustomType(builder, CustomType);
		AddType(builder, Type);
		return EndIVisualNovelPlayScreenEffectCustom(builder);
	}

	public static void StartIVisualNovelPlayScreenEffectCustom(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelScreenEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCustomType(FlatBufferBuilder builder, EVisualNovelScreenEffectCustomType customType)
	{
		builder.AddByte(1, (byte)customType, (byte)0);
	}

	public static Offset<IVisualNovelPlayScreenEffectCustom> EndIVisualNovelPlayScreenEffectCustom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPlayScreenEffectCustom>(builder.EndTable());
	}

	public IVisualNovelPlayScreenEffectCustomT UnPack()
	{
		IVisualNovelPlayScreenEffectCustomT visualNovelPlayScreenEffectCustomT = new IVisualNovelPlayScreenEffectCustomT();
		UnPackTo(visualNovelPlayScreenEffectCustomT);
		return visualNovelPlayScreenEffectCustomT;
	}

	public void UnPackTo(IVisualNovelPlayScreenEffectCustomT _o)
	{
		_o.Type = Type;
		_o.CustomType = CustomType;
	}

	public static Offset<IVisualNovelPlayScreenEffectCustom> Pack(FlatBufferBuilder builder, IVisualNovelPlayScreenEffectCustomT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelPlayScreenEffectCustom(builder, _o.Type, _o.CustomType);
	}
}
