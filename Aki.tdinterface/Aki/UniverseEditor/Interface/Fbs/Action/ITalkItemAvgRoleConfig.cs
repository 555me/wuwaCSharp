using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemAvgRoleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAvgVisualEffect VisualEffect
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAvgVisualEffect.Default;
			}
			return (EAvgVisualEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAvgRoleAnimationType AnimationType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAvgRoleAnimationType.Idle;
			}
			return (EAvgRoleAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAnimationLoop
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ITalkItemAvgRoleConfig GetRootAsITalkItemAvgRoleConfig(ByteBuffer _bb)
	{
		return GetRootAsITalkItemAvgRoleConfig(_bb, default);
	}

	public static ITalkItemAvgRoleConfig GetRootAsITalkItemAvgRoleConfig(ByteBuffer _bb, ITalkItemAvgRoleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemAvgRoleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkItemAvgRoleConfig> CreateITalkItemAvgRoleConfig(FlatBufferBuilder builder, EAvgVisualEffect VisualEffect = EAvgVisualEffect.Default, EAvgRoleAnimationType AnimationType = EAvgRoleAnimationType.Idle, bool IsAnimationLoop = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddIsAnimationLoop(builder, IsAnimationLoop);
		AddAnimationType(builder, AnimationType);
		AddVisualEffect(builder, VisualEffect);
		return EndITalkItemAvgRoleConfig(builder);
	}

	public static void StartITalkItemAvgRoleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddVisualEffect(FlatBufferBuilder builder, EAvgVisualEffect visualEffect)
	{
		builder.AddByte(0, (byte)visualEffect, (byte)0);
	}

	public static void AddAnimationType(FlatBufferBuilder builder, EAvgRoleAnimationType animationType)
	{
		builder.AddByte(1, (byte)animationType, (byte)0);
	}

	public static void AddIsAnimationLoop(FlatBufferBuilder builder, bool isAnimationLoop)
	{
		builder.AddBool(2, isAnimationLoop, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITalkItemAvgRoleConfig> EndITalkItemAvgRoleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemAvgRoleConfig>(builder.EndTable());
	}

	public ITalkItemAvgRoleConfigT UnPack()
	{
		ITalkItemAvgRoleConfigT talkItemAvgRoleConfigT = new ITalkItemAvgRoleConfigT();
		UnPackTo(talkItemAvgRoleConfigT);
		return talkItemAvgRoleConfigT;
	}

	public void UnPackTo(ITalkItemAvgRoleConfigT _o)
	{
		_o.VisualEffect = VisualEffect;
		_o.AnimationType = AnimationType;
		_o.IsAnimationLoop = IsAnimationLoop;
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkItemAvgRoleConfig> Pack(FlatBufferBuilder builder, ITalkItemAvgRoleConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkItemAvgRoleConfig(builder, _o.VisualEffect, _o.AnimationType, _o.IsAnimationLoop, _o.NullMask);
	}
}
