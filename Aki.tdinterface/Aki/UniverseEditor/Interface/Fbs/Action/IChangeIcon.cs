using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeIcon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Icon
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

	public bool ChangeWhenSelectedInCurrentTalk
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

	public IConditionGroup? ChangeWhenMatchConditions
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IChangeIcon GetRootAsIChangeIcon(ByteBuffer _bb)
	{
		return GetRootAsIChangeIcon(_bb, default);
	}

	public static IChangeIcon GetRootAsIChangeIcon(ByteBuffer _bb, IChangeIcon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeIcon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeIcon> CreateIChangeIcon(FlatBufferBuilder builder, int Icon = 0, bool ChangeWhenSelectedInCurrentTalk = false, Offset<IConditionGroup> ChangeWhenMatchConditionsOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddChangeWhenMatchConditions(builder, ChangeWhenMatchConditionsOffset);
		AddIcon(builder, Icon);
		AddNullMask(builder, NullMask);
		AddChangeWhenSelectedInCurrentTalk(builder, ChangeWhenSelectedInCurrentTalk);
		return EndIChangeIcon(builder);
	}

	public static void StartIChangeIcon(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIcon(FlatBufferBuilder builder, int icon)
	{
		builder.AddInt(0, icon, 0);
	}

	public static void AddChangeWhenSelectedInCurrentTalk(FlatBufferBuilder builder, bool changeWhenSelectedInCurrentTalk)
	{
		builder.AddBool(1, changeWhenSelectedInCurrentTalk, false);
	}

	public static void AddChangeWhenMatchConditions(FlatBufferBuilder builder, Offset<IConditionGroup> changeWhenMatchConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, changeWhenMatchConditionsOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IChangeIcon> EndIChangeIcon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeIcon>(builder.EndTable());
	}

	public IChangeIconT UnPack()
	{
		IChangeIconT changeIconT = new IChangeIconT();
		UnPackTo(changeIconT);
		return changeIconT;
	}

	public void UnPackTo(IChangeIconT _o)
	{
		_o.Icon = Icon;
		_o.ChangeWhenSelectedInCurrentTalk = ChangeWhenSelectedInCurrentTalk;
		_o.ChangeWhenMatchConditions = (ChangeWhenMatchConditions.HasValue ? ChangeWhenMatchConditions.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IChangeIcon> Pack(FlatBufferBuilder builder, IChangeIconT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> changeWhenMatchConditionsOffset = ((_o.ChangeWhenMatchConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.ChangeWhenMatchConditions));
		return CreateIChangeIcon(builder, _o.Icon, _o.ChangeWhenSelectedInCurrentTalk, changeWhenMatchConditionsOffset, _o.NullMask);
	}
}
