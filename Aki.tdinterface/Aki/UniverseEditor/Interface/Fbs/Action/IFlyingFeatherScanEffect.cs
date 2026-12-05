using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlyingFeatherScanEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecificScanType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecificScanType.None;
			}
			return (ESpecificScanType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TriggerPosEntityId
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

	public static IFlyingFeatherScanEffect GetRootAsIFlyingFeatherScanEffect(ByteBuffer _bb)
	{
		return GetRootAsIFlyingFeatherScanEffect(_bb, default);
	}

	public static IFlyingFeatherScanEffect GetRootAsIFlyingFeatherScanEffect(ByteBuffer _bb, IFlyingFeatherScanEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlyingFeatherScanEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlyingFeatherScanEffect> CreateIFlyingFeatherScanEffect(FlatBufferBuilder builder, ESpecificScanType Type = ESpecificScanType.None, int TriggerPosEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTriggerPosEntityId(builder, TriggerPosEntityId);
		AddType(builder, Type);
		return EndIFlyingFeatherScanEffect(builder);
	}

	public static void StartIFlyingFeatherScanEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESpecificScanType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTriggerPosEntityId(FlatBufferBuilder builder, int triggerPosEntityId)
	{
		builder.AddInt(1, triggerPosEntityId, 0);
	}

	public static Offset<IFlyingFeatherScanEffect> EndIFlyingFeatherScanEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlyingFeatherScanEffect>(builder.EndTable());
	}

	public IFlyingFeatherScanEffectT UnPack()
	{
		IFlyingFeatherScanEffectT flyingFeatherScanEffectT = new IFlyingFeatherScanEffectT();
		UnPackTo(flyingFeatherScanEffectT);
		return flyingFeatherScanEffectT;
	}

	public void UnPackTo(IFlyingFeatherScanEffectT _o)
	{
		_o.Type = Type;
		_o.TriggerPosEntityId = TriggerPosEntityId;
	}

	public static Offset<IFlyingFeatherScanEffect> Pack(FlatBufferBuilder builder, IFlyingFeatherScanEffectT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlyingFeatherScanEffect(builder, _o.Type, _o.TriggerPosEntityId);
	}
}
