using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFlowTemplateMode? Camera
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISetCameraAnim? CameraAnim
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISetCameraAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraData GetRootAsICameraData(ByteBuffer _bb)
	{
		return GetRootAsICameraData(_bb, default);
	}

	public static ICameraData GetRootAsICameraData(ByteBuffer _bb, ICameraData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraData> CreateICameraData(FlatBufferBuilder builder, Offset<IFlowTemplateMode> CameraOffset = default(Offset<IFlowTemplateMode>), Offset<ISetCameraAnim> CameraAnimOffset = default(Offset<ISetCameraAnim>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCameraAnim(builder, CameraAnimOffset);
		AddCamera(builder, CameraOffset);
		return EndICameraData(builder);
	}

	public static void StartICameraData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCamera(FlatBufferBuilder builder, Offset<IFlowTemplateMode> cameraOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraOffset.Value, 0);
	}

	public static void AddCameraAnim(FlatBufferBuilder builder, Offset<ISetCameraAnim> cameraAnimOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cameraAnimOffset.Value, 0);
	}

	public static Offset<ICameraData> EndICameraData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraData>(builder.EndTable());
	}

	public ICameraDataT UnPack()
	{
		ICameraDataT cameraDataT = new ICameraDataT();
		UnPackTo(cameraDataT);
		return cameraDataT;
	}

	public void UnPackTo(ICameraDataT _o)
	{
		_o.Camera = (Camera.HasValue ? Camera.Value.UnPack() : null);
		_o.CameraAnim = (CameraAnim.HasValue ? CameraAnim.Value.UnPack() : null);
	}

	public static Offset<ICameraData> Pack(FlatBufferBuilder builder, ICameraDataT _o)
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
		Offset<IFlowTemplateMode> cameraOffset = ((_o.Camera == null) ? default(Offset<IFlowTemplateMode>) : IFlowTemplateMode.Pack(builder, _o.Camera));
		Offset<ISetCameraAnim> cameraAnimOffset = ((_o.CameraAnim == null) ? default(Offset<ISetCameraAnim>) : ISetCameraAnim.Pack(builder, _o.CameraAnim));
		return CreateICameraData(builder, cameraOffset, cameraAnimOffset);
	}
}
