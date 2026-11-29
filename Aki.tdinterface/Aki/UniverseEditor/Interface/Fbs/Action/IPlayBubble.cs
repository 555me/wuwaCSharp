using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayBubble : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public IBubbleIndex? Flow
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsRangeFollowEntity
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

	public bool IsAudioOccludedByScene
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

	public IBubbleRangeCylinderConfig? TriggerCylinderConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleRangeCylinderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsPlayMouthAnim
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IPlayBubble GetRootAsIPlayBubble(ByteBuffer _bb)
	{
		return GetRootAsIPlayBubble(_bb, default);
	}

	public static IPlayBubble GetRootAsIPlayBubble(ByteBuffer _bb, IPlayBubble obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayBubble __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayBubble> CreateIPlayBubble(FlatBufferBuilder builder, int EntityId = 0, Offset<IBubbleIndex> FlowOffset = default(Offset<IBubbleIndex>), bool IsRangeFollowEntity = false, bool IsAudioOccludedByScene = false, Offset<IBubbleRangeCylinderConfig> TriggerCylinderConfigOffset = default(Offset<IBubbleRangeCylinderConfig>), bool IsPlayMouthAnim = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTriggerCylinderConfig(builder, TriggerCylinderConfigOffset);
		AddFlow(builder, FlowOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddIsPlayMouthAnim(builder, IsPlayMouthAnim);
		AddIsAudioOccludedByScene(builder, IsAudioOccludedByScene);
		AddIsRangeFollowEntity(builder, IsRangeFollowEntity);
		return EndIPlayBubble(builder);
	}

	public static void StartIPlayBubble(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IBubbleIndex> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, flowOffset.Value, 0);
	}

	public static void AddIsRangeFollowEntity(FlatBufferBuilder builder, bool isRangeFollowEntity)
	{
		builder.AddBool(2, isRangeFollowEntity, false);
	}

	public static void AddIsAudioOccludedByScene(FlatBufferBuilder builder, bool isAudioOccludedByScene)
	{
		builder.AddBool(3, isAudioOccludedByScene, false);
	}

	public static void AddTriggerCylinderConfig(FlatBufferBuilder builder, Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, triggerCylinderConfigOffset.Value, 0);
	}

	public static void AddIsPlayMouthAnim(FlatBufferBuilder builder, bool isPlayMouthAnim)
	{
		builder.AddBool(5, isPlayMouthAnim, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPlayBubble> EndIPlayBubble(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayBubble>(builder.EndTable());
	}

	public IPlayBubbleT UnPack()
	{
		IPlayBubbleT playBubbleT = new IPlayBubbleT();
		UnPackTo(playBubbleT);
		return playBubbleT;
	}

	public void UnPackTo(IPlayBubbleT _o)
	{
		_o.EntityId = EntityId;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.IsRangeFollowEntity = IsRangeFollowEntity;
		_o.IsAudioOccludedByScene = IsAudioOccludedByScene;
		_o.TriggerCylinderConfig = (TriggerCylinderConfig.HasValue ? TriggerCylinderConfig.Value.UnPack() : null);
		_o.IsPlayMouthAnim = IsPlayMouthAnim;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayBubble> Pack(FlatBufferBuilder builder, IPlayBubbleT _o)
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBubbleIndex> flowOffset = ((_o.Flow == null) ? default(Offset<IBubbleIndex>) : IBubbleIndex.Pack(builder, _o.Flow));
		Offset<IBubbleRangeCylinderConfig> triggerCylinderConfigOffset = ((_o.TriggerCylinderConfig == null) ? default(Offset<IBubbleRangeCylinderConfig>) : IBubbleRangeCylinderConfig.Pack(builder, _o.TriggerCylinderConfig));
		return CreateIPlayBubble(builder, _o.EntityId, flowOffset, _o.IsRangeFollowEntity, _o.IsAudioOccludedByScene, triggerCylinderConfigOffset, _o.IsPlayMouthAnim, _o.NullMask);
	}
}
