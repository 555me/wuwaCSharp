using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPilotThrowTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTargetName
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

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EPilotThrowPointVisualType VisualType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EPilotThrowPointVisualType.Normal;
			}
			return (EPilotThrowPointVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsQuest
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float UiScale
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IPilotThrowTarget GetRootAsIPilotThrowTarget(ByteBuffer _bb)
	{
		return GetRootAsIPilotThrowTarget(_bb, default);
	}

	public static IPilotThrowTarget GetRootAsIPilotThrowTarget(ByteBuffer _bb, IPilotThrowTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPilotThrowTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidTargetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidTargetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IPilotThrowTarget> CreateIPilotThrowTarget(FlatBufferBuilder builder, StringOffset TidTargetNameOffset = default(StringOffset), Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), EPilotThrowPointVisualType VisualType = EPilotThrowPointVisualType.Normal, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), bool IsQuest = false, float UiScale = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddUiScale(builder, UiScale);
		AddConditions(builder, ConditionsOffset);
		AddPosition(builder, PositionOffset);
		AddTidTargetName(builder, TidTargetNameOffset);
		AddNullMask(builder, NullMask);
		AddIsQuest(builder, IsQuest);
		AddVisualType(builder, VisualType);
		return EndIPilotThrowTarget(builder);
	}

	public static void StartIPilotThrowTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddTidTargetName(FlatBufferBuilder builder, StringOffset tidTargetNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidTargetNameOffset.Value, 0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static void AddVisualType(FlatBufferBuilder builder, EPilotThrowPointVisualType visualType)
	{
		builder.AddByte(2, (byte)visualType, (byte)0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, conditionsOffset.Value, 0);
	}

	public static void AddIsQuest(FlatBufferBuilder builder, bool isQuest)
	{
		builder.AddBool(4, isQuest, false);
	}

	public static void AddUiScale(FlatBufferBuilder builder, float uiScale)
	{
		builder.AddFloat(5, uiScale, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPilotThrowTarget> EndIPilotThrowTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPilotThrowTarget>(builder.EndTable());
	}

	public IPilotThrowTargetT UnPack()
	{
		IPilotThrowTargetT pilotThrowTargetT = new IPilotThrowTargetT();
		UnPackTo(pilotThrowTargetT);
		return pilotThrowTargetT;
	}

	public void UnPackTo(IPilotThrowTargetT _o)
	{
		_o.TidTargetName = TidTargetName;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.VisualType = VisualType;
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.IsQuest = IsQuest;
		_o.UiScale = UiScale;
		_o.NullMask = NullMask;
	}

	public static Offset<IPilotThrowTarget> Pack(FlatBufferBuilder builder, IPilotThrowTargetT _o)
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
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidTargetNameOffset = ((_o.TidTargetName == null) ? default(StringOffset) : builder.CreateString(_o.TidTargetName));
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		return CreateIPilotThrowTarget(builder, tidTargetNameOffset, positionOffset, _o.VisualType, conditionsOffset, _o.IsQuest, _o.UiScale, _o.NullMask);
	}
}
