using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerCameraFocus : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TResetPlayerFocusType ResetTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TResetPlayerFocusType.NONE;
			}
			return (TResetPlayerFocusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool CannotInterrupt
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IResetPlayerCameraFocus GetRootAsIResetPlayerCameraFocus(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerCameraFocus(_bb, default);
	}

	public static IResetPlayerCameraFocus GetRootAsIResetPlayerCameraFocus(ByteBuffer _bb, IResetPlayerCameraFocus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerCameraFocus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IResetPlayerFocusToDefaultDirection ResetTypeAsIResetPlayerFocusToDefaultDirection()
	{
		return this.ResetType<IResetPlayerFocusToDefaultDirection>().Value;
	}

	public IResetPlayerFocusToFixedDirection ResetTypeAsIResetPlayerFocusToFixedDirection()
	{
		return this.ResetType<IResetPlayerFocusToFixedDirection>().Value;
	}

	public static Offset<IResetPlayerCameraFocus> CreateIResetPlayerCameraFocus(FlatBufferBuilder builder, TResetPlayerFocusType ResetType_type = TResetPlayerFocusType.NONE, int ResetTypeOffset = 0, float FadeInTime = 0f, bool CannotInterrupt = false, float Duration = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDuration(builder, Duration);
		AddFadeInTime(builder, FadeInTime);
		AddResetType(builder, ResetTypeOffset);
		AddNullMask(builder, NullMask);
		AddCannotInterrupt(builder, CannotInterrupt);
		AddResetTypeType(builder, ResetType_type);
		return EndIResetPlayerCameraFocus(builder);
	}

	public static void StartIResetPlayerCameraFocus(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddResetTypeType(FlatBufferBuilder builder, TResetPlayerFocusType resetTypeType)
	{
		builder.AddByte(0, (byte)resetTypeType, (byte)0);
	}

	public static void AddResetType(FlatBufferBuilder builder, int resetTypeOffset)
	{
		builder.AddOffset(1, resetTypeOffset, 0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(2, fadeInTime, 0.0);
	}

	public static void AddCannotInterrupt(FlatBufferBuilder builder, bool cannotInterrupt)
	{
		builder.AddBool(3, cannotInterrupt, false);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IResetPlayerCameraFocus> EndIResetPlayerCameraFocus(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetPlayerCameraFocus>(builder.EndTable());
	}

	public IResetPlayerCameraFocusT UnPack()
	{
		IResetPlayerCameraFocusT resetPlayerCameraFocusT = new IResetPlayerCameraFocusT();
		UnPackTo(resetPlayerCameraFocusT);
		return resetPlayerCameraFocusT;
	}

	public void UnPackTo(IResetPlayerCameraFocusT _o)
	{
		_o.ResetType = new TResetPlayerFocusTypeUnion();
		_o.ResetType.Type = ResetTypeType;
		switch (ResetTypeType)
		{
		case TResetPlayerFocusType.IResetPlayerFocusToDefaultDirection:
			_o.ResetType.Value = (this.ResetType<IResetPlayerFocusToDefaultDirection>().HasValue ? this.ResetType<IResetPlayerFocusToDefaultDirection>().Value.UnPack() : null);
			break;
		case TResetPlayerFocusType.IResetPlayerFocusToFixedDirection:
			_o.ResetType.Value = (this.ResetType<IResetPlayerFocusToFixedDirection>().HasValue ? this.ResetType<IResetPlayerFocusToFixedDirection>().Value.UnPack() : null);
			break;
		}
		_o.FadeInTime = FadeInTime;
		_o.CannotInterrupt = CannotInterrupt;
		_o.Duration = Duration;
		_o.NullMask = NullMask;
	}

	public static Offset<IResetPlayerCameraFocus> Pack(FlatBufferBuilder builder, IResetPlayerCameraFocusT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TResetPlayerFocusType resetType_type = ((_o.ResetType != null) ? _o.ResetType.Type : TResetPlayerFocusType.NONE);
		int resetTypeOffset = ((_o.ResetType != null) ? TResetPlayerFocusTypeUnion.Pack(builder, _o.ResetType) : 0);
		return CreateIResetPlayerCameraFocus(builder, resetType_type, resetTypeOffset, _o.FadeInTime, _o.CannotInterrupt, _o.Duration, _o.NullMask);
	}
}
