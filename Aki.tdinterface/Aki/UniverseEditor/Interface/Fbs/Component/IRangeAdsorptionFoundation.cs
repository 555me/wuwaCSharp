using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangeAdsorptionFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundation.CategoryMatching;
			}
			return (EItemFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAdsorptionMatchingAnimation? Animation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAdsorptionMatchingAnimation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingAnimation? CategoryAnimation
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingSucceed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRangeAdsorptionFoundation GetRootAsIRangeAdsorptionFoundation(ByteBuffer _bb)
	{
		return GetRootAsIRangeAdsorptionFoundation(_bb, default);
	}

	public static IRangeAdsorptionFoundation GetRootAsIRangeAdsorptionFoundation(ByteBuffer _bb, IRangeAdsorptionFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeAdsorptionFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRangeAdsorptionFoundation> CreateIRangeAdsorptionFoundation(FlatBufferBuilder builder, EItemFoundation Type = EItemFoundation.CategoryMatching, Offset<ICategoryMatchingCondition> ConditionOffset = default(Offset<ICategoryMatchingCondition>), Offset<IAdsorptionMatchingAnimation> AnimationOffset = default(Offset<IAdsorptionMatchingAnimation>), Offset<ICategoryMatchingAnimation> CategoryAnimationOffset = default(Offset<ICategoryMatchingAnimation>), Offset<ICategoryMatchingSucceed> CallbackOffset = default(Offset<ICategoryMatchingSucceed>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCallback(builder, CallbackOffset);
		AddCategoryAnimation(builder, CategoryAnimationOffset);
		AddAnimation(builder, AnimationOffset);
		AddCondition(builder, ConditionOffset);
		AddType(builder, Type);
		return EndIRangeAdsorptionFoundation(builder);
	}

	public static void StartIRangeAdsorptionFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EItemFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICategoryMatchingCondition> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddAnimation(FlatBufferBuilder builder, Offset<IAdsorptionMatchingAnimation> animationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, animationOffset.Value, 0);
	}

	public static void AddCategoryAnimation(FlatBufferBuilder builder, Offset<ICategoryMatchingAnimation> categoryAnimationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, categoryAnimationOffset.Value, 0);
	}

	public static void AddCallback(FlatBufferBuilder builder, Offset<ICategoryMatchingSucceed> callbackOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, callbackOffset.Value, 0);
	}

	public static Offset<IRangeAdsorptionFoundation> EndIRangeAdsorptionFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeAdsorptionFoundation>(builder.EndTable());
	}

	public IRangeAdsorptionFoundationT UnPack()
	{
		IRangeAdsorptionFoundationT rangeAdsorptionFoundationT = new IRangeAdsorptionFoundationT();
		UnPackTo(rangeAdsorptionFoundationT);
		return rangeAdsorptionFoundationT;
	}

	public void UnPackTo(IRangeAdsorptionFoundationT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Animation = (Animation.HasValue ? Animation.Value.UnPack() : null);
		_o.CategoryAnimation = (CategoryAnimation.HasValue ? CategoryAnimation.Value.UnPack() : null);
		_o.Callback = (Callback.HasValue ? Callback.Value.UnPack() : null);
	}

	public static Offset<IRangeAdsorptionFoundation> Pack(FlatBufferBuilder builder, IRangeAdsorptionFoundationT _o)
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
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICategoryMatchingCondition> conditionOffset = ((_o.Condition == null) ? default(Offset<ICategoryMatchingCondition>) : ICategoryMatchingCondition.Pack(builder, _o.Condition));
		Offset<IAdsorptionMatchingAnimation> animationOffset = ((_o.Animation == null) ? default(Offset<IAdsorptionMatchingAnimation>) : IAdsorptionMatchingAnimation.Pack(builder, _o.Animation));
		Offset<ICategoryMatchingAnimation> categoryAnimationOffset = ((_o.CategoryAnimation == null) ? default(Offset<ICategoryMatchingAnimation>) : ICategoryMatchingAnimation.Pack(builder, _o.CategoryAnimation));
		Offset<ICategoryMatchingSucceed> callbackOffset = ((_o.Callback == null) ? default(Offset<ICategoryMatchingSucceed>) : ICategoryMatchingSucceed.Pack(builder, _o.Callback));
		return CreateIRangeAdsorptionFoundation(builder, _o.Type, conditionOffset, animationOffset, categoryAnimationOffset, callbackOffset);
	}
}
