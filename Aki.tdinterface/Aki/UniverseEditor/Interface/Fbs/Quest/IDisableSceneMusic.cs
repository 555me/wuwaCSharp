using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDisableSceneMusic : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float EndDelayTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IDisableSceneMusic GetRootAsIDisableSceneMusic(ByteBuffer _bb)
	{
		return GetRootAsIDisableSceneMusic(_bb, default);
	}

	public static IDisableSceneMusic GetRootAsIDisableSceneMusic(ByteBuffer _bb, IDisableSceneMusic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableSceneMusic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisableSceneMusic> CreateIDisableSceneMusic(FlatBufferBuilder builder, float EndDelayTime = 0f, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEndDelayTime(builder, EndDelayTime);
		AddNullMask(builder, NullMask);
		return EndIDisableSceneMusic(builder);
	}

	public static void StartIDisableSceneMusic(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEndDelayTime(FlatBufferBuilder builder, float endDelayTime)
	{
		builder.AddFloat(0, endDelayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IDisableSceneMusic> EndIDisableSceneMusic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisableSceneMusic>(builder.EndTable());
	}

	public IDisableSceneMusicT UnPack()
	{
		IDisableSceneMusicT disableSceneMusicT = new IDisableSceneMusicT();
		UnPackTo(disableSceneMusicT);
		return disableSceneMusicT;
	}

	public void UnPackTo(IDisableSceneMusicT _o)
	{
		_o.EndDelayTime = EndDelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IDisableSceneMusic> Pack(FlatBufferBuilder builder, IDisableSceneMusicT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisableSceneMusic(builder, _o.EndDelayTime, _o.NullMask);
	}
}
