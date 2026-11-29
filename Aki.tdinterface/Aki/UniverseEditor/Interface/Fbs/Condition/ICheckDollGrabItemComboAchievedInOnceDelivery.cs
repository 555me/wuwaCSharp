using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDollGrabItemComboAchievedInOnceDelivery : IFlatbufferObject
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

	public int ShowcaseEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDollGrabItemComboAchievedInOnceDelivery GetRootAsICheckDollGrabItemComboAchievedInOnceDelivery(ByteBuffer _bb)
	{
		return GetRootAsICheckDollGrabItemComboAchievedInOnceDelivery(_bb, default);
	}

	public static ICheckDollGrabItemComboAchievedInOnceDelivery GetRootAsICheckDollGrabItemComboAchievedInOnceDelivery(ByteBuffer _bb, ICheckDollGrabItemComboAchievedInOnceDelivery obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDollGrabItemComboAchievedInOnceDelivery __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDollGrabItemComboAchievedInOnceDelivery> CreateICheckDollGrabItemComboAchievedInOnceDelivery(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ShowcaseEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddShowcaseEntityId(builder, ShowcaseEntityId);
		AddType(builder, Type);
		return EndICheckDollGrabItemComboAchievedInOnceDelivery(builder);
	}

	public static void StartICheckDollGrabItemComboAchievedInOnceDelivery(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowcaseEntityId(FlatBufferBuilder builder, int showcaseEntityId)
	{
		builder.AddInt(1, showcaseEntityId, 0);
	}

	public static Offset<ICheckDollGrabItemComboAchievedInOnceDelivery> EndICheckDollGrabItemComboAchievedInOnceDelivery(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDollGrabItemComboAchievedInOnceDelivery>(builder.EndTable());
	}

	public ICheckDollGrabItemComboAchievedInOnceDeliveryT UnPack()
	{
		ICheckDollGrabItemComboAchievedInOnceDeliveryT checkDollGrabItemComboAchievedInOnceDeliveryT = new ICheckDollGrabItemComboAchievedInOnceDeliveryT();
		UnPackTo(checkDollGrabItemComboAchievedInOnceDeliveryT);
		return checkDollGrabItemComboAchievedInOnceDeliveryT;
	}

	public void UnPackTo(ICheckDollGrabItemComboAchievedInOnceDeliveryT _o)
	{
		_o.Type = Type;
		_o.ShowcaseEntityId = ShowcaseEntityId;
	}

	public static Offset<ICheckDollGrabItemComboAchievedInOnceDelivery> Pack(FlatBufferBuilder builder, ICheckDollGrabItemComboAchievedInOnceDeliveryT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDollGrabItemComboAchievedInOnceDelivery(builder, _o.Type, _o.ShowcaseEntityId);
	}
}
