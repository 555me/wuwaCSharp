using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraLockConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICameraLockTargetPosition? LockTarget
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraLockTargetPosition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraLockParams? CameraParams
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraLockParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraLockConfig GetRootAsICameraLockConfig(ByteBuffer _bb)
	{
		return GetRootAsICameraLockConfig(_bb, default);
	}

	public static ICameraLockConfig GetRootAsICameraLockConfig(ByteBuffer _bb, ICameraLockConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraLockConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraLockConfig> CreateICameraLockConfig(FlatBufferBuilder builder, Offset<ICameraLockTargetPosition> LockTargetOffset = default(Offset<ICameraLockTargetPosition>), Offset<ICameraLockParams> CameraParamsOffset = default(Offset<ICameraLockParams>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCameraParams(builder, CameraParamsOffset);
		AddLockTarget(builder, LockTargetOffset);
		return EndICameraLockConfig(builder);
	}

	public static void StartICameraLockConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLockTarget(FlatBufferBuilder builder, Offset<ICameraLockTargetPosition> lockTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, lockTargetOffset.Value, 0);
	}

	public static void AddCameraParams(FlatBufferBuilder builder, Offset<ICameraLockParams> cameraParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraParamsOffset.Value, 0);
	}

	public static Offset<ICameraLockConfig> EndICameraLockConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraLockConfig>(builder.EndTable());
	}

	public ICameraLockConfigT UnPack()
	{
		ICameraLockConfigT cameraLockConfigT = new ICameraLockConfigT();
		UnPackTo(cameraLockConfigT);
		return cameraLockConfigT;
	}

	public void UnPackTo(ICameraLockConfigT _o)
	{
		_o.LockTarget = (LockTarget.HasValue ? LockTarget.Value.UnPack() : null);
		_o.CameraParams = (CameraParams.HasValue ? CameraParams.Value.UnPack() : null);
	}

	public static Offset<ICameraLockConfig> Pack(FlatBufferBuilder builder, ICameraLockConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICameraLockTargetPosition> lockTargetOffset = ((_o.LockTarget == null) ? default(Offset<ICameraLockTargetPosition>) : ICameraLockTargetPosition.Pack(builder, _o.LockTarget));
		Offset<ICameraLockParams> cameraParamsOffset = ((_o.CameraParams == null) ? default(Offset<ICameraLockParams>) : ICameraLockParams.Pack(builder, _o.CameraParams));
		return CreateICameraLockConfig(builder, lockTargetOffset, cameraParamsOffset);
	}
}
