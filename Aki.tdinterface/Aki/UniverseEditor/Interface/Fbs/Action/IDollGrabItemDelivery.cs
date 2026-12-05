using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDollGrabItemDelivery : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ShowcaseId
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IDollGrabItemDelivery GetRootAsIDollGrabItemDelivery(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabItemDelivery(_bb, default);
	}

	public static IDollGrabItemDelivery GetRootAsIDollGrabItemDelivery(ByteBuffer _bb, IDollGrabItemDelivery obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabItemDelivery __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabItemDelivery> CreateIDollGrabItemDelivery(FlatBufferBuilder builder, int ShowcaseId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddShowcaseId(builder, ShowcaseId);
		return EndIDollGrabItemDelivery(builder);
	}

	public static void StartIDollGrabItemDelivery(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddShowcaseId(FlatBufferBuilder builder, int showcaseId)
	{
		builder.AddInt(0, showcaseId, 0);
	}

	public static Offset<IDollGrabItemDelivery> EndIDollGrabItemDelivery(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabItemDelivery>(builder.EndTable());
	}

	public IDollGrabItemDeliveryT UnPack()
	{
		IDollGrabItemDeliveryT dollGrabItemDeliveryT = new IDollGrabItemDeliveryT();
		UnPackTo(dollGrabItemDeliveryT);
		return dollGrabItemDeliveryT;
	}

	public void UnPackTo(IDollGrabItemDeliveryT _o)
	{
		_o.ShowcaseId = ShowcaseId;
	}

	public static Offset<IDollGrabItemDelivery> Pack(FlatBufferBuilder builder, IDollGrabItemDeliveryT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrabItemDelivery(builder, _o.ShowcaseId);
	}
}
