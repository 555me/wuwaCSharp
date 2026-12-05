using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenQuickHackCameraFovConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DefaultValue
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

	public int Min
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

	public int Max
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IOpenQuickHackCameraFovConfig GetRootAsIOpenQuickHackCameraFovConfig(ByteBuffer _bb)
	{
		return GetRootAsIOpenQuickHackCameraFovConfig(_bb, default);
	}

	public static IOpenQuickHackCameraFovConfig GetRootAsIOpenQuickHackCameraFovConfig(ByteBuffer _bb, IOpenQuickHackCameraFovConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenQuickHackCameraFovConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenQuickHackCameraFovConfig> CreateIOpenQuickHackCameraFovConfig(FlatBufferBuilder builder, int DefaultValue = 0, int Min = 0, int Max = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMax(builder, Max);
		AddMin(builder, Min);
		AddDefaultValue(builder, DefaultValue);
		return EndIOpenQuickHackCameraFovConfig(builder);
	}

	public static void StartIOpenQuickHackCameraFovConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDefaultValue(FlatBufferBuilder builder, int defaultValue)
	{
		builder.AddInt(0, defaultValue, 0);
	}

	public static void AddMin(FlatBufferBuilder builder, int min)
	{
		builder.AddInt(1, min, 0);
	}

	public static void AddMax(FlatBufferBuilder builder, int max)
	{
		builder.AddInt(2, max, 0);
	}

	public static Offset<IOpenQuickHackCameraFovConfig> EndIOpenQuickHackCameraFovConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenQuickHackCameraFovConfig>(builder.EndTable());
	}

	public IOpenQuickHackCameraFovConfigT UnPack()
	{
		IOpenQuickHackCameraFovConfigT openQuickHackCameraFovConfigT = new IOpenQuickHackCameraFovConfigT();
		UnPackTo(openQuickHackCameraFovConfigT);
		return openQuickHackCameraFovConfigT;
	}

	public void UnPackTo(IOpenQuickHackCameraFovConfigT _o)
	{
		_o.DefaultValue = DefaultValue;
		_o.Min = Min;
		_o.Max = Max;
	}

	public static Offset<IOpenQuickHackCameraFovConfig> Pack(FlatBufferBuilder builder, IOpenQuickHackCameraFovConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenQuickHackCameraFovConfig(builder, _o.DefaultValue, _o.Min, _o.Max);
	}
}
