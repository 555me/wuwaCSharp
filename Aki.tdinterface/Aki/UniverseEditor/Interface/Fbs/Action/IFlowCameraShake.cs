using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowCameraShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CameraShakeBp
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFlowCameraShake GetRootAsIFlowCameraShake(ByteBuffer _bb)
	{
		return GetRootAsIFlowCameraShake(_bb, default);
	}

	public static IFlowCameraShake GetRootAsIFlowCameraShake(ByteBuffer _bb, IFlowCameraShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowCameraShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCameraShakeBpBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCameraShakeBpArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IFlowCameraShake> CreateIFlowCameraShake(FlatBufferBuilder builder, StringOffset CameraShakeBpOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddCameraShakeBp(builder, CameraShakeBpOffset);
		return EndIFlowCameraShake(builder);
	}

	public static void StartIFlowCameraShake(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddCameraShakeBp(FlatBufferBuilder builder, StringOffset cameraShakeBpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cameraShakeBpOffset.Value, 0);
	}

	public static Offset<IFlowCameraShake> EndIFlowCameraShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowCameraShake>(builder.EndTable());
	}

	public IFlowCameraShakeT UnPack()
	{
		IFlowCameraShakeT flowCameraShakeT = new IFlowCameraShakeT();
		UnPackTo(flowCameraShakeT);
		return flowCameraShakeT;
	}

	public void UnPackTo(IFlowCameraShakeT _o)
	{
		_o.CameraShakeBp = CameraShakeBp;
	}

	public static Offset<IFlowCameraShake> Pack(FlatBufferBuilder builder, IFlowCameraShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cameraShakeBpOffset = ((_o.CameraShakeBp == null) ? default(StringOffset) : builder.CreateString(_o.CameraShakeBp));
		return CreateIFlowCameraShake(builder, cameraShakeBpOffset);
	}
}
