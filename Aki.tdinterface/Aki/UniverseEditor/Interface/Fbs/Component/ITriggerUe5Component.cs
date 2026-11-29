using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerUe5Component : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MaxTriggerTimes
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

	public bool IsNotLoad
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

	public ITriggerActions? TriggerActions
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggerActions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITriggerUe5Component GetRootAsITriggerUe5Component(ByteBuffer _bb)
	{
		return GetRootAsITriggerUe5Component(_bb, default);
	}

	public static ITriggerUe5Component GetRootAsITriggerUe5Component(ByteBuffer _bb, ITriggerUe5Component obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerUe5Component __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerUe5Component> CreateITriggerUe5Component(FlatBufferBuilder builder, bool Disabled = false, int MaxTriggerTimes = 0, bool IsNotLoad = false, Offset<ITriggerActions> TriggerActionsOffset = default(Offset<ITriggerActions>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTriggerActions(builder, TriggerActionsOffset);
		AddMaxTriggerTimes(builder, MaxTriggerTimes);
		AddNullMask(builder, NullMask);
		AddIsNotLoad(builder, IsNotLoad);
		AddDisabled(builder, Disabled);
		return EndITriggerUe5Component(builder);
	}

	public static void StartITriggerUe5Component(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMaxTriggerTimes(FlatBufferBuilder builder, int maxTriggerTimes)
	{
		builder.AddInt(1, maxTriggerTimes, 0);
	}

	public static void AddIsNotLoad(FlatBufferBuilder builder, bool isNotLoad)
	{
		builder.AddBool(2, isNotLoad, false);
	}

	public static void AddTriggerActions(FlatBufferBuilder builder, Offset<ITriggerActions> triggerActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, triggerActionsOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITriggerUe5Component> EndITriggerUe5Component(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerUe5Component>(builder.EndTable());
	}

	public ITriggerUe5ComponentT UnPack()
	{
		ITriggerUe5ComponentT triggerUe5ComponentT = new ITriggerUe5ComponentT();
		UnPackTo(triggerUe5ComponentT);
		return triggerUe5ComponentT;
	}

	public void UnPackTo(ITriggerUe5ComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MaxTriggerTimes = MaxTriggerTimes;
		_o.IsNotLoad = IsNotLoad;
		_o.TriggerActions = (TriggerActions.HasValue ? TriggerActions.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerUe5Component> Pack(FlatBufferBuilder builder, ITriggerUe5ComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITriggerActions> triggerActionsOffset = ((_o.TriggerActions == null) ? default(Offset<ITriggerActions>) : ITriggerActions.Pack(builder, _o.TriggerActions));
		return CreateITriggerUe5Component(builder, _o.Disabled, _o.MaxTriggerTimes, _o.IsNotLoad, triggerActionsOffset, _o.NullMask);
	}
}
