using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalkCameraMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTalkCameraMotionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTalkCameraMotionType.Preset;
			}
			return (EShowTalkCameraMotionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IShowTalkCameraMotion GetRootAsIShowTalkCameraMotion(ByteBuffer _bb)
	{
		return GetRootAsIShowTalkCameraMotion(_bb, default);
	}

	public static IShowTalkCameraMotion GetRootAsIShowTalkCameraMotion(ByteBuffer _bb, IShowTalkCameraMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalkCameraMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IShowTalkCameraMotion> CreateIShowTalkCameraMotion(FlatBufferBuilder builder, EShowTalkCameraMotionType Type = EShowTalkCameraMotionType.Preset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIShowTalkCameraMotion(builder);
	}

	public static void StartIShowTalkCameraMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowTalkCameraMotionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IShowTalkCameraMotion> EndIShowTalkCameraMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalkCameraMotion>(builder.EndTable());
	}

	public IShowTalkCameraMotionT UnPack()
	{
		IShowTalkCameraMotionT showTalkCameraMotionT = new IShowTalkCameraMotionT();
		UnPackTo(showTalkCameraMotionT);
		return showTalkCameraMotionT;
	}

	public void UnPackTo(IShowTalkCameraMotionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IShowTalkCameraMotion> Pack(FlatBufferBuilder builder, IShowTalkCameraMotionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIShowTalkCameraMotion(builder, _o.Type);
	}
}
