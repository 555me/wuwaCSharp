using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAddInteractOption : IFlatbufferObject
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

	public bool IsManualFinish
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

	public bool IsManualDelete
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

	public string InteractToken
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

	public static IAddInteractOption GetRootAsIAddInteractOption(ByteBuffer _bb)
	{
		return GetRootAsIAddInteractOption(_bb, default);
	}

	public static IAddInteractOption GetRootAsIAddInteractOption(ByteBuffer _bb, IAddInteractOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddInteractOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInteractTokenBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetInteractTokenArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IAddInteractOption> CreateIAddInteractOption(FlatBufferBuilder builder, Offset<IInteractOption> OptionOffset = default(Offset<IInteractOption>), int EntityId = 0, bool IsManualFinish = false, bool IsManualDelete = false, StringOffset InteractTokenOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddInteractToken(builder, InteractTokenOffset);
		AddEntityId(builder, EntityId);
		AddOption(builder, OptionOffset);
		AddNullMask(builder, NullMask);
		AddIsManualDelete(builder, IsManualDelete);
		AddIsManualFinish(builder, IsManualFinish);
		return EndIAddInteractOption(builder);
	}

	public static void StartIAddInteractOption(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddIsManualFinish(FlatBufferBuilder builder, bool isManualFinish)
	{
		builder.AddBool(2, isManualFinish, false);
	}

	public static void AddIsManualDelete(FlatBufferBuilder builder, bool isManualDelete)
	{
		builder.AddBool(3, isManualDelete, false);
	}

	public static void AddInteractToken(FlatBufferBuilder builder, StringOffset interactTokenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, interactTokenOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IAddInteractOption> EndIAddInteractOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddInteractOption>(builder.EndTable());
	}

	public IAddInteractOptionT UnPack()
	{
		IAddInteractOptionT addInteractOptionT = new IAddInteractOptionT();
		UnPackTo(addInteractOptionT);
		return addInteractOptionT;
	}

	public void UnPackTo(IAddInteractOptionT _o)
	{
		_o.Option = (Option.HasValue ? Option.Value.UnPack() : null);
		_o.EntityId = EntityId;
		_o.IsManualFinish = IsManualFinish;
		_o.IsManualDelete = IsManualDelete;
		_o.InteractToken = InteractToken;
		_o.NullMask = NullMask;
	}

	public static Offset<IAddInteractOption> Pack(FlatBufferBuilder builder, IAddInteractOptionT _o)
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IInteractOption> optionOffset = ((_o.Option == null) ? default(Offset<IInteractOption>) : IInteractOption.Pack(builder, _o.Option));
		StringOffset interactTokenOffset = ((_o.InteractToken == null) ? default(StringOffset) : builder.CreateString(_o.InteractToken));
		return CreateIAddInteractOption(builder, optionOffset, _o.EntityId, _o.IsManualFinish, _o.IsManualDelete, interactTokenOffset, _o.NullMask);
	}
}
