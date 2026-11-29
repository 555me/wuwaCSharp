using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActionConfigItem : IFlatbufferObject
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

	public string CnName
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IActionConfigItem GetRootAsIActionConfigItem(ByteBuffer _bb)
	{
		return GetRootAsIActionConfigItem(_bb, default);
	}

	public static IActionConfigItem GetRootAsIActionConfigItem(ByteBuffer _bb, IActionConfigItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActionConfigItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCnNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetCnNameArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IActionConfigItem> CreateIActionConfigItem(FlatBufferBuilder builder, EOnlineParticipateRule OnlineParticipateRule = EOnlineParticipateRule.AnyPlayer, bool IsDetectScreenOccupation = false, bool IsWithResultOnly = false, bool IsOperatePlayer = false, StringOffset CnNameOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddCnName(builder, CnNameOffset);
		AddNullMask(builder, NullMask);
		AddIsOperatePlayer(builder, IsOperatePlayer);
		AddIsWithResultOnly(builder, IsWithResultOnly);
		AddIsDetectScreenOccupation(builder, IsDetectScreenOccupation);
		AddOnlineParticipateRule(builder, OnlineParticipateRule);
		return EndIActionConfigItem(builder);
	}

	public static void StartIActionConfigItem(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddCnName(FlatBufferBuilder builder, StringOffset cnNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, cnNameOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IActionConfigItem> EndIActionConfigItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActionConfigItem>(builder.EndTable());
	}

	public IActionConfigItemT UnPack()
	{
		IActionConfigItemT actionConfigItemT = new IActionConfigItemT();
		UnPackTo(actionConfigItemT);
		return actionConfigItemT;
	}

	public void UnPackTo(IActionConfigItemT _o)
	{
		_o.OnlineParticipateRule = OnlineParticipateRule;
		_o.IsDetectScreenOccupation = IsDetectScreenOccupation;
		_o.IsWithResultOnly = IsWithResultOnly;
		_o.IsOperatePlayer = IsOperatePlayer;
		_o.CnName = CnName;
		_o.NullMask = NullMask;
	}

	public static Offset<IActionConfigItem> Pack(FlatBufferBuilder builder, IActionConfigItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cnNameOffset = ((_o.CnName == null) ? default(StringOffset) : builder.CreateString(_o.CnName));
		return CreateIActionConfigItem(builder, _o.OnlineParticipateRule, _o.IsDetectScreenOccupation, _o.IsWithResultOnly, _o.IsOperatePlayer, cnNameOffset, _o.NullMask);
	}
}
