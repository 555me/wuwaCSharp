using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRenjuChess : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Chessboard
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

	public TAdjustPlayerCameraOption CameraConfigType
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IRenjuChess GetRootAsIRenjuChess(ByteBuffer _bb)
	{
		return GetRootAsIRenjuChess(_bb, default);
	}

	public static IRenjuChess GetRootAsIRenjuChess(ByteBuffer _bb, IRenjuChess obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenjuChess __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CameraConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAdjustAxisLockCamera CameraConfigAsIAdjustAxisLockCamera()
	{
		return this.CameraConfig<IAdjustAxisLockCamera>().Value;
	}

	public IAdjustBasicCamera CameraConfigAsIAdjustBasicCamera()
	{
		return this.CameraConfig<IAdjustBasicCamera>().Value;
	}

	public IAdjustDialogCamera CameraConfigAsIAdjustDialogCamera()
	{
		return this.CameraConfig<IAdjustDialogCamera>().Value;
	}

	public IAdjustFirstPersonCamera CameraConfigAsIAdjustFirstPersonCamera()
	{
		return this.CameraConfig<IAdjustFirstPersonCamera>().Value;
	}

	public IAdjustFixedCamera CameraConfigAsIAdjustFixedCamera()
	{
		return this.CameraConfig<IAdjustFixedCamera>().Value;
	}

	public IAdjustFixedLookAtCamera CameraConfigAsIAdjustFixedLookAtCamera()
	{
		return this.CameraConfig<IAdjustFixedLookAtCamera>().Value;
	}

	public IAdjustFixedSurveillanceCamera CameraConfigAsIAdjustFixedSurveillanceCamera()
	{
		return this.CameraConfig<IAdjustFixedSurveillanceCamera>().Value;
	}

	public IAdjustHorizontalCamera CameraConfigAsIAdjustHorizontalCamera()
	{
		return this.CameraConfig<IAdjustHorizontalCamera>().Value;
	}

	public IAdjustZoneFollowCamera CameraConfigAsIAdjustZoneFollowCamera()
	{
		return this.CameraConfig<IAdjustZoneFollowCamera>().Value;
	}

	public static Offset<IRenjuChess> CreateIRenjuChess(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int Chessboard = 0, TAdjustPlayerCameraOption CameraConfig_type = TAdjustPlayerCameraOption.NONE, int CameraConfigOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCameraConfig(builder, CameraConfigOffset);
		AddChessboard(builder, Chessboard);
		AddCameraConfigType(builder, CameraConfig_type);
		AddType(builder, Type);
		return EndIRenjuChess(builder);
	}

	public static void StartIRenjuChess(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChessboard(FlatBufferBuilder builder, int chessboard)
	{
		builder.AddInt(1, chessboard, 0);
	}

	public static void AddCameraConfigType(FlatBufferBuilder builder, TAdjustPlayerCameraOption cameraConfigType)
	{
		builder.AddByte(2, (byte)cameraConfigType, (byte)0);
	}

	public static void AddCameraConfig(FlatBufferBuilder builder, int cameraConfigOffset)
	{
		builder.AddOffset(3, cameraConfigOffset, 0);
	}

	public static Offset<IRenjuChess> EndIRenjuChess(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenjuChess>(builder.EndTable());
	}

	public IRenjuChessT UnPack()
	{
		IRenjuChessT renjuChessT = new IRenjuChessT();
		UnPackTo(renjuChessT);
		return renjuChessT;
	}

	public void UnPackTo(IRenjuChessT _o)
	{
		_o.Type = Type;
		_o.Chessboard = Chessboard;
		_o.CameraConfig = new TAdjustPlayerCameraOptionUnion();
		_o.CameraConfig.Type = CameraConfigType;
		switch (CameraConfigType)
		{
		case TAdjustPlayerCameraOption.IAdjustAxisLockCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustAxisLockCamera>().HasValue ? this.CameraConfig<IAdjustAxisLockCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustBasicCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustBasicCamera>().HasValue ? this.CameraConfig<IAdjustBasicCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustDialogCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustDialogCamera>().HasValue ? this.CameraConfig<IAdjustDialogCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFirstPersonCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustFirstPersonCamera>().HasValue ? this.CameraConfig<IAdjustFirstPersonCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustFixedCamera>().HasValue ? this.CameraConfig<IAdjustFixedCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedLookAtCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustFixedLookAtCamera>().HasValue ? this.CameraConfig<IAdjustFixedLookAtCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustFixedSurveillanceCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustFixedSurveillanceCamera>().HasValue ? this.CameraConfig<IAdjustFixedSurveillanceCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustHorizontalCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustHorizontalCamera>().HasValue ? this.CameraConfig<IAdjustHorizontalCamera>().Value.UnPack() : null);
			break;
		case TAdjustPlayerCameraOption.IAdjustZoneFollowCamera:
			_o.CameraConfig.Value = (this.CameraConfig<IAdjustZoneFollowCamera>().HasValue ? this.CameraConfig<IAdjustZoneFollowCamera>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IRenjuChess> Pack(FlatBufferBuilder builder, IRenjuChessT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAdjustPlayerCameraOption cameraConfig_type = ((_o.CameraConfig != null) ? _o.CameraConfig.Type : TAdjustPlayerCameraOption.NONE);
		int cameraConfigOffset = ((_o.CameraConfig != null) ? TAdjustPlayerCameraOptionUnion.Pack(builder, _o.CameraConfig) : 0);
		return CreateIRenjuChess(builder, _o.Type, _o.Chessboard, cameraConfig_type, cameraConfigOffset);
	}
}
