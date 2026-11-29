using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabShowcaseDollCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IShowcaseFullViewCameraConfig? FullViewCamera
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IShowcaseFullViewCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDollComboCamera? DollCamera
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDollComboCamera).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDollGrabShowcaseDollCameraConfig GetRootAsIDollGrabShowcaseDollCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabShowcaseDollCameraConfig(_bb, default);
	}

	public static IDollGrabShowcaseDollCameraConfig GetRootAsIDollGrabShowcaseDollCameraConfig(ByteBuffer _bb, IDollGrabShowcaseDollCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabShowcaseDollCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrabShowcaseDollCameraConfig> CreateIDollGrabShowcaseDollCameraConfig(FlatBufferBuilder builder, Offset<IShowcaseFullViewCameraConfig> FullViewCameraOffset = default(Offset<IShowcaseFullViewCameraConfig>), Offset<IDollComboCamera> DollCameraOffset = default(Offset<IDollComboCamera>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDollCamera(builder, DollCameraOffset);
		AddFullViewCamera(builder, FullViewCameraOffset);
		return EndIDollGrabShowcaseDollCameraConfig(builder);
	}

	public static void StartIDollGrabShowcaseDollCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFullViewCamera(FlatBufferBuilder builder, Offset<IShowcaseFullViewCameraConfig> fullViewCameraOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, fullViewCameraOffset.Value, 0);
	}

	public static void AddDollCamera(FlatBufferBuilder builder, Offset<IDollComboCamera> dollCameraOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dollCameraOffset.Value, 0);
	}

	public static Offset<IDollGrabShowcaseDollCameraConfig> EndIDollGrabShowcaseDollCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrabShowcaseDollCameraConfig>(builder.EndTable());
	}

	public IDollGrabShowcaseDollCameraConfigT UnPack()
	{
		IDollGrabShowcaseDollCameraConfigT dollGrabShowcaseDollCameraConfigT = new IDollGrabShowcaseDollCameraConfigT();
		UnPackTo(dollGrabShowcaseDollCameraConfigT);
		return dollGrabShowcaseDollCameraConfigT;
	}

	public void UnPackTo(IDollGrabShowcaseDollCameraConfigT _o)
	{
		_o.FullViewCamera = (FullViewCamera.HasValue ? FullViewCamera.Value.UnPack() : null);
		_o.DollCamera = (DollCamera.HasValue ? DollCamera.Value.UnPack() : null);
	}

	public static Offset<IDollGrabShowcaseDollCameraConfig> Pack(FlatBufferBuilder builder, IDollGrabShowcaseDollCameraConfigT _o)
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
		Offset<IShowcaseFullViewCameraConfig> fullViewCameraOffset = ((_o.FullViewCamera == null) ? default(Offset<IShowcaseFullViewCameraConfig>) : IShowcaseFullViewCameraConfig.Pack(builder, _o.FullViewCamera));
		Offset<IDollComboCamera> dollCameraOffset = ((_o.DollCamera == null) ? default(Offset<IDollComboCamera>) : IDollComboCamera.Pack(builder, _o.DollCamera));
		return CreateIDollGrabShowcaseDollCameraConfig(builder, fullViewCameraOffset, dollCameraOffset);
	}
}
