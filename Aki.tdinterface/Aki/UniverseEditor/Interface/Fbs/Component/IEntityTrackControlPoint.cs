using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityTrackControlPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IConditionGroup? LeftCondition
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

	public IConditionGroup? RightCondition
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityTrackControlPoint GetRootAsIEntityTrackControlPoint(ByteBuffer _bb)
	{
		return GetRootAsIEntityTrackControlPoint(_bb, default);
	}

	public static IEntityTrackControlPoint GetRootAsIEntityTrackControlPoint(ByteBuffer _bb, IEntityTrackControlPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTrackControlPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IEntityTrackControlPoint> CreateIEntityTrackControlPoint(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), Offset<IConditionGroup> LeftConditionOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> RightConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRightCondition(builder, RightConditionOffset);
		AddLeftCondition(builder, LeftConditionOffset);
		AddState(builder, StateOffset);
		return EndIEntityTrackControlPoint(builder);
	}

	public static void StartIEntityTrackControlPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddLeftCondition(FlatBufferBuilder builder, Offset<IConditionGroup> leftConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, leftConditionOffset.Value, 0);
	}

	public static void AddRightCondition(FlatBufferBuilder builder, Offset<IConditionGroup> rightConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rightConditionOffset.Value, 0);
	}

	public static Offset<IEntityTrackControlPoint> EndIEntityTrackControlPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTrackControlPoint>(builder.EndTable());
	}

	public IEntityTrackControlPointT UnPack()
	{
		IEntityTrackControlPointT entityTrackControlPointT = new IEntityTrackControlPointT();
		UnPackTo(entityTrackControlPointT);
		return entityTrackControlPointT;
	}

	public void UnPackTo(IEntityTrackControlPointT _o)
	{
		_o.State = State;
		_o.LeftCondition = (LeftCondition.HasValue ? LeftCondition.Value.UnPack() : null);
		_o.RightCondition = (RightCondition.HasValue ? RightCondition.Value.UnPack() : null);
	}

	public static Offset<IEntityTrackControlPoint> Pack(FlatBufferBuilder builder, IEntityTrackControlPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		Offset<IConditionGroup> leftConditionOffset = ((_o.LeftCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.LeftCondition));
		Offset<IConditionGroup> rightConditionOffset = ((_o.RightCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.RightCondition));
		return CreateIEntityTrackControlPoint(builder, stateOffset, leftConditionOffset, rightConditionOffset);
	}
}
