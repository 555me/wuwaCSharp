using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAddFlowInteractOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IInteractOption? Option
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IInteractOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityId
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

	public bool DelayRemoveByQuestEnd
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

	public string InteractToken
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IAddFlowInteractOption GetRootAsIAddFlowInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIAddFlowInteractOption(_bb, default);
	}

	public static IAddFlowInteractOption GetRootAsIAddFlowInteractOption(ByteBuffer _bb, IAddFlowInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddFlowInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInteractTokenBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetInteractTokenArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAddFlowInteractOption> CreateIAddFlowInteractOption(FlatBufferBuilder builder, Offset<IInteractOption> OptionOffset = default(Offset<IInteractOption>), int EntityId = 0, bool DelayRemoveByQuestEnd = false, StringOffset InteractTokenOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddInteractToken(builder, InteractTokenOffset);
		AddEntityId(builder, EntityId);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddDelayRemoveByQuestEnd(builder, DelayRemoveByQuestEnd);
		return EndIAddFlowInteractOption(builder);
	}

	public static void StartIAddFlowInteractOption(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddOption(FlatBufferBuilder builder, Offset<IInteractOption> optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, optionOffset.Value, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddDelayRemoveByQuestEnd(FlatBufferBuilder builder, bool delayRemoveByQuestEnd)
	{
		builder.AddBool(2, delayRemoveByQuestEnd, false);
	}

	public static void AddInteractToken(FlatBufferBuilder builder, StringOffset interactTokenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, interactTokenOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IAddFlowInteractOption> EndIAddFlowInteractOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddFlowInteractOption>(builder.EndTable());
	}

	public IAddFlowInteractOptionT UnPack()
	{
		IAddFlowInteractOptionT addFlowInteractOptionT = new IAddFlowInteractOptionT();
		UnPackTo(addFlowInteractOptionT);
		return addFlowInteractOptionT;
	}

	public void UnPackTo(IAddFlowInteractOptionT _o)
	{
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
		_o.EntityId = EntityId;
		_o.DelayRemoveByQuestEnd = DelayRemoveByQuestEnd;
		_o.InteractToken = InteractToken;
		_o.NullMask = NullMask;
	}

	public static Offset<IAddFlowInteractOption> Pack(FlatBufferBuilder builder, IAddFlowInteractOptionT _o)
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
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInteractOption> optionOffset = ((_o.Option == null) ? default(Offset<IInteractOption>) : IInteractOption.Pack(builder, _o.Option));
		StringOffset interactTokenOffset = ((_o.InteractToken == null) ? default(StringOffset) : builder.CreateString(_o.InteractToken));
		return CreateIAddFlowInteractOption(builder, optionOffset, _o.EntityId, _o.DelayRemoveByQuestEnd, interactTokenOffset, _o.NullMask);
	}
}
