using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraGaze : IFlatbufferObject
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

	public int LockPriority
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool GazeInHook
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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

	public static ICameraGaze GetRootAsICameraGaze(ByteBuffer _bb)
	{
		return GetRootAsICameraGaze(_bb, default);
	}

	public static ICameraGaze GetRootAsICameraGaze(ByteBuffer _bb, ICameraGaze obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraGaze __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraGaze> CreateICameraGaze(FlatBufferBuilder builder, float FadeInTime = 0f, float StayTime = 0f, float FadeOutTime = 0f, bool LockCamera = false, int LockPriority = 0, bool GazeInHook = false, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddLockPriority(builder, LockPriority);
		AddFadeOutTime(builder, FadeOutTime);
		AddStayTime(builder, StayTime);
		AddFadeInTime(builder, FadeInTime);
		AddNullMask(builder, NullMask);
		AddGazeInHook(builder, GazeInHook);
		AddLockCamera(builder, LockCamera);
		return EndICameraGaze(builder);
	}

	public static void StartICameraGaze(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddLockPriority(FlatBufferBuilder builder, int lockPriority)
	{
		builder.AddInt(4, lockPriority, 0);
	}

	public static void AddGazeInHook(FlatBufferBuilder builder, bool gazeInHook)
	{
		builder.AddBool(5, gazeInHook, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ICameraGaze> EndICameraGaze(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraGaze>(builder.EndTable());
	}

	public ICameraGazeT UnPack()
	{
		ICameraGazeT cameraGazeT = new ICameraGazeT();
		UnPackTo(cameraGazeT);
		return cameraGazeT;
	}

	public void UnPackTo(ICameraGazeT _o)
	{
		_o.FadeInTime = FadeInTime;
		_o.StayTime = StayTime;
		_o.FadeOutTime = FadeOutTime;
		_o.LockCamera = LockCamera;
		_o.LockPriority = LockPriority;
		_o.GazeInHook = GazeInHook;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraGaze> Pack(FlatBufferBuilder builder, ICameraGazeT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraGaze(builder, _o.FadeInTime, _o.StayTime, _o.FadeOutTime, _o.LockCamera, _o.LockPriority, _o.GazeInHook, _o.NullMask);
	}
}
