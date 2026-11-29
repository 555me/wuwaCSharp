using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFormationRoleInfoCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckFormationRoleInfo OptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckFormationRoleInfo.NONE;
			}
			return (TCheckFormationRoleInfo)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckFormationRoleInfoCondition GetRootAsICheckFormationRoleInfoCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckFormationRoleInfoCondition(_bb, default);
	}

	public static ICheckFormationRoleInfoCondition GetRootAsICheckFormationRoleInfoCondition(ByteBuffer _bb, ICheckFormationRoleInfoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFormationRoleInfoCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFeatureCollectionLevel OptionAsIFeatureCollectionLevel()
	{
		return this.Option<IFeatureCollectionLevel>().Value;
	}

	public IHasEquippedVision OptionAsIHasEquippedVision()
	{
		return this.Option<IHasEquippedVision>().Value;
	}

	public IHasUpgradableVision OptionAsIHasUpgradableVision()
	{
		return this.Option<IHasUpgradableVision>().Value;
	}

	public IRoleLevel OptionAsIRoleLevel()
	{
		return this.Option<IRoleLevel>().Value;
	}

	public IWeaponLevel OptionAsIWeaponLevel()
	{
		return this.Option<IWeaponLevel>().Value;
	}

	public static Offset<ICheckFormationRoleInfoCondition> CreateICheckFormationRoleInfoCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TCheckFormationRoleInfo Option_type = TCheckFormationRoleInfo.NONE, int OptionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		AddType(builder, Type);
		return EndICheckFormationRoleInfoCondition(builder);
	}

	public static void StartICheckFormationRoleInfoCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TCheckFormationRoleInfo optionType)
	{
		builder.AddByte(1, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(2, optionOffset, 0);
	}

	public static Offset<ICheckFormationRoleInfoCondition> EndICheckFormationRoleInfoCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFormationRoleInfoCondition>(builder.EndTable());
	}

	public ICheckFormationRoleInfoConditionT UnPack()
	{
		ICheckFormationRoleInfoConditionT checkFormationRoleInfoConditionT = new ICheckFormationRoleInfoConditionT();
		UnPackTo(checkFormationRoleInfoConditionT);
		return checkFormationRoleInfoConditionT;
	}

	public void UnPackTo(ICheckFormationRoleInfoConditionT _o)
	{
		_o.Type = Type;
		_o.Option = new TCheckFormationRoleInfoUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TCheckFormationRoleInfo.IFeatureCollectionLevel:
			_o.Option.Value = (this.Option<IFeatureCollectionLevel>().HasValue ? this.Option<IFeatureCollectionLevel>().Value.UnPack() : null);
			break;
		case TCheckFormationRoleInfo.IHasEquippedVision:
			_o.Option.Value = (this.Option<IHasEquippedVision>().HasValue ? this.Option<IHasEquippedVision>().Value.UnPack() : null);
			break;
		case TCheckFormationRoleInfo.IHasUpgradableVision:
			_o.Option.Value = (this.Option<IHasUpgradableVision>().HasValue ? this.Option<IHasUpgradableVision>().Value.UnPack() : null);
			break;
		case TCheckFormationRoleInfo.IRoleLevel:
			_o.Option.Value = (this.Option<IRoleLevel>().HasValue ? this.Option<IRoleLevel>().Value.UnPack() : null);
			break;
		case TCheckFormationRoleInfo.IWeaponLevel:
			_o.Option.Value = (this.Option<IWeaponLevel>().HasValue ? this.Option<IWeaponLevel>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckFormationRoleInfoCondition> Pack(FlatBufferBuilder builder, ICheckFormationRoleInfoConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCheckFormationRoleInfo option_type = ((_o.Option != null) ? _o.Option.Type : TCheckFormationRoleInfo.NONE);
		int optionOffset = ((_o.Option != null) ? TCheckFormationRoleInfoUnion.Pack(builder, _o.Option) : 0);
		return CreateICheckFormationRoleInfoCondition(builder, _o.Type, option_type, optionOffset);
	}
}
