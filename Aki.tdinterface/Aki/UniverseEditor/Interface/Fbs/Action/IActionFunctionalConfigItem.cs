using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionFunctionalConfigItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOnlineParticipateRule OnlineParticipateRule
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOnlineParticipateRule.AnyPlayer;
			}
			return (EOnlineParticipateRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDetectScreenOccupation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsWithResultOnly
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

	public bool IsOperatePlayer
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

	public static IActionFunctionalConfigItem GetRootAsIActionFunctionalConfigItem(ByteBuffer _bb)
	{
		return GetRootAsIActionFunctionalConfigItem(_bb, default);
	}

	public static IActionFunctionalConfigItem GetRootAsIActionFunctionalConfigItem(ByteBuffer _bb, IActionFunctionalConfigItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionFunctionalConfigItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActionFunctionalConfigItem> CreateIActionFunctionalConfigItem(FlatBufferBuilder builder, EOnlineParticipateRule OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer, bool IsDetectScreenOccupation = false, bool IsWithResultOnly = false, bool IsOperatePlayer = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddNullMask(builder, NullMask);
		AddIsOperatePlayer(builder, IsOperatePlayer);
		AddIsWithResultOnly(builder, IsWithResultOnly);
		AddIsDetectScreenOccupation(builder, IsDetectScreenOccupation);
		AddOnlineParticipateRule(builder, OnlineParticipateRule);
		return EndIActionFunctionalConfigItem(builder);
	}

	public static void StartIActionFunctionalConfigItem(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddOnlineParticipateRule(FlatBufferBuilder builder, EOnlineParticipateRule onlineParticipateRule)
	{
		builder.AddByte(0, (byte)onlineParticipateRule, (byte)0);
	}

	public static void AddIsDetectScreenOccupation(FlatBufferBuilder builder, bool isDetectScreenOccupation)
	{
		builder.AddBool(1, isDetectScreenOccupation, false);
	}

	public static void AddIsWithResultOnly(FlatBufferBuilder builder, bool isWithResultOnly)
	{
		builder.AddBool(2, isWithResultOnly, false);
	}

	public static void AddIsOperatePlayer(FlatBufferBuilder builder, bool isOperatePlayer)
	{
		builder.AddBool(3, isOperatePlayer, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IActionFunctionalConfigItem> EndIActionFunctionalConfigItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionFunctionalConfigItem>(builder.EndTable());
	}

	public IActionFunctionalConfigItemT UnPack()
	{
		IActionFunctionalConfigItemT actionFunctionalConfigItemT = new IActionFunctionalConfigItemT();
		UnPackTo(actionFunctionalConfigItemT);
		return actionFunctionalConfigItemT;
	}

	public void UnPackTo(IActionFunctionalConfigItemT _o)
	{
		_o.OnlineParticipateRule = OnlineParticipateRule;
		_o.IsDetectScreenOccupation = IsDetectScreenOccupation;
		_o.IsWithResultOnly = IsWithResultOnly;
		_o.IsOperatePlayer = IsOperatePlayer;
		_o.NullMask = NullMask;
	}

	public static Offset<IActionFunctionalConfigItem> Pack(FlatBufferBuilder builder, IActionFunctionalConfigItemT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActionFunctionalConfigItem(builder, _o.OnlineParticipateRule, _o.IsDetectScreenOccupation, _o.IsWithResultOnly, _o.IsOperatePlayer, _o.NullMask);
	}
}
