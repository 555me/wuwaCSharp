using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeOutEffectTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundFadeOutEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundFadeOutEffectType.Black;
			}
			return (EFadeBackgroundFadeOutEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundFadeOutEffectTypeBase GetRootAsIFadeBackgroundFadeOutEffectTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeOutEffectTypeBase(_bb, default);
	}

	public static IFadeBackgroundFadeOutEffectTypeBase GetRootAsIFadeBackgroundFadeOutEffectTypeBase(ByteBuffer _bb, IFadeBackgroundFadeOutEffectTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeOutEffectTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeBackgroundFadeOutEffectTypeBase> CreateIFadeBackgroundFadeOutEffectTypeBase(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType Type = EFadeBackgroundFadeOutEffectType.Black)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFadeBackgroundFadeOutEffectTypeBase(builder);
	}

	public static void StartIFadeBackgroundFadeOutEffectTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundFadeOutEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFadeBackgroundFadeOutEffectTypeBase> EndIFadeBackgroundFadeOutEffectTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeOutEffectTypeBase>(builder.EndTable());
	}

	public IFadeBackgroundFadeOutEffectTypeBaseT UnPack()
	{
		IFadeBackgroundFadeOutEffectTypeBaseT fadeBackgroundFadeOutEffectTypeBaseT = new IFadeBackgroundFadeOutEffectTypeBaseT();
		UnPackTo(fadeBackgroundFadeOutEffectTypeBaseT);
		return fadeBackgroundFadeOutEffectTypeBaseT;
	}

	public void UnPackTo(IFadeBackgroundFadeOutEffectTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFadeBackgroundFadeOutEffectTypeBase> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeOutEffectTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFadeBackgroundFadeOutEffectTypeBase(builder, _o.Type);
	}
}
