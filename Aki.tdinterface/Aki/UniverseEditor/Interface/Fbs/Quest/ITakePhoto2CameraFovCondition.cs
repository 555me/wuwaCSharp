using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2CameraFovCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MinFov
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxFov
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2CameraFovCondition GetRootAsITakePhoto2CameraFovCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2CameraFovCondition(_bb, default);
	}

	public static ITakePhoto2CameraFovCondition GetRootAsITakePhoto2CameraFovCondition(ByteBuffer _bb, ITakePhoto2CameraFovCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2CameraFovCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2CameraFovCondition> CreateITakePhoto2CameraFovCondition(FlatBufferBuilder builder, int MinFov = 0, int MaxFov = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxFov(builder, MaxFov);
		AddMinFov(builder, MinFov);
		return EndITakePhoto2CameraFovCondition(builder);
	}

	public static void StartITakePhoto2CameraFovCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMinFov(FlatBufferBuilder builder, int minFov)
	{
		builder.AddInt(0, minFov, 0);
	}

	public static void AddMaxFov(FlatBufferBuilder builder, int maxFov)
	{
		builder.AddInt(1, maxFov, 0);
	}

	public static Offset<ITakePhoto2CameraFovCondition> EndITakePhoto2CameraFovCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2CameraFovCondition>(builder.EndTable());
	}

	public ITakePhoto2CameraFovConditionT UnPack()
	{
		ITakePhoto2CameraFovConditionT takePhoto2CameraFovConditionT = new ITakePhoto2CameraFovConditionT();
		UnPackTo(takePhoto2CameraFovConditionT);
		return takePhoto2CameraFovConditionT;
	}

	public void UnPackTo(ITakePhoto2CameraFovConditionT _o)
	{
		_o.MinFov = MinFov;
		_o.MaxFov = MaxFov;
	}

	public static Offset<ITakePhoto2CameraFovCondition> Pack(FlatBufferBuilder builder, ITakePhoto2CameraFovConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITakePhoto2CameraFovCondition(builder, _o.MinFov, _o.MaxFov);
	}
}
