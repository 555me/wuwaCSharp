using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeadeyeFadeOutConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float TransitionTime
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

	public static IDeadeyeFadeOutConfig GetRootAsIDeadeyeFadeOutConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeadeyeFadeOutConfig(_bb, default);
	}

	public static IDeadeyeFadeOutConfig GetRootAsIDeadeyeFadeOutConfig(ByteBuffer _bb, IDeadeyeFadeOutConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeadeyeFadeOutConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeadeyeFadeOutConfig> CreateIDeadeyeFadeOutConfig(FlatBufferBuilder builder, float TransitionTime = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTransitionTime(builder, TransitionTime);
		return EndIDeadeyeFadeOutConfig(builder);
	}

	public static void StartIDeadeyeFadeOutConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTransitionTime(FlatBufferBuilder builder, float transitionTime)
	{
		builder.AddFloat(0, transitionTime, 0.0);
	}

	public static Offset<IDeadeyeFadeOutConfig> EndIDeadeyeFadeOutConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeadeyeFadeOutConfig>(builder.EndTable());
	}

	public IDeadeyeFadeOutConfigT UnPack()
	{
		IDeadeyeFadeOutConfigT deadeyeFadeOutConfigT = new IDeadeyeFadeOutConfigT();
		UnPackTo(deadeyeFadeOutConfigT);
		return deadeyeFadeOutConfigT;
	}

	public void UnPackTo(IDeadeyeFadeOutConfigT _o)
	{
		_o.TransitionTime = TransitionTime;
	}

	public static Offset<IDeadeyeFadeOutConfig> Pack(FlatBufferBuilder builder, IDeadeyeFadeOutConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDeadeyeFadeOutConfig(builder, _o.TransitionTime);
	}
}
