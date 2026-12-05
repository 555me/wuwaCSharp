using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalHolderComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IElementalAbilityConfig? AbilityConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IElementalAbilityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalHolderComponent GetRootAsIElementalHolderComponent(ByteBuffer _bb)
	{
		return GetRootAsIElementalHolderComponent(_bb, default);
	}

	public static IElementalHolderComponent GetRootAsIElementalHolderComponent(ByteBuffer _bb, IElementalHolderComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalHolderComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalHolderComponent> CreateIElementalHolderComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IElementalAbilityConfig> AbilityConfigOffset = default(Offset<IElementalAbilityConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAbilityConfig(builder, AbilityConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIElementalHolderComponent(builder);
	}

	public static void StartIElementalHolderComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAbilityConfig(FlatBufferBuilder builder, Offset<IElementalAbilityConfig> abilityConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, abilityConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IElementalHolderComponent> EndIElementalHolderComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalHolderComponent>(builder.EndTable());
	}

	public IElementalHolderComponentT UnPack()
	{
		IElementalHolderComponentT elementalHolderComponentT = new IElementalHolderComponentT();
		UnPackTo(elementalHolderComponentT);
		return elementalHolderComponentT;
	}

	public void UnPackTo(IElementalHolderComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AbilityConfig = (AbilityConfig.HasValue ? AbilityConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IElementalHolderComponent> Pack(FlatBufferBuilder builder, IElementalHolderComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IElementalAbilityConfig> abilityConfigOffset = ((_o.AbilityConfig == null) ? default(Offset<IElementalAbilityConfig>) : IElementalAbilityConfig.Pack(builder, _o.AbilityConfig));
		return CreateIElementalHolderComponent(builder, _o.Disabled, abilityConfigOffset, _o.NullMask);
	}
}
