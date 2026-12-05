using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGamepadShakeInTalk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float DelayTime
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

	public IGamepadShakeOptions? Options
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGamepadShakeOptions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGamepadShakeInTalk GetRootAsIGamepadShakeInTalk(ByteBuffer _bb)
	{
		return GetRootAsIGamepadShakeInTalk(_bb, default);
	}

	public static IGamepadShakeInTalk GetRootAsIGamepadShakeInTalk(ByteBuffer _bb, IGamepadShakeInTalk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGamepadShakeInTalk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGamepadShakeInTalk> CreateIGamepadShakeInTalk(FlatBufferBuilder builder, float DelayTime = 0f, Offset<IGamepadShakeOptions> OptionsOffset = default(Offset<IGamepadShakeOptions>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOptions(builder, OptionsOffset);
		AddDelayTime(builder, DelayTime);
		return EndIGamepadShakeInTalk(builder);
	}

	public static void StartIGamepadShakeInTalk(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(0, delayTime, 0.0);
	}

	public static void AddOptions(FlatBufferBuilder builder, Offset<IGamepadShakeOptions> optionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionsOffset.Value, 0);
	}

	public static Offset<IGamepadShakeInTalk> EndIGamepadShakeInTalk(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGamepadShakeInTalk>(builder.EndTable());
	}

	public IGamepadShakeInTalkT UnPack()
	{
		IGamepadShakeInTalkT gamepadShakeInTalkT = new IGamepadShakeInTalkT();
		UnPackTo(gamepadShakeInTalkT);
		return gamepadShakeInTalkT;
	}

	public void UnPackTo(IGamepadShakeInTalkT _o)
	{
		_o.DelayTime = DelayTime;
		_o.Options = (Options.HasValue ? Options.Value.UnPack() : null);
	}

	public static Offset<IGamepadShakeInTalk> Pack(FlatBufferBuilder builder, IGamepadShakeInTalkT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGamepadShakeOptions> optionsOffset = ((_o.Options == null) ? default(Offset<IGamepadShakeOptions>) : IGamepadShakeOptions.Pack(builder, _o.Options));
		return CreateIGamepadShakeInTalk(builder, _o.DelayTime, optionsOffset);
	}
}
