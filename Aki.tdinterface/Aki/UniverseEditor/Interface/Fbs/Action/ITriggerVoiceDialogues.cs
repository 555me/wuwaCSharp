using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerVoiceDialogues : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return (EInteractEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool ShowTalker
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

	public static ITriggerVoiceDialogues GetRootAsITriggerVoiceDialogues(ByteBuffer _bb)
	{
		return GetRootAsITriggerVoiceDialogues(_bb, default);
	}

	public static ITriggerVoiceDialogues GetRootAsITriggerVoiceDialogues(ByteBuffer _bb, ITriggerVoiceDialogues obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerVoiceDialogues __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerVoiceDialogues> CreateITriggerVoiceDialogues(FlatBufferBuilder builder, EInteractEffectType Type = EInteractEffectType.ModifyTipText, float DelayTime = 0f, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>), bool ShowTalker = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFlow(builder, FlowOffset);
		AddDelayTime(builder, DelayTime);
		AddNullMask(builder, NullMask);
		AddShowTalker(builder, ShowTalker);
		AddType(builder, Type);
		return EndITriggerVoiceDialogues(builder);
	}

	public static void StartITriggerVoiceDialogues(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, flowOffset.Value, 0);
	}

	public static void AddShowTalker(FlatBufferBuilder builder, bool showTalker)
	{
		builder.AddBool(3, showTalker, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITriggerVoiceDialogues> EndITriggerVoiceDialogues(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerVoiceDialogues>(builder.EndTable());
	}

	public ITriggerVoiceDialoguesT UnPack()
	{
		ITriggerVoiceDialoguesT triggerVoiceDialoguesT = new ITriggerVoiceDialoguesT();
		UnPackTo(triggerVoiceDialoguesT);
		return triggerVoiceDialoguesT;
	}

	public void UnPackTo(ITriggerVoiceDialoguesT _o)
	{
		_o.Type = Type;
		_o.DelayTime = DelayTime;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.ShowTalker = ShowTalker;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerVoiceDialogues> Pack(FlatBufferBuilder builder, ITriggerVoiceDialoguesT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateITriggerVoiceDialogues(builder, _o.Type, _o.DelayTime, flowOffset, _o.ShowTalker, _o.NullMask);
	}
}
