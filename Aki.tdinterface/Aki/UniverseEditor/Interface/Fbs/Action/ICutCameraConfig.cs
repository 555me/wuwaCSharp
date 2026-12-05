using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICutCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ICameraParams? CameraParams
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPlayFlow? CutFlow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICutCameraTimeParams? CutTimeParams
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICutCameraTimeParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICutCameraConfig GetRootAsICutCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsICutCameraConfig(_bb, default);
	}

	public static ICutCameraConfig GetRootAsICutCameraConfig(ByteBuffer _bb, ICutCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICutCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICutCameraConfig> CreateICutCameraConfig(FlatBufferBuilder builder, Offset<ICameraParams> CameraParamsOffset = default(Offset<ICameraParams>), Offset<IPlayFlow> CutFlowOffset = default(Offset<IPlayFlow>), Offset<ICutCameraTimeParams> CutTimeParamsOffset = default(Offset<ICutCameraTimeParams>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCutTimeParams(builder, CutTimeParamsOffset);
		AddCutFlow(builder, CutFlowOffset);
		AddCameraParams(builder, CameraParamsOffset);
		return EndICutCameraConfig(builder);
	}

	public static void StartICutCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCameraParams(FlatBufferBuilder builder, Offset<ICameraParams> cameraParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraParamsOffset.Value, 0);
	}

	public static void AddCutFlow(FlatBufferBuilder builder, Offset<IPlayFlow> cutFlowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cutFlowOffset.Value, 0);
	}

	public static void AddCutTimeParams(FlatBufferBuilder builder, Offset<ICutCameraTimeParams> cutTimeParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cutTimeParamsOffset.Value, 0);
	}

	public static Offset<ICutCameraConfig> EndICutCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICutCameraConfig>(builder.EndTable());
	}

	public ICutCameraConfigT UnPack()
	{
		ICutCameraConfigT cutCameraConfigT = new ICutCameraConfigT();
		UnPackTo(cutCameraConfigT);
		return cutCameraConfigT;
	}

	public void UnPackTo(ICutCameraConfigT _o)
	{
		_o.CameraParams = (CameraParams.HasValue ? CameraParams.Value.UnPack() : null);
		_o.CutFlow = (CutFlow.HasValue ? CutFlow.Value.UnPack() : null);
		_o.CutTimeParams = (CutTimeParams.HasValue ? CutTimeParams.Value.UnPack() : null);
	}

	public static Offset<ICutCameraConfig> Pack(FlatBufferBuilder builder, ICutCameraConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICameraParams> cameraParamsOffset = ((_o.CameraParams == null) ? default(Offset<ICameraParams>) : ICameraParams.Pack(builder, _o.CameraParams));
		Offset<IPlayFlow> cutFlowOffset = ((_o.CutFlow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.CutFlow));
		Offset<ICutCameraTimeParams> cutTimeParamsOffset = ((_o.CutTimeParams == null) ? default(Offset<ICutCameraTimeParams>) : ICutCameraTimeParams.Pack(builder, _o.CutTimeParams));
		return CreateICutCameraConfig(builder, cameraParamsOffset, cutFlowOffset, cutTimeParamsOffset);
	}
}
