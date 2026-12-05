using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAutoLockControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? EnableCondition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? DisableCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAutoLockControl GetRootAsIAutoLockControl(ByteBuffer _bb)
	{
		return GetRootAsIAutoLockControl(_bb, default);
	}

	public static IAutoLockControl GetRootAsIAutoLockControl(ByteBuffer _bb, IAutoLockControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAutoLockControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAutoLockControl> CreateIAutoLockControl(FlatBufferBuilder builder, Offset<IConditionGroup> EnableConditionOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> DisableConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisableCondition(builder, DisableConditionOffset);
		AddEnableCondition(builder, EnableConditionOffset);
		return EndIAutoLockControl(builder);
	}

	public static void StartIAutoLockControl(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEnableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> enableConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, enableConditionOffset.Value, 0);
	}

	public static void AddDisableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> disableConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, disableConditionOffset.Value, 0);
	}

	public static Offset<IAutoLockControl> EndIAutoLockControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAutoLockControl>(builder.EndTable());
	}

	public IAutoLockControlT UnPack()
	{
		IAutoLockControlT autoLockControlT = new IAutoLockControlT();
		UnPackTo(autoLockControlT);
		return autoLockControlT;
	}

	public void UnPackTo(IAutoLockControlT _o)
	{
		_o.EnableCondition = (EnableCondition.HasValue ? EnableCondition.Value.UnPack() : null);
		_o.DisableCondition = (DisableCondition.HasValue ? DisableCondition.Value.UnPack() : null);
	}

	public static Offset<IAutoLockControl> Pack(FlatBufferBuilder builder, IAutoLockControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> enableConditionOffset = ((_o.EnableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.EnableCondition));
		Offset<IConditionGroup> disableConditionOffset = ((_o.DisableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.DisableCondition));
		return CreateIAutoLockControl(builder, enableConditionOffset, disableConditionOffset);
	}
}
