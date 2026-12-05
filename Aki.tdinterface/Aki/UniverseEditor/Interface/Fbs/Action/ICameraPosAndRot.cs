using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraPosAndRot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? CameraOffset
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? CameraRotate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraPosAndRot GetRootAsICameraPosAndRot(ByteBuffer _bb)
	{
		return GetRootAsICameraPosAndRot(_bb, default);
	}

	public static ICameraPosAndRot GetRootAsICameraPosAndRot(ByteBuffer _bb, ICameraPosAndRot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraPosAndRot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraPosAndRot> CreateICameraPosAndRot(FlatBufferBuilder builder, Offset<IVectorInfo> CameraOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> CameraRotateOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCameraRotate(builder, CameraRotateOffset);
		AddCameraOffset(builder, CameraOffsetOffset);
		return EndICameraPosAndRot(builder);
	}

	public static void StartICameraPosAndRot(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCameraOffset(FlatBufferBuilder builder, Offset<IVectorInfo> cameraOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraOffsetOffset.Value, 0);
	}

	public static void AddCameraRotate(FlatBufferBuilder builder, Offset<IVectorInfo> cameraRotateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraRotateOffset.Value, 0);
	}

	public static Offset<ICameraPosAndRot> EndICameraPosAndRot(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraPosAndRot>(builder.EndTable());
	}

	public ICameraPosAndRotT UnPack()
	{
		ICameraPosAndRotT cameraPosAndRotT = new ICameraPosAndRotT();
		UnPackTo(cameraPosAndRotT);
		return cameraPosAndRotT;
	}

	public void UnPackTo(ICameraPosAndRotT _o)
	{
		_o.CameraOffset = (CameraOffset.HasValue ? CameraOffset.Value.UnPack() : null);
		_o.CameraRotate = (CameraRotate.HasValue ? CameraRotate.Value.UnPack() : null);
	}

	public static Offset<ICameraPosAndRot> Pack(FlatBufferBuilder builder, ICameraPosAndRotT _o)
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
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> cameraOffsetOffset = ((_o.CameraOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraOffset));
		Offset<IVectorInfo> cameraRotateOffset = ((_o.CameraRotate == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CameraRotate));
		return CreateICameraPosAndRot(builder, cameraOffsetOffset, cameraRotateOffset);
	}
}
