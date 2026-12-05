using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISplineMoveDriveMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveDriveMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveDriveMode.InputDriven;
			}
			return (ESplineMoveDriveMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineMoveDriveMode GetRootAsISplineMoveDriveMode(ByteBuffer _bb)
	{
		return GetRootAsISplineMoveDriveMode(_bb, default);
	}

	public static ISplineMoveDriveMode GetRootAsISplineMoveDriveMode(ByteBuffer _bb, ISplineMoveDriveMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineMoveDriveMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineMoveDriveMode> CreateISplineMoveDriveMode(FlatBufferBuilder builder, ESplineMoveDriveMode Type = ESplineMoveDriveMode.InputDriven)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISplineMoveDriveMode(builder);
	}

	public static void StartISplineMoveDriveMode(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveDriveMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISplineMoveDriveMode> EndISplineMoveDriveMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineMoveDriveMode>(builder.EndTable());
	}

	public ISplineMoveDriveModeT UnPack()
	{
		ISplineMoveDriveModeT splineMoveDriveModeT = new ISplineMoveDriveModeT();
		UnPackTo(splineMoveDriveModeT);
		return splineMoveDriveModeT;
	}

	public void UnPackTo(ISplineMoveDriveModeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISplineMoveDriveMode> Pack(FlatBufferBuilder builder, ISplineMoveDriveModeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineMoveDriveMode(builder, _o.Type);
	}
}
