using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhantomExhibitConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExhibitItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExhibitItemType.Phantom;
			}
			return (EExhibitItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPhantomExhibitSizeType PhantomSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPhantomExhibitSizeType.Small;
			}
			return (EPhantomExhibitSizeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IExhibitEffect? ActiveEffect
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IExhibitEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhantomExhibitConfig GetRootAsIPhantomExhibitConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhantomExhibitConfig(_bb, default);
	}

	public static IPhantomExhibitConfig GetRootAsIPhantomExhibitConfig(ByteBuffer _bb, IPhantomExhibitConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhantomExhibitConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhantomExhibitConfig> CreateIPhantomExhibitConfig(FlatBufferBuilder builder, EExhibitItemType Type = EExhibitItemType.Phantom, EPhantomExhibitSizeType PhantomSize = EPhantomExhibitSizeType.Small, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), Offset<IExhibitEffect> ActiveEffectOffset = default(Offset<IExhibitEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddActiveEffect(builder, ActiveEffectOffset);
		AddOffset(builder, OffsetOffset);
		AddPhantomSize(builder, PhantomSize);
		AddType(builder, Type);
		return EndIPhantomExhibitConfig(builder);
	}

	public static void StartIPhantomExhibitConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EExhibitItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPhantomSize(FlatBufferBuilder builder, EPhantomExhibitSizeType phantomSize)
	{
		builder.AddByte(1, (byte)phantomSize, (byte)0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static void AddActiveEffect(FlatBufferBuilder builder, Offset<IExhibitEffect> activeEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, activeEffectOffset.Value, 0);
	}

	public static Offset<IPhantomExhibitConfig> EndIPhantomExhibitConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhantomExhibitConfig>(builder.EndTable());
	}

	public IPhantomExhibitConfigT UnPack()
	{
		IPhantomExhibitConfigT phantomExhibitConfigT = new IPhantomExhibitConfigT();
		UnPackTo(phantomExhibitConfigT);
		return phantomExhibitConfigT;
	}

	public void UnPackTo(IPhantomExhibitConfigT _o)
	{
		_o.Type = Type;
		_o.PhantomSize = PhantomSize;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.ActiveEffect = (ActiveEffect.HasValue ? ActiveEffect.Value.UnPack() : null);
	}

	public static Offset<IPhantomExhibitConfig> Pack(FlatBufferBuilder builder, IPhantomExhibitConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		Offset<IExhibitEffect> activeEffectOffset = ((_o.ActiveEffect == null) ? default(Offset<IExhibitEffect>) : IExhibitEffect.Pack(builder, _o.ActiveEffect));
		return CreateIPhantomExhibitConfig(builder, _o.Type, _o.PhantomSize, offsetOffset, activeEffectOffset);
	}
}
