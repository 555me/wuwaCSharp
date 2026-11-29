using System;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetCameraShakeBpBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCameraShakeBpArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ITriggerCameraShake> CreateITriggerCameraShake(FlatBufferBuilder builder, TCameraShakeConfig CameraShakeConfig_type = TCameraShakeConfig.NONE, int CameraShakeConfigOffset = 0, StringOffset CameraShakeBpOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCameraShakeBp(builder, CameraShakeBpOffset);
		AddCameraShakeConfig(builder, CameraShakeConfigOffset);
		AddCameraShakeConfigType(builder, CameraShakeConfig_type);
		return EndITriggerCameraShake(builder);
	}

	public static void StartITriggerCameraShake(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCameraShakeConfigType(FlatBufferBuilder builder, TCameraShakeConfig cameraShakeConfigType)
	{
		builder.AddByte(0, (byte)cameraShakeConfigType, (byte)0);
	}

	public static void AddCameraShakeConfig(FlatBufferBuilder builder, int cameraShakeConfigOffset)
	{
		builder.AddOffset(1, cameraShakeConfigOffset, 0);
	}

	public static void AddCameraShakeBp(FlatBufferBuilder builder, StringOffset cameraShakeBpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cameraShakeBpOffset.Value, 0);
	}

	public static Offset<ITriggerCameraShake> EndITriggerCameraShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerCameraShake>(builder.EndTable());
	}

	public ITriggerCameraShakeT UnPack()
	{
		ITriggerCameraShakeT triggerCameraShakeT = new ITriggerCameraShakeT();
		UnPackTo(triggerCameraShakeT);
		return triggerCameraShakeT;
	}

	public void UnPackTo(ITriggerCameraShakeT _o)
	{
		_o.CameraShakeConfig = new TCameraShakeConfigUnion();
		_o.CameraShakeConfig.Type = CameraShakeConfigType;
		switch (CameraShakeConfigType)
		{
		case TCameraShakeConfig.IConstantCameraShake:
			_o.CameraShakeConfig.Value = (this.CameraShakeConfig<IConstantCameraShake>().HasValue ? this.CameraShakeConfig<IConstantCameraShake>().Value.UnPack() : null);
			break;
		case TCameraShakeConfig.ILinearOverRangeCameraShake:
			_o.CameraShakeConfig.Value = (this.CameraShakeConfig<ILinearOverRangeCameraShake>().HasValue ? this.CameraShakeConfig<ILinearOverRangeCameraShake>().Value.UnPack() : null);
			break;
		}
		_o.CameraShakeBp = CameraShakeBp;
	}

	public static Offset<ITriggerCameraShake> Pack(FlatBufferBuilder builder, ITriggerCameraShakeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCameraShakeConfig cameraShakeConfig_type = ((_o.CameraShakeConfig != null) ? _o.CameraShakeConfig.Type : TCameraShakeConfig.NONE);
		int cameraShakeConfigOffset = ((_o.CameraShakeConfig != null) ? TCameraShakeConfigUnion.Pack(builder, _o.CameraShakeConfig) : 0);
		StringOffset cameraShakeBpOffset = ((_o.CameraShakeBp == null) ? default(StringOffset) : builder.CreateString(_o.CameraShakeBp));
		return CreateITriggerCameraShake(builder, cameraShakeConfig_type, cameraShakeConfigOffset, cameraShakeBpOffset);
	}
}
