using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcUiInteractOnDollGrabDelivery : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcUiInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return (ENpcUiInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IOnDollGrabDeliveryPerform? OnFirstAchievementPerform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IOnDollGrabDeliveryPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOnDollGrabDeliveryPerform? OnSubsequentAchievementPerform
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IOnDollGrabDeliveryPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOnDollGrabDeliveryPerform? OnNeverAchievementPerform
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IOnDollGrabDeliveryPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IOnDollGrabDeliveryPerform? OnAlreadyAchievementPerform
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IOnDollGrabDeliveryPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcUiInteractOnDollGrabDelivery GetRootAsINpcUiInteractOnDollGrabDelivery(ByteBuffer _bb)
	{
		return GetRootAsINpcUiInteractOnDollGrabDelivery(_bb, default);
	}

	public static INpcUiInteractOnDollGrabDelivery GetRootAsINpcUiInteractOnDollGrabDelivery(ByteBuffer _bb, INpcUiInteractOnDollGrabDelivery obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcUiInteractOnDollGrabDelivery __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcUiInteractOnDollGrabDelivery> CreateINpcUiInteractOnDollGrabDelivery(FlatBufferBuilder builder, ENpcUiInteractType Type = ENpcUiInteractType.HandInItem, Offset<IOnDollGrabDeliveryPerform> OnFirstAchievementPerformOffset = default(Offset<IOnDollGrabDeliveryPerform>), Offset<IOnDollGrabDeliveryPerform> OnSubsequentAchievementPerformOffset = default(Offset<IOnDollGrabDeliveryPerform>), Offset<IOnDollGrabDeliveryPerform> OnNeverAchievementPerformOffset = default(Offset<IOnDollGrabDeliveryPerform>), Offset<IOnDollGrabDeliveryPerform> OnAlreadyAchievementPerformOffset = default(Offset<IOnDollGrabDeliveryPerform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOnAlreadyAchievementPerform(builder, OnAlreadyAchievementPerformOffset);
		AddOnNeverAchievementPerform(builder, OnNeverAchievementPerformOffset);
		AddOnSubsequentAchievementPerform(builder, OnSubsequentAchievementPerformOffset);
		AddOnFirstAchievementPerform(builder, OnFirstAchievementPerformOffset);
		AddType(builder, Type);
		return EndINpcUiInteractOnDollGrabDelivery(builder);
	}

	public static void StartINpcUiInteractOnDollGrabDelivery(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcUiInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOnFirstAchievementPerform(FlatBufferBuilder builder, Offset<IOnDollGrabDeliveryPerform> onFirstAchievementPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, onFirstAchievementPerformOffset.Value, 0);
	}

	public static void AddOnSubsequentAchievementPerform(FlatBufferBuilder builder, Offset<IOnDollGrabDeliveryPerform> onSubsequentAchievementPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, onSubsequentAchievementPerformOffset.Value, 0);
	}

	public static void AddOnNeverAchievementPerform(FlatBufferBuilder builder, Offset<IOnDollGrabDeliveryPerform> onNeverAchievementPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, onNeverAchievementPerformOffset.Value, 0);
	}

	public static void AddOnAlreadyAchievementPerform(FlatBufferBuilder builder, Offset<IOnDollGrabDeliveryPerform> onAlreadyAchievementPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, onAlreadyAchievementPerformOffset.Value, 0);
	}

	public static Offset<INpcUiInteractOnDollGrabDelivery> EndINpcUiInteractOnDollGrabDelivery(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcUiInteractOnDollGrabDelivery>(builder.EndTable());
	}

	public INpcUiInteractOnDollGrabDeliveryT UnPack()
	{
		INpcUiInteractOnDollGrabDeliveryT npcUiInteractOnDollGrabDeliveryT = new INpcUiInteractOnDollGrabDeliveryT();
		UnPackTo(npcUiInteractOnDollGrabDeliveryT);
		return npcUiInteractOnDollGrabDeliveryT;
	}

	public void UnPackTo(INpcUiInteractOnDollGrabDeliveryT _o)
	{
		_o.Type = Type;
		_o.OnFirstAchievementPerform = (OnFirstAchievementPerform.HasValue ? OnFirstAchievementPerform.Value.UnPack() : null);
		_o.OnSubsequentAchievementPerform = (OnSubsequentAchievementPerform.HasValue ? OnSubsequentAchievementPerform.Value.UnPack() : null);
		_o.OnNeverAchievementPerform = (OnNeverAchievementPerform.HasValue ? OnNeverAchievementPerform.Value.UnPack() : null);
		_o.OnAlreadyAchievementPerform = (OnAlreadyAchievementPerform.HasValue ? OnAlreadyAchievementPerform.Value.UnPack() : null);
	}

	public static Offset<INpcUiInteractOnDollGrabDelivery> Pack(FlatBufferBuilder builder, INpcUiInteractOnDollGrabDeliveryT _o)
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
		Offset<IOnDollGrabDeliveryPerform> onFirstAchievementPerformOffset = ((_o.OnFirstAchievementPerform == null) ? default(Offset<IOnDollGrabDeliveryPerform>) : IOnDollGrabDeliveryPerform.Pack(builder, _o.OnFirstAchievementPerform));
		Offset<IOnDollGrabDeliveryPerform> onSubsequentAchievementPerformOffset = ((_o.OnSubsequentAchievementPerform == null) ? default(Offset<IOnDollGrabDeliveryPerform>) : IOnDollGrabDeliveryPerform.Pack(builder, _o.OnSubsequentAchievementPerform));
		Offset<IOnDollGrabDeliveryPerform> onNeverAchievementPerformOffset = ((_o.OnNeverAchievementPerform == null) ? default(Offset<IOnDollGrabDeliveryPerform>) : IOnDollGrabDeliveryPerform.Pack(builder, _o.OnNeverAchievementPerform));
		Offset<IOnDollGrabDeliveryPerform> onAlreadyAchievementPerformOffset = ((_o.OnAlreadyAchievementPerform == null) ? default(Offset<IOnDollGrabDeliveryPerform>) : IOnDollGrabDeliveryPerform.Pack(builder, _o.OnAlreadyAchievementPerform));
		return CreateINpcUiInteractOnDollGrabDelivery(builder, _o.Type, onFirstAchievementPerformOffset, onSubsequentAchievementPerformOffset, onNeverAchievementPerformOffset, onAlreadyAchievementPerformOffset);
	}
}
