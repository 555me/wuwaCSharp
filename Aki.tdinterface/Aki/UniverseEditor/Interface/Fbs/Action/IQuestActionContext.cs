using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IQuestActionContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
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

	public bool IsChildQuestOfDungeon
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IQuestActionContext GetRootAsIQuestActionContext(ByteBuffer _bb)
	{
		return GetRootAsIQuestActionContext(_bb, default);
	}

	public static IQuestActionContext GetRootAsIQuestActionContext(ByteBuffer _bb, IQuestActionContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestActionContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IQuestActionContext> CreateIQuestActionContext(FlatBufferBuilder builder, StringOffset TypeOffset = default(StringOffset), bool IsChildQuestOfDungeon = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddType(builder, TypeOffset);
		AddNullMask(builder, NullMask);
		AddIsChildQuestOfDungeon(builder, IsChildQuestOfDungeon);
		return EndIQuestActionContext(builder);
	}

	public static void StartIQuestActionContext(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, typeOffset.Value, 0);
	}

	public static void AddIsChildQuestOfDungeon(FlatBufferBuilder builder, bool isChildQuestOfDungeon)
	{
		builder.AddBool(1, isChildQuestOfDungeon, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IQuestActionContext> EndIQuestActionContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestActionContext>(builder.EndTable());
	}

	public IQuestActionContextT UnPack()
	{
		IQuestActionContextT questActionContextT = new IQuestActionContextT();
		UnPackTo(questActionContextT);
		return questActionContextT;
	}

	public void UnPackTo(IQuestActionContextT _o)
	{
		_o.Type = Type;
		_o.IsChildQuestOfDungeon = IsChildQuestOfDungeon;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestActionContext> Pack(FlatBufferBuilder builder, IQuestActionContextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		return CreateIQuestActionContext(builder, typeOffset, _o.IsChildQuestOfDungeon, _o.NullMask);
	}
}
