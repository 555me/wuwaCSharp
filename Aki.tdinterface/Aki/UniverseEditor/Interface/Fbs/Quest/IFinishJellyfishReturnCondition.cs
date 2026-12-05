using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishJellyfishReturnCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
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

	public int StartPosEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float StartRadius
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int EndPosEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float EndRadius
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

	public string LevelConfigDa
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishJellyfishReturnCondition GetRootAsIFinishJellyfishReturnCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishJellyfishReturnCondition(_bb, default);
	}

	public static IFinishJellyfishReturnCondition GetRootAsIFinishJellyfishReturnCondition(ByteBuffer _bb, IFinishJellyfishReturnCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishJellyfishReturnCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLevelConfigDaBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLevelConfigDaArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IFinishJellyfishReturnCondition> CreateIFinishJellyfishReturnCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int StartPosEntityId = 0, float StartRadius = 0f, int EndPosEntityId = 0, float EndRadius = 0f, StringOffset LevelConfigDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddLevelConfigDa(builder, LevelConfigDaOffset);
		AddEndRadius(builder, EndRadius);
		AddEndPosEntityId(builder, EndPosEntityId);
		AddStartRadius(builder, StartRadius);
		AddStartPosEntityId(builder, StartPosEntityId);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndIFinishJellyfishReturnCondition(builder);
	}

	public static void StartIFinishJellyfishReturnCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddStartPosEntityId(FlatBufferBuilder builder, int startPosEntityId)
	{
		builder.AddInt(2, startPosEntityId, 0);
	}

	public static void AddStartRadius(FlatBufferBuilder builder, float startRadius)
	{
		builder.AddFloat(3, startRadius, 0.0);
	}

	public static void AddEndPosEntityId(FlatBufferBuilder builder, int endPosEntityId)
	{
		builder.AddInt(4, endPosEntityId, 0);
	}

	public static void AddEndRadius(FlatBufferBuilder builder, float endRadius)
	{
		builder.AddFloat(5, endRadius, 0.0);
	}

	public static void AddLevelConfigDa(FlatBufferBuilder builder, StringOffset levelConfigDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, levelConfigDaOffset.Value, 0);
	}

	public static Offset<IFinishJellyfishReturnCondition> EndIFinishJellyfishReturnCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishJellyfishReturnCondition>(builder.EndTable());
	}

	public IFinishJellyfishReturnConditionT UnPack()
	{
		IFinishJellyfishReturnConditionT finishJellyfishReturnConditionT = new IFinishJellyfishReturnConditionT();
		UnPackTo(finishJellyfishReturnConditionT);
		return finishJellyfishReturnConditionT;
	}

	public void UnPackTo(IFinishJellyfishReturnConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.StartPosEntityId = StartPosEntityId;
		_o.StartRadius = StartRadius;
		_o.EndPosEntityId = EndPosEntityId;
		_o.EndRadius = EndRadius;
		_o.LevelConfigDa = LevelConfigDa;
	}

	public static Offset<IFinishJellyfishReturnCondition> Pack(FlatBufferBuilder builder, IFinishJellyfishReturnConditionT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		StringOffset levelConfigDaOffset = ((_o.LevelConfigDa == null) ? default(StringOffset) : builder.CreateString(_o.LevelConfigDa));
		return CreateIFinishJellyfishReturnCondition(builder, _o.Type, preConditionsOffset, _o.StartPosEntityId, _o.StartRadius, _o.EndPosEntityId, _o.EndRadius, levelConfigDaOffset);
	}
}
