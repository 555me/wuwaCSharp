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
}
