using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckElementalWaterBoxStagnationSeq : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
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

	public string StartMark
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

	public string EndMark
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckElementalWaterBoxStagnationSeq GetRootAsICheckElementalWaterBoxStagnationSeq(ByteBuffer _bb)
	{
		return GetRootAsICheckElementalWaterBoxStagnationSeq(_bb, default);
	}

	public static ICheckElementalWaterBoxStagnationSeq GetRootAsICheckElementalWaterBoxStagnationSeq(ByteBuffer _bb, ICheckElementalWaterBoxStagnationSeq obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckElementalWaterBoxStagnationSeq __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStartMarkBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetStartMarkArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetEndMarkBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetEndMarkArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ICheckElementalWaterBoxStagnationSeq> CreateICheckElementalWaterBoxStagnationSeq(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, StringOffset StartMarkOffset = default(StringOffset), StringOffset EndMarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEndMark(builder, EndMarkOffset);
		AddStartMark(builder, StartMarkOffset);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndICheckElementalWaterBoxStagnationSeq(builder);
	}

	public static void StartICheckElementalWaterBoxStagnationSeq(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddStartMark(FlatBufferBuilder builder, StringOffset startMarkOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startMarkOffset.Value, 0);
	}

	public static void AddEndMark(FlatBufferBuilder builder, StringOffset endMarkOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, endMarkOffset.Value, 0);
	}

	public static Offset<ICheckElementalWaterBoxStagnationSeq> EndICheckElementalWaterBoxStagnationSeq(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckElementalWaterBoxStagnationSeq>(builder.EndTable());
	}

	public ICheckElementalWaterBoxStagnationSeqT UnPack()
	{
		ICheckElementalWaterBoxStagnationSeqT checkElementalWaterBoxStagnationSeqT = new ICheckElementalWaterBoxStagnationSeqT();
		UnPackTo(checkElementalWaterBoxStagnationSeqT);
		return checkElementalWaterBoxStagnationSeqT;
	}

	public void UnPackTo(ICheckElementalWaterBoxStagnationSeqT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.StartMark = StartMark;
		_o.EndMark = EndMark;
	}

	public static Offset<ICheckElementalWaterBoxStagnationSeq> Pack(FlatBufferBuilder builder, ICheckElementalWaterBoxStagnationSeqT _o)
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
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset startMarkOffset = ((_o.StartMark == null) ? default(StringOffset) : builder.CreateString(_o.StartMark));
		StringOffset endMarkOffset = ((_o.EndMark == null) ? default(StringOffset) : builder.CreateString(_o.EndMark));
		return CreateICheckElementalWaterBoxStagnationSeq(builder, _o.Type, _o.EntityId, startMarkOffset, endMarkOffset);
	}
}
