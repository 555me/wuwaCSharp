using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeadeyeCameraConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LookAtPointId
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

	public int SubLensTag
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

	public float TransitionTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDeadeyeCameraConfig GetRootAsIDeadeyeCameraConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeadeyeCameraConfig(_bb, default);
	}

	public static IDeadeyeCameraConfig GetRootAsIDeadeyeCameraConfig(ByteBuffer _bb, IDeadeyeCameraConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeadeyeCameraConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeadeyeCameraConfig> CreateIDeadeyeCameraConfig(FlatBufferBuilder builder, int LookAtPointId = 0, int SubLensTag = 0, float TransitionTime = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTransitionTime(builder, TransitionTime);
		AddSubLensTag(builder, SubLensTag);
		AddLookAtPointId(builder, LookAtPointId);
		AddNullMask(builder, NullMask);
		return EndIDeadeyeCameraConfig(builder);
	}

	public static void StartIDeadeyeCameraConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLookAtPointId(FlatBufferBuilder builder, int lookAtPointId)
	{
		builder.AddInt(0, lookAtPointId, 0);
	}

	public static void AddSubLensTag(FlatBufferBuilder builder, int subLensTag)
	{
		builder.AddInt(1, subLensTag, 0);
	}

	public static void AddTransitionTime(FlatBufferBuilder builder, float transitionTime)
	{
		builder.AddFloat(2, transitionTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDeadeyeCameraConfig> EndIDeadeyeCameraConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeadeyeCameraConfig>(builder.EndTable());
	}

	public IDeadeyeCameraConfigT UnPack()
	{
		IDeadeyeCameraConfigT deadeyeCameraConfigT = new IDeadeyeCameraConfigT();
		UnPackTo(deadeyeCameraConfigT);
		return deadeyeCameraConfigT;
	}

	public void UnPackTo(IDeadeyeCameraConfigT _o)
	{
		_o.LookAtPointId = LookAtPointId;
		_o.SubLensTag = SubLensTag;
		_o.TransitionTime = TransitionTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IDeadeyeCameraConfig> Pack(FlatBufferBuilder builder, IDeadeyeCameraConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDeadeyeCameraConfig(builder, _o.LookAtPointId, _o.SubLensTag, _o.TransitionTime, _o.NullMask);
	}
}
