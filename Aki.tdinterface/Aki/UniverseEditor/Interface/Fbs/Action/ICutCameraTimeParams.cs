using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICutCameraTimeParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float CutStayTime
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

	public static ICutCameraTimeParams GetRootAsICutCameraTimeParams(ByteBuffer _bb)
	{
		return GetRootAsICutCameraTimeParams(_bb, default);
	}

	public static ICutCameraTimeParams GetRootAsICutCameraTimeParams(ByteBuffer _bb, ICutCameraTimeParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICutCameraTimeParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICutCameraTimeParams> CreateICutCameraTimeParams(FlatBufferBuilder builder, float CutStayTime = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddCutStayTime(builder, CutStayTime);
		return EndICutCameraTimeParams(builder);
	}

	public static void StartICutCameraTimeParams(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddCutStayTime(FlatBufferBuilder builder, float cutStayTime)
	{
		builder.AddFloat(0, cutStayTime, 0.0);
	}

	public static Offset<ICutCameraTimeParams> EndICutCameraTimeParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICutCameraTimeParams>(builder.EndTable());
	}

	public ICutCameraTimeParamsT UnPack()
	{
		ICutCameraTimeParamsT cutCameraTimeParamsT = new ICutCameraTimeParamsT();
		UnPackTo(cutCameraTimeParamsT);
		return cutCameraTimeParamsT;
	}

	public void UnPackTo(ICutCameraTimeParamsT _o)
	{
		_o.CutStayTime = CutStayTime;
	}

	public static Offset<ICutCameraTimeParams> Pack(FlatBufferBuilder builder, ICutCameraTimeParamsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICutCameraTimeParams(builder, _o.CutStayTime);
	}
}
