using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVisionDisplayComponent : IFlatbufferObject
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

	public bool IsNeedInView
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsBanOcclusion
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int ViewEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsBornInTargetPoint
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IVisionDisplayComponent GetRootAsIVisionDisplayComponent(ByteBuffer _bb)
	{
		return GetRootAsIVisionDisplayComponent(_bb, default);
	}

	public static IVisionDisplayComponent GetRootAsIVisionDisplayComponent(ByteBuffer _bb, IVisionDisplayComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionDisplayComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionDisplayComponent> CreateIVisionDisplayComponent(FlatBufferBuilder builder, bool Disabled = false, bool IsNeedInView = false, bool IsBanOcclusion = false, int ViewEntityId = 0, bool IsBornInTargetPoint = false, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddCondition(builder, ConditionOffset);
		AddViewEntityId(builder, ViewEntityId);
		AddNullMask(builder, NullMask);
		AddIsBornInTargetPoint(builder, IsBornInTargetPoint);
		AddIsBanOcclusion(builder, IsBanOcclusion);
		AddIsNeedInView(builder, IsNeedInView);
		AddDisabled(builder, Disabled);
		return EndIVisionDisplayComponent(builder);
	}

	public static void StartIVisionDisplayComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddIsNeedInView(FlatBufferBuilder builder, bool isNeedInView)
	{
		builder.AddBool(1, isNeedInView, false);
	}

	public static void AddIsBanOcclusion(FlatBufferBuilder builder, bool isBanOcclusion)
	{
		builder.AddBool(2, isBanOcclusion, false);
	}

	public static void AddViewEntityId(FlatBufferBuilder builder, int viewEntityId)
	{
		builder.AddInt(3, viewEntityId, 0);
	}

	public static void AddIsBornInTargetPoint(FlatBufferBuilder builder, bool isBornInTargetPoint)
	{
		builder.AddBool(4, isBornInTargetPoint, false);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, conditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IVisionDisplayComponent> EndIVisionDisplayComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionDisplayComponent>(builder.EndTable());
	}

	public IVisionDisplayComponentT UnPack()
	{
		IVisionDisplayComponentT visionDisplayComponentT = new IVisionDisplayComponentT();
		UnPackTo(visionDisplayComponentT);
		return visionDisplayComponentT;
	}

	public void UnPackTo(IVisionDisplayComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.IsNeedInView = IsNeedInView;
		_o.IsBanOcclusion = IsBanOcclusion;
		_o.ViewEntityId = ViewEntityId;
		_o.IsBornInTargetPoint = IsBornInTargetPoint;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IVisionDisplayComponent> Pack(FlatBufferBuilder builder, IVisionDisplayComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIVisionDisplayComponent(builder, _o.Disabled, _o.IsNeedInView, _o.IsBanOcclusion, _o.ViewEntityId, _o.IsBornInTargetPoint, conditionOffset, _o.NullMask);
	}
}
