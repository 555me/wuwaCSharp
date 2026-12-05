using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISnapAngleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Angle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISnapAngleConfig GetRootAsISnapAngleConfig(ByteBuffer _bb)
	{
		return GetRootAsISnapAngleConfig(_bb, default);
	}

	public static ISnapAngleConfig GetRootAsISnapAngleConfig(ByteBuffer _bb, ISnapAngleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISnapAngleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISnapAngleConfig> CreateISnapAngleConfig(FlatBufferBuilder builder, float Angle = 0f, float Range = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRange(builder, Range);
		AddAngle(builder, Angle);
		return EndISnapAngleConfig(builder);
	}

	public static void StartISnapAngleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(0, angle, 0.0);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(1, range, 0.0);
	}

	public static Offset<ISnapAngleConfig> EndISnapAngleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISnapAngleConfig>(builder.EndTable());
	}

	public ISnapAngleConfigT UnPack()
	{
		ISnapAngleConfigT snapAngleConfigT = new ISnapAngleConfigT();
		UnPackTo(snapAngleConfigT);
		return snapAngleConfigT;
	}

	public void UnPackTo(ISnapAngleConfigT _o)
	{
		_o.Angle = Angle;
		_o.Range = Range;
	}

	public static Offset<ISnapAngleConfig> Pack(FlatBufferBuilder builder, ISnapAngleConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISnapAngleConfig(builder, _o.Angle, _o.Range);
	}
}
