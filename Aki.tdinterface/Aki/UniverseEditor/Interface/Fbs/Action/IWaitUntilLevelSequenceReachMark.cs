using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IWaitUntilLevelSequenceReachMark : IFlatbufferObject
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

	public string Mark
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IWaitUntilLevelSequenceReachMark GetRootAsIWaitUntilLevelSequenceReachMark(ByteBuffer _bb)
	{
		return GetRootAsIWaitUntilLevelSequenceReachMark(_bb, default);
	}

	public static IWaitUntilLevelSequenceReachMark GetRootAsIWaitUntilLevelSequenceReachMark(ByteBuffer _bb, IWaitUntilLevelSequenceReachMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWaitUntilLevelSequenceReachMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IWaitUntilLevelSequenceReachMark> CreateIWaitUntilLevelSequenceReachMark(FlatBufferBuilder builder, int EntityId = 0, StringOffset MarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMark(builder, MarkOffset);
		AddEntityId(builder, EntityId);
		return EndIWaitUntilLevelSequenceReachMark(builder);
	}

	public static void StartIWaitUntilLevelSequenceReachMark(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, markOffset.Value, 0);
	}

	public static Offset<IWaitUntilLevelSequenceReachMark> EndIWaitUntilLevelSequenceReachMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWaitUntilLevelSequenceReachMark>(builder.EndTable());
	}

	public IWaitUntilLevelSequenceReachMarkT UnPack()
	{
		IWaitUntilLevelSequenceReachMarkT waitUntilLevelSequenceReachMarkT = new IWaitUntilLevelSequenceReachMarkT();
		UnPackTo(waitUntilLevelSequenceReachMarkT);
		return waitUntilLevelSequenceReachMarkT;
	}

	public void UnPackTo(IWaitUntilLevelSequenceReachMarkT _o)
	{
		_o.EntityId = EntityId;
		_o.Mark = Mark;
	}

	public static Offset<IWaitUntilLevelSequenceReachMark> Pack(FlatBufferBuilder builder, IWaitUntilLevelSequenceReachMarkT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		return CreateIWaitUntilLevelSequenceReachMark(builder, _o.EntityId, markOffset);
	}
}
