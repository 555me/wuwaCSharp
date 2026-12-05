using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGazePerformance : IFlatbufferObject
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

	public float StayTime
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

	public bool LockCamera
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGazePerformance GetRootAsIGazePerformance(ByteBuffer _bb)
	{
		return GetRootAsIGazePerformance(_bb, default);
	}

	public static IGazePerformance GetRootAsIGazePerformance(ByteBuffer _bb, IGazePerformance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGazePerformance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGazePerformance> CreateIGazePerformance(FlatBufferBuilder builder, float FadeInTime = 0f, float StayTime = 0f, float FadeOutTime = 0f, bool LockCamera = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFadeOutTime(builder, FadeOutTime);
		AddStayTime(builder, StayTime);
		AddFadeInTime(builder, FadeInTime);
		AddNullMask(builder, NullMask);
		AddLockCamera(builder, LockCamera);
		return EndIGazePerformance(builder);
	}

	public static void StartIGazePerformance(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(0, fadeInTime, 0.0);
	}

	public static void AddStayTime(FlatBufferBuilder builder, float stayTime)
	{
		builder.AddFloat(1, stayTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(2, fadeOutTime, 0.0);
	}

	public static void AddLockCamera(FlatBufferBuilder builder, bool lockCamera)
	{
		builder.AddBool(3, lockCamera, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IGazePerformance> EndIGazePerformance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGazePerformance>(builder.EndTable());
	}

	public IGazePerformanceT UnPack()
	{
		IGazePerformanceT gazePerformanceT = new IGazePerformanceT();
		UnPackTo(gazePerformanceT);
		return gazePerformanceT;
	}

	public void UnPackTo(IGazePerformanceT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.StayTime = StayTime;
		_o.FadeOutTime = FadeOutTime;
		_o.LockCamera = LockCamera;
		_o.NullMask = NullMask;
	}

	public static Offset<IGazePerformance> Pack(FlatBufferBuilder builder, IGazePerformanceT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGazePerformance(builder, _o.FadeInTime, _o.StayTime, _o.FadeOutTime, _o.LockCamera, _o.NullMask);
	}
}
