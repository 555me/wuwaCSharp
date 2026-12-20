using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerCameraShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCameraShakeConfig CameraShakeConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCameraShakeConfig.NONE;
			}
			return (TCameraShakeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CameraShakeBp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static ITriggerCameraShake GetRootAsITriggerCameraShake(ByteBuffer _bb)
	{
		return GetRootAsITriggerCameraShake(_bb, default);
	}

	public static ITriggerCameraShake GetRootAsITriggerCameraShake(ByteBuffer _bb, ITriggerCameraShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerCameraShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CameraShakeConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstantCameraShake CameraShakeConfigAsIConstantCameraShake()
	{
		return this.CameraShakeConfig<IConstantCameraShake>().Value;
	}

	public ILinearOverRangeCameraShake CameraShakeConfigAsILinearOverRangeCameraShake()
	{
		return this.CameraShakeConfig<ILinearOverRangeCameraShake>().Value;
	}
}
