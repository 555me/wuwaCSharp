using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingAnimation? Animation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingAnimation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingSucceed? Callback
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingSucceed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IItemLockingConfig? ItemLockingConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IItemLockingConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICategoryMatchingConfig GetRootAsICategoryMatchingConfig(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingConfig(_bb, default);
	}

	public static ICategoryMatchingConfig GetRootAsICategoryMatchingConfig(ByteBuffer _bb, ICategoryMatchingConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICategoryMatchingConfig> CreateICategoryMatchingConfig(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> ConditionOffset = default(Offset<ICategoryMatchingCondition>), Offset<ICategoryMatchingAnimation> AnimationOffset = default(Offset<ICategoryMatchingAnimation>), Offset<ICategoryMatchingSucceed> CallbackOffset = default(Offset<ICategoryMatchingSucceed>), Offset<IItemLockingConfig> ItemLockingConfigOffset = default(Offset<IItemLockingConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddItemLockingConfig(builder, ItemLockingConfigOffset);
		AddCallback(builder, CallbackOffset);
		AddAnimation(builder, AnimationOffset);
		AddCondition(builder, ConditionOffset);
		return EndICategoryMatchingConfig(builder);
	}

	public static void StartICategoryMatchingConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddAnimation(FlatBufferBuilder builder, Offset<ICategoryMatchingAnimation> animationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, animationOffset.Value, 0);
	}

	public static void AddCallback(FlatBufferBuilder builder, Offset<ICategoryMatchingSucceed> callbackOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, callbackOffset.Value, 0);
	}

	public static void AddItemLockingConfig(FlatBufferBuilder builder, Offset<IItemLockingConfig> itemLockingConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, itemLockingConfigOffset.Value, 0);
	}

	public static Offset<ICategoryMatchingConfig> EndICategoryMatchingConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingConfig>(builder.EndTable());
	}

	public ICategoryMatchingConfigT UnPack()
	{
		ICategoryMatchingConfigT categoryMatchingConfigT = new ICategoryMatchingConfigT();
		UnPackTo(categoryMatchingConfigT);
		return categoryMatchingConfigT;
	}

	public void UnPackTo(ICategoryMatchingConfigT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Animation = (Animation.HasValue ? Animation.Value.UnPack() : null);
		_o.Callback = (Callback.HasValue ? Callback.Value.UnPack() : null);
		_o.ItemLockingConfig = (ItemLockingConfig.HasValue ? ItemLockingConfig.Value.UnPack() : null);
	}

	public static Offset<ICategoryMatchingConfig> Pack(FlatBufferBuilder builder, ICategoryMatchingConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICategoryMatchingCondition> conditionOffset = ((_o.Condition == null) ? default(Offset<ICategoryMatchingCondition>) : ICategoryMatchingCondition.Pack(builder, _o.Condition));
		Offset<ICategoryMatchingAnimation> animationOffset = ((_o.Animation == null) ? default(Offset<ICategoryMatchingAnimation>) : ICategoryMatchingAnimation.Pack(builder, _o.Animation));
		Offset<ICategoryMatchingSucceed> callbackOffset = ((_o.Callback == null) ? default(Offset<ICategoryMatchingSucceed>) : ICategoryMatchingSucceed.Pack(builder, _o.Callback));
		Offset<IItemLockingConfig> itemLockingConfigOffset = ((_o.ItemLockingConfig == null) ? default(Offset<IItemLockingConfig>) : IItemLockingConfig.Pack(builder, _o.ItemLockingConfig));
		return CreateICategoryMatchingConfig(builder, conditionOffset, animationOffset, callbackOffset, itemLockingConfigOffset);
	}
}
