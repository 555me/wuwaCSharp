using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRedNameMonsterTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTipType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return (ECommonTipType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterId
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

	public float Duration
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRedNameMonsterTip GetRootAsIRedNameMonsterTip(ByteBuffer _bb)
	{
		return GetRootAsIRedNameMonsterTip(_bb, default);
	}

	public static IRedNameMonsterTip GetRootAsIRedNameMonsterTip(ByteBuffer _bb, IRedNameMonsterTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRedNameMonsterTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRedNameMonsterTip> CreateIRedNameMonsterTip(FlatBufferBuilder builder, ECommonTipType Type = ECommonTipType.ChallengeCondition, int MonsterId = 0, float Duration = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDuration(builder, Duration);
		AddMonsterId(builder, MonsterId);
		AddType(builder, Type);
		return EndIRedNameMonsterTip(builder);
	}

	public static void StartIRedNameMonsterTip(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTipType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMonsterId(FlatBufferBuilder builder, int monsterId)
	{
		builder.AddInt(1, monsterId, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(2, duration, 0.0);
	}

	public static Offset<IRedNameMonsterTip> EndIRedNameMonsterTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRedNameMonsterTip>(builder.EndTable());
	}

	public IRedNameMonsterTipT UnPack()
	{
		IRedNameMonsterTipT redNameMonsterTipT = new IRedNameMonsterTipT();
		UnPackTo(redNameMonsterTipT);
		return redNameMonsterTipT;
	}

	public void UnPackTo(IRedNameMonsterTipT _o)
	{
		_o.Type = Type;
		_o.MonsterId = MonsterId;
		_o.Duration = Duration;
	}

	public static Offset<IRedNameMonsterTip> Pack(FlatBufferBuilder builder, IRedNameMonsterTipT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRedNameMonsterTip(builder, _o.Type, _o.MonsterId, _o.Duration);
	}
}
