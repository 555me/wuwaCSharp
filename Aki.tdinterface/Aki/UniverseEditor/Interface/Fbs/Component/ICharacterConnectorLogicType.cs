using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICharacterConnectorLogicType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECharacterConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECharacterConnectorLogicType.Range;
			}
			return (ECharacterConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterConnectorLogicType GetRootAsICharacterConnectorLogicType(ByteBuffer _bb)
	{
		return GetRootAsICharacterConnectorLogicType(_bb, default);
	}

	public static ICharacterConnectorLogicType GetRootAsICharacterConnectorLogicType(ByteBuffer _bb, ICharacterConnectorLogicType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterConnectorLogicType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICharacterConnectorLogicType> CreateICharacterConnectorLogicType(FlatBufferBuilder builder, ECharacterConnectorLogicType Type = ECharacterConnectorLogicType.Range, Offset<IConnectorEffectConfig> EffectConfigOffset = default(Offset<IConnectorEffectConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEffectConfig(builder, EffectConfigOffset);
		AddType(builder, Type);
		return EndICharacterConnectorLogicType(builder);
	}

	public static void StartICharacterConnectorLogicType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECharacterConnectorLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IConnectorEffectConfig> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectConfigOffset.Value, 0);
	}

	public static Offset<ICharacterConnectorLogicType> EndICharacterConnectorLogicType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterConnectorLogicType>(builder.EndTable());
	}

	public ICharacterConnectorLogicTypeT UnPack()
	{
		ICharacterConnectorLogicTypeT characterConnectorLogicTypeT = new ICharacterConnectorLogicTypeT();
		UnPackTo(characterConnectorLogicTypeT);
		return characterConnectorLogicTypeT;
	}

	public void UnPackTo(ICharacterConnectorLogicTypeT _o)
	{
		_o.Type = Type;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
	}

	public static Offset<ICharacterConnectorLogicType> Pack(FlatBufferBuilder builder, ICharacterConnectorLogicTypeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConnectorEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IConnectorEffectConfig>) : IConnectorEffectConfig.Pack(builder, _o.EffectConfig));
		return CreateICharacterConnectorLogicType(builder, _o.Type, effectConfigOffset);
	}
}
