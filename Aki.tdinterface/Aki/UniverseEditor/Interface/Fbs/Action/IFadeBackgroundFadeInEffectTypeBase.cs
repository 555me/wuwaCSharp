using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFadeBackgroundFadeInEffectTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFadeBackgroundFadeInEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFadeBackgroundFadeInEffectType.Black;
			}
			return (EFadeBackgroundFadeInEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFadeBackgroundFadeInEffectTypeBase GetRootAsIFadeBackgroundFadeInEffectTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIFadeBackgroundFadeInEffectTypeBase(_bb, default);
	}

	public static IFadeBackgroundFadeInEffectTypeBase GetRootAsIFadeBackgroundFadeInEffectTypeBase(ByteBuffer _bb, IFadeBackgroundFadeInEffectTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFadeBackgroundFadeInEffectTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFadeBackgroundFadeInEffectTypeBase> CreateIFadeBackgroundFadeInEffectTypeBase(FlatBufferBuilder builder, EFadeBackgroundFadeInEffectType Type = EFadeBackgroundFadeInEffectType.Black)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFadeBackgroundFadeInEffectTypeBase(builder);
	}

	public static void StartIFadeBackgroundFadeInEffectTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFadeBackgroundFadeInEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFadeBackgroundFadeInEffectTypeBase> EndIFadeBackgroundFadeInEffectTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFadeBackgroundFadeInEffectTypeBase>(builder.EndTable());
	}

	public IFadeBackgroundFadeInEffectTypeBaseT UnPack()
	{
		IFadeBackgroundFadeInEffectTypeBaseT fadeBackgroundFadeInEffectTypeBaseT = new IFadeBackgroundFadeInEffectTypeBaseT();
		UnPackTo(fadeBackgroundFadeInEffectTypeBaseT);
		return fadeBackgroundFadeInEffectTypeBaseT;
	}

	public void UnPackTo(IFadeBackgroundFadeInEffectTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFadeBackgroundFadeInEffectTypeBase> Pack(FlatBufferBuilder builder, IFadeBackgroundFadeInEffectTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFadeBackgroundFadeInEffectTypeBase(builder, _o.Type);
	}
}
