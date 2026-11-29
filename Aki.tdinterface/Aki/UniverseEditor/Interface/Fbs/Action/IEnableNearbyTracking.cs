using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableNearbyTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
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

	public TControlTrackingType ControlTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TControlTrackingType.NONE;
			}
			return (TControlTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableNearbyTracking GetRootAsIEnableNearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsIEnableNearbyTracking(_bb, default);
	}

	public static IEnableNearbyTracking GetRootAsIEnableNearbyTracking(ByteBuffer _bb, IEnableNearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableNearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IControlTrackingOther ControlTypeAsIControlTrackingOther()
	{
		return this.ControlType<IControlTrackingOther>().Value;
	}

	public IControlTrackingSelf ControlTypeAsIControlTrackingSelf()
	{
		return this.ControlType<IControlTrackingSelf>().Value;
	}

	public static Offset<IEnableNearbyTracking> CreateIEnableNearbyTracking(FlatBufferBuilder builder, bool IsEnable = false, TControlTrackingType ControlType_type = TControlTrackingType.NONE, int ControlTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddControlType(builder, ControlTypeOffset);
		AddControlTypeType(builder, ControlType_type);
		AddIsEnable(builder, IsEnable);
		return EndIEnableNearbyTracking(builder);
	}

	public static void StartIEnableNearbyTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(0, isEnable, false);
	}

	public static void AddControlTypeType(FlatBufferBuilder builder, TControlTrackingType controlTypeType)
	{
		builder.AddByte(1, (byte)controlTypeType, (byte)0);
	}

	public static void AddControlType(FlatBufferBuilder builder, int controlTypeOffset)
	{
		builder.AddOffset(2, controlTypeOffset, 0);
	}

	public static Offset<IEnableNearbyTracking> EndIEnableNearbyTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableNearbyTracking>(builder.EndTable());
	}

	public IEnableNearbyTrackingT UnPack()
	{
		IEnableNearbyTrackingT enableNearbyTrackingT = new IEnableNearbyTrackingT();
		UnPackTo(enableNearbyTrackingT);
		return enableNearbyTrackingT;
	}

	public void UnPackTo(IEnableNearbyTrackingT _o)
	{
		_o.IsEnable = IsEnable;
		_o.ControlType = new TControlTrackingTypeUnion();
		_o.ControlType.Type = ControlTypeType;
		switch (ControlTypeType)
		{
		case TControlTrackingType.IControlTrackingOther:
			_o.ControlType.Value = (this.ControlType<IControlTrackingOther>().HasValue ? this.ControlType<IControlTrackingOther>().Value.UnPack() : null);
			break;
		case TControlTrackingType.IControlTrackingSelf:
			_o.ControlType.Value = (this.ControlType<IControlTrackingSelf>().HasValue ? this.ControlType<IControlTrackingSelf>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEnableNearbyTracking> Pack(FlatBufferBuilder builder, IEnableNearbyTrackingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TControlTrackingType controlType_type = ((_o.ControlType != null) ? _o.ControlType.Type : TControlTrackingType.NONE);
		int controlTypeOffset = ((_o.ControlType != null) ? TControlTrackingTypeUnion.Pack(builder, _o.ControlType) : 0);
		return CreateIEnableNearbyTracking(builder, _o.IsEnable, controlType_type, controlTypeOffset);
	}
}
