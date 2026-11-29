using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMovingCameraTimeParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeInTime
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

	public float AfterFadeInStayTime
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

	public float FadeOutTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BeforeFadeOutStayTime
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IMovingCameraTimeParams GetRootAsIMovingCameraTimeParams(ByteBuffer _bb)
	{
		return GetRootAsIMovingCameraTimeParams(_bb, default);
	}

	public static IMovingCameraTimeParams GetRootAsIMovingCameraTimeParams(ByteBuffer _bb, IMovingCameraTimeParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovingCameraTimeParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMovingCameraTimeParams> CreateIMovingCameraTimeParams(FlatBufferBuilder builder, float FadeInTime = 0f, float AfterFadeInStayTime = 0f, float FadeOutTime = 0f, float BeforeFadeOutStayTime = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBeforeFadeOutStayTime(builder, BeforeFadeOutStayTime);
		AddFadeOutTime(builder, FadeOutTime);
		AddAfterFadeInStayTime(builder, AfterFadeInStayTime);
		AddFadeInTime(builder, FadeInTime);
		return EndIMovingCameraTimeParams(builder);
	}

	public static void StartIMovingCameraTimeParams(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(0, fadeInTime, 0.0);
	}

	public static void AddAfterFadeInStayTime(FlatBufferBuilder builder, float afterFadeInStayTime)
	{
		builder.AddFloat(1, afterFadeInStayTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(2, fadeOutTime, 0.0);
	}

	public static void AddBeforeFadeOutStayTime(FlatBufferBuilder builder, float beforeFadeOutStayTime)
	{
		builder.AddFloat(3, beforeFadeOutStayTime, 0.0);
	}

	public static Offset<IMovingCameraTimeParams> EndIMovingCameraTimeParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovingCameraTimeParams>(builder.EndTable());
	}

	public IMovingCameraTimeParamsT UnPack()
	{
		IMovingCameraTimeParamsT movingCameraTimeParamsT = new IMovingCameraTimeParamsT();
		UnPackTo(movingCameraTimeParamsT);
		return movingCameraTimeParamsT;
	}

	public void UnPackTo(IMovingCameraTimeParamsT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.AfterFadeInStayTime = AfterFadeInStayTime;
		_o.FadeOutTime = FadeOutTime;
		_o.BeforeFadeOutStayTime = BeforeFadeOutStayTime;
	}

	public static Offset<IMovingCameraTimeParams> Pack(FlatBufferBuilder builder, IMovingCameraTimeParamsT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMovingCameraTimeParams(builder, _o.FadeInTime, _o.AfterFadeInStayTime, _o.FadeOutTime, _o.BeforeFadeOutStayTime);
	}
}
