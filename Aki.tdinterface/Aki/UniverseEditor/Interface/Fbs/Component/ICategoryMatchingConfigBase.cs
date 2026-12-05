using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingConfigBase : IFlatbufferObject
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

	public ICategoryMatchingAnimationBase? Animation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingAnimationBase).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingSucceedBase? Callback
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingSucceedBase).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICategoryMatchingConfigBase GetRootAsICategoryMatchingConfigBase(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingConfigBase(_bb, default);
	}

	public static ICategoryMatchingConfigBase GetRootAsICategoryMatchingConfigBase(ByteBuffer _bb, ICategoryMatchingConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICategoryMatchingConfigBase> CreateICategoryMatchingConfigBase(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> ConditionOffset = default(Offset<ICategoryMatchingCondition>), Offset<ICategoryMatchingAnimationBase> AnimationOffset = default(Offset<ICategoryMatchingAnimationBase>), Offset<ICategoryMatchingSucceedBase> CallbackOffset = default(Offset<ICategoryMatchingSucceedBase>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCallback(builder, CallbackOffset);
		AddAnimation(builder, AnimationOffset);
		AddCondition(builder, ConditionOffset);
		return EndICategoryMatchingConfigBase(builder);
	}

	public static void StartICategoryMatchingConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddAnimation(FlatBufferBuilder builder, Offset<ICategoryMatchingAnimationBase> animationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, animationOffset.Value, 0);
	}

	public static void AddCallback(FlatBufferBuilder builder, Offset<ICategoryMatchingSucceedBase> callbackOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, callbackOffset.Value, 0);
	}

	public static Offset<ICategoryMatchingConfigBase> EndICategoryMatchingConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingConfigBase>(builder.EndTable());
	}

	public ICategoryMatchingConfigBaseT UnPack()
	{
		ICategoryMatchingConfigBaseT categoryMatchingConfigBaseT = new ICategoryMatchingConfigBaseT();
		UnPackTo(categoryMatchingConfigBaseT);
		return categoryMatchingConfigBaseT;
	}

	public void UnPackTo(ICategoryMatchingConfigBaseT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Animation = (Animation.HasValue ? Animation.Value.UnPack() : null);
		_o.Callback = (Callback.HasValue ? Callback.Value.UnPack() : null);
	}

	public static Offset<ICategoryMatchingConfigBase> Pack(FlatBufferBuilder builder, ICategoryMatchingConfigBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICategoryMatchingCondition> conditionOffset = ((_o.Condition == null) ? default(Offset<ICategoryMatchingCondition>) : ICategoryMatchingCondition.Pack(builder, _o.Condition));
		Offset<ICategoryMatchingAnimationBase> animationOffset = ((_o.Animation == null) ? default(Offset<ICategoryMatchingAnimationBase>) : ICategoryMatchingAnimationBase.Pack(builder, _o.Animation));
		Offset<ICategoryMatchingSucceedBase> callbackOffset = ((_o.Callback == null) ? default(Offset<ICategoryMatchingSucceedBase>) : ICategoryMatchingSucceedBase.Pack(builder, _o.Callback));
		return CreateICategoryMatchingConfigBase(builder, conditionOffset, animationOffset, callbackOffset);
	}
}
