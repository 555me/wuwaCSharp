using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionalNpcPerformOnInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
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

	public INpcPerformOnInteract? Perform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionalNpcPerformOnInteract GetRootAsIConditionalNpcPerformOnInteract(ByteBuffer _bb)
	{
		return GetRootAsIConditionalNpcPerformOnInteract(_bb, default);
	}

	public static IConditionalNpcPerformOnInteract GetRootAsIConditionalNpcPerformOnInteract(ByteBuffer _bb, IConditionalNpcPerformOnInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionalNpcPerformOnInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConditionalNpcPerformOnInteract> CreateIConditionalNpcPerformOnInteract(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), Offset<INpcPerformOnInteract> PerformOffset = default(Offset<INpcPerformOnInteract>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPerform(builder, PerformOffset);
		AddCondition(builder, ConditionOffset);
		return EndIConditionalNpcPerformOnInteract(builder);
	}

	public static void StartIConditionalNpcPerformOnInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddPerform(FlatBufferBuilder builder, Offset<INpcPerformOnInteract> performOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, performOffset.Value, 0);
	}

	public static Offset<IConditionalNpcPerformOnInteract> EndIConditionalNpcPerformOnInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionalNpcPerformOnInteract>(builder.EndTable());
	}

	public IConditionalNpcPerformOnInteractT UnPack()
	{
		IConditionalNpcPerformOnInteractT conditionalNpcPerformOnInteractT = new IConditionalNpcPerformOnInteractT();
		UnPackTo(conditionalNpcPerformOnInteractT);
		return conditionalNpcPerformOnInteractT;
	}

	public void UnPackTo(IConditionalNpcPerformOnInteractT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Perform = (Perform.HasValue ? Perform.Value.UnPack() : null);
	}

	public static Offset<IConditionalNpcPerformOnInteract> Pack(FlatBufferBuilder builder, IConditionalNpcPerformOnInteractT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		Offset<INpcPerformOnInteract> performOffset = ((_o.Perform == null) ? default(Offset<INpcPerformOnInteract>) : INpcPerformOnInteract.Pack(builder, _o.Perform));
		return CreateIConditionalNpcPerformOnInteract(builder, conditionOffset, performOffset);
	}
}
