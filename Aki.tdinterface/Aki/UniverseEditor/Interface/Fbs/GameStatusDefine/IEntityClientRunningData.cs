using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IEntityClientRunningData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigId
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

	public EEntityClientCreateState CreateState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEntityClientCreateState.None;
			}
			return (EEntityClientCreateState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Reason
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsClientVisible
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

	public bool IsInRange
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

	public string Tags
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IEntityClientRunningData GetRootAsIEntityClientRunningData(ByteBuffer _bb)
	{
		return GetRootAsIEntityClientRunningData(_bb, default);
	}

	public static IEntityClientRunningData GetRootAsIEntityClientRunningData(ByteBuffer _bb, IEntityClientRunningData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityClientRunningData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetReasonBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetReasonArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTagsBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTagsArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IEntityClientRunningData> CreateIEntityClientRunningData(FlatBufferBuilder builder, int ConfigId = 0, EEntityClientCreateState CreateState = EEntityClientCreateState.None, StringOffset ReasonOffset = default(StringOffset), bool IsClientVisible = false, bool IsInRange = false, StringOffset TagsOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddTags(builder, TagsOffset);
		AddReason(builder, ReasonOffset);
		AddConfigId(builder, ConfigId);
		AddNullMask(builder, NullMask);
		AddIsInRange(builder, IsInRange);
		AddIsClientVisible(builder, IsClientVisible);
		AddCreateState(builder, CreateState);
		return EndIEntityClientRunningData(builder);
	}

	public static void StartIEntityClientRunningData(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddConfigId(FlatBufferBuilder builder, int configId)
	{
		builder.AddInt(0, configId, 0);
	}

	public static void AddCreateState(FlatBufferBuilder builder, EEntityClientCreateState createState)
	{
		builder.AddByte(1, (byte)createState, (byte)0);
	}

	public static void AddReason(FlatBufferBuilder builder, StringOffset reasonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, reasonOffset.Value, 0);
	}

	public static void AddIsClientVisible(FlatBufferBuilder builder, bool isClientVisible)
	{
		builder.AddBool(3, isClientVisible, false);
	}

	public static void AddIsInRange(FlatBufferBuilder builder, bool isInRange)
	{
		builder.AddBool(4, isInRange, false);
	}

	public static void AddTags(FlatBufferBuilder builder, StringOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, tagsOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IEntityClientRunningData> EndIEntityClientRunningData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityClientRunningData>(builder.EndTable());
	}

	public IEntityClientRunningDataT UnPack()
	{
		IEntityClientRunningDataT entityClientRunningDataT = new IEntityClientRunningDataT();
		UnPackTo(entityClientRunningDataT);
		return entityClientRunningDataT;
	}

	public void UnPackTo(IEntityClientRunningDataT _o)
	{
		_o.ConfigId = ConfigId;
		_o.CreateState = CreateState;
		_o.Reason = Reason;
		_o.IsClientVisible = IsClientVisible;
		_o.IsInRange = IsInRange;
		_o.Tags = Tags;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityClientRunningData> Pack(FlatBufferBuilder builder, IEntityClientRunningDataT _o)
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset reasonOffset = ((_o.Reason == null) ? default(StringOffset) : builder.CreateString(_o.Reason));
		StringOffset tagsOffset = ((_o.Tags == null) ? default(StringOffset) : builder.CreateString(_o.Tags));
		return CreateIEntityClientRunningData(builder, _o.ConfigId, _o.CreateState, reasonOffset, _o.IsClientVisible, _o.IsInRange, tagsOffset, _o.NullMask);
	}
}
