using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAutomaticDrive : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float StandbyTime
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAutomaticDrive GetRootAsIAutomaticDrive(ByteBuffer _bb)
	{
		return GetRootAsIAutomaticDrive(_bb, default);
	}

	public static IAutomaticDrive GetRootAsIAutomaticDrive(ByteBuffer _bb, IAutomaticDrive obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAutomaticDrive __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAutomaticDrive> CreateIAutomaticDrive(FlatBufferBuilder builder, float StandbyTime = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddStandbyTime(builder, StandbyTime);
		return EndIAutomaticDrive(builder);
	}

	public static void StartIAutomaticDrive(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddStandbyTime(FlatBufferBuilder builder, float standbyTime)
	{
		builder.AddFloat(0, standbyTime, 0.0);
	}

	public static Offset<IAutomaticDrive> EndIAutomaticDrive(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAutomaticDrive>(builder.EndTable());
	}

	public IAutomaticDriveT UnPack()
	{
		IAutomaticDriveT automaticDriveT = new IAutomaticDriveT();
		UnPackTo(automaticDriveT);
		return automaticDriveT;
	}

	public void UnPackTo(IAutomaticDriveT _o)
	{
		_o.StandbyTime = StandbyTime;
	}

	public static Offset<IAutomaticDrive> Pack(FlatBufferBuilder builder, IAutomaticDriveT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAutomaticDrive(builder, _o.StandbyTime);
	}
}
