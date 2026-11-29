using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustPlayerCamera : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAdjustPlayerCameraOption OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAdjustPlayerCameraOption.NONE;
			}
			return (TAdjustPlayerCameraOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdjustPlayerCamera GetRootAsIAdjustPlayerCamera(ByteBuffer _bb)
	{
		return GetRootAsIAdjustPlayerCamera(_bb, default);
	}

	public static IAdjustPlayerCamera GetRootAsIAdjustPlayerCamera(ByteBuffer _bb, IAdjustPlayerCamera obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustPlayerCamera __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAdjustAxisLockCamera OptionAsIAdjustAxisLockCamera()
	{
		return this.Option<IAdjustAxisLockCamera>().Value;
	}

	public IAdjustBasicCamera OptionAsIAdjustBasicCamera()
	{
		return this.Option<IAdjustBasicCamera>().Value;
	}

	public IAdjustDialogCamera OptionAsIAdjustDialogCamera()
	{
		return this.Option<IAdjustDialogCamera>().Value;
	}

	public IAdjustFirstPersonCamera OptionAsIAdjustFirstPersonCamera()
	{
		return this.Option<IAdjustFirstPersonCamera>().Value;
	}

	public IAdjustFixedCamera OptionAsIAdjustFixedCamera()
	{
		return this.Option<IAdjustFixedCamera>().Value;
	}

	public IAdjustFixedLookAtCamera OptionAsIAdjustFixedLookAtCamera()
	{
		return this.Option<IAdjustFixedLookAtCamera>().Value;
	}

	public IAdjustFixedSurveillanceCamera OptionAsIAdjustFixedSurveillanceCamera()
	{
		return this.Option<IAdjustFixedSurveillanceCamera>().Value;
	}

	public IAdjustHorizontalCamera OptionAsIAdjustHorizontalCamera()
	{
		return this.Option<IAdjustHorizontalCamera>().Value;
	}

	public IAdjustZoneFollowCamera OptionAsIAdjustZoneFollowCamera()
	{
		return this.Option<IAdjustZoneFollowCamera>().Value;
	}

	public static Offset<IAdjustPlayerCamera> CreateIAdjustPlayerCamera(FlatBufferBuilder builder, TAdjustPlayerCameraOption Option_type = TAdjustPlayerCameraOption.NONE, int OptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		return EndIAdjustPlayerCamera(builder);
	}

	public static void StartIAdjustPlayerCamera(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TAdjustPlayerCameraOption optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static Offset<IAdjustPlayerCamera> EndIAdjustPlayerCamera(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustPlayerCamera>(builder.EndTable());
	}

	public IAdjustPlayerCameraT UnPack()
	{
		IAdjustPlayerCameraT adjustPlayerCameraT = new IAdjustPlayerCameraT();
		UnPackTo(adjustPlayerCameraT);
		return adjustPlayerCameraT;
	}

	public void UnPackTo(IAdjustPlayerCameraT _o)
	{
		_o.Option = new TAdjustPlayerCameraOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TAdjustPlayerCameraOption.IAdjustAxisLockCamera:
			_o.Option.Value = (this.Option<IAdjustAxisLockCamera>().HasValue ? this.Option<IAdjustAxisLockCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustBasicCamera:
			_o.Option.Value = (this.Option<IAdjustBasicCamera>().HasValue ? this.Option<IAdjustBasicCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustDialogCamera:
			_o.Option.Value = (this.Option<IAdjustDialogCamera>().HasValue ? this.Option<IAdjustDialogCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFirstPersonCamera:
			_o.Option.Value = (this.Option<IAdjustFirstPersonCamera>().HasValue ? this.Option<IAdjustFirstPersonCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedCamera:
			_o.Option.Value = (this.Option<IAdjustFixedCamera>().HasValue ? this.Option<IAdjustFixedCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedLookAtCamera:
			_o.Option.Value = (this.Option<IAdjustFixedLookAtCamera>().HasValue ? this.Option<IAdjustFixedLookAtCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedSurveillanceCamera:
			_o.Option.Value = (this.Option<IAdjustFixedSurveillanceCamera>().HasValue ? this.Option<IAdjustFixedSurveillanceCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustHorizontalCamera:
			_o.Option.Value = (this.Option<IAdjustHorizontalCamera>().HasValue ? this.Option<IAdjustHorizontalCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustZoneFollowCamera:
			_o.Option.Value = (this.Option<IAdjustZoneFollowCamera>().HasValue ? this.Option<IAdjustZoneFollowCamera>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IAdjustPlayerCamera> Pack(FlatBufferBuilder builder, IAdjustPlayerCameraT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAdjustPlayerCameraOption option_type = ((_o.Option != null) ? _o.Option.Type : TAdjustPlayerCameraOption.NONE);
		int optionOffset = ((_o.Option != null) ? TAdjustPlayerCameraOptionUnion.Pack(builder, _o.Option) : 0);
		return CreateIAdjustPlayerCamera(builder, option_type, optionOffset);
	}
}
