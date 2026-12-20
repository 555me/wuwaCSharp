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
}
