using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IShowTalk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool ResetCamera
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TalkItemsTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TalkItemsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IShowTalkOutline? TalkOutline
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IShowTalkOutline).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SequenceDataAsset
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

	public int TalkFrameEventsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TalkSequenceLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SequenceNamesLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SequenceTransitionsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool SaveFinalPos
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISetBlendAnim? SeqBlendAnim
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(ISetBlendAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(26);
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

	public static IShowTalk GetRootAsIShowTalk(ByteBuffer _bb)
	{
		return GetRootAsIShowTalk(_bb, default);
	}

	public static IShowTalk GetRootAsIShowTalk(ByteBuffer _bb, IShowTalk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTalk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITalkItem_Union TalkItemsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return ITalkItem_Union.NONE;
		}
		return (ITalkItem_Union)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ITalkItem_Union> GetTalkItemsTypeBytes()
	{
		return __p.__vector_as_span<ITalkItem_Union>(6, 1);
	}

	public ITalkItem_Union[] GetTalkItemsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ITalkItem_Union[] array = new ITalkItem_Union[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ITalkItem_Union)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? TalkItems<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetSequenceDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSequenceDataAssetArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public IShowTalkFrameEvent? TalkFrameEvents(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTalkFrameEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IShowTalk_TalkSequenceRow? TalkSequence(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTalk_TalkSequenceRow).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string SequenceNames(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Record_Int_ITalkSequenceTransitions? SequenceTransitions(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_ITalkSequenceTransitions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IShowTalk> CreateIShowTalk(FlatBufferBuilder builder, bool ResetCamera = false, VectorOffset TalkItems_typeOffset = default(VectorOffset), VectorOffset TalkItemsOffset = default(VectorOffset), Offset<IShowTalkOutline> TalkOutlineOffset = default(Offset<IShowTalkOutline>), StringOffset SequenceDataAssetOffset = default(StringOffset), VectorOffset TalkFrameEventsOffset = default(VectorOffset), VectorOffset TalkSequenceOffset = default(VectorOffset), VectorOffset SequenceNamesOffset = default(VectorOffset), VectorOffset SequenceTransitionsOffset = default(VectorOffset), bool SaveFinalPos = false, Offset<ISetBlendAnim> SeqBlendAnimOffset = default(Offset<ISetBlendAnim>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddSeqBlendAnim(builder, SeqBlendAnimOffset);
		AddSequenceTransitions(builder, SequenceTransitionsOffset);
		AddSequenceNames(builder, SequenceNamesOffset);
		AddTalkSequence(builder, TalkSequenceOffset);
		AddTalkFrameEvents(builder, TalkFrameEventsOffset);
		AddSequenceDataAsset(builder, SequenceDataAssetOffset);
		AddTalkOutline(builder, TalkOutlineOffset);
		AddTalkItems(builder, TalkItemsOffset);
		AddTalkItemsType(builder, TalkItems_typeOffset);
		AddNullMask(builder, NullMask);
		AddSaveFinalPos(builder, SaveFinalPos);
		AddResetCamera(builder, ResetCamera);
		return EndIShowTalk(builder);
	}

	public static void StartIShowTalk(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddResetCamera(FlatBufferBuilder builder, bool resetCamera)
	{
		builder.AddBool(0, resetCamera, false);
	}

	public static void AddTalkItemsType(FlatBufferBuilder builder, VectorOffset talkItemsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, talkItemsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateTalkItemsTypeVector(FlatBufferBuilder builder, ITalkItem_Union[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsTypeVectorBlock(FlatBufferBuilder builder, ITalkItem_Union[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ITalkItem_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<ITalkItem_Union> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ITalkItem_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ITalkItem_Union>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkItemsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTalkItems(FlatBufferBuilder builder, VectorOffset talkItemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, talkItemsOffset.Value, 0);
	}

	public static VectorOffset CreateTalkItemsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTalkOutline(FlatBufferBuilder builder, Offset<IShowTalkOutline> talkOutlineOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, talkOutlineOffset.Value, 0);
	}

	public static void AddSequenceDataAsset(FlatBufferBuilder builder, StringOffset sequenceDataAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sequenceDataAssetOffset.Value, 0);
	}

	public static void AddTalkFrameEvents(FlatBufferBuilder builder, VectorOffset talkFrameEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, talkFrameEventsOffset.Value, 0);
	}

	public static VectorOffset CreateTalkFrameEventsVector(FlatBufferBuilder builder, Offset<IShowTalkFrameEvent>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkFrameEventsVectorBlock(FlatBufferBuilder builder, Offset<IShowTalkFrameEvent>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTalkFrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkFrameEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTalkFrameEvent>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTalkFrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkFrameEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTalkFrameEvent>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkFrameEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTalkSequence(FlatBufferBuilder builder, VectorOffset talkSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, talkSequenceOffset.Value, 0);
	}

	public static VectorOffset CreateTalkSequenceVector(FlatBufferBuilder builder, Offset<IShowTalk_TalkSequenceRow>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkSequenceVectorBlock(FlatBufferBuilder builder, Offset<IShowTalk_TalkSequenceRow>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTalk_TalkSequenceRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkSequenceVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTalk_TalkSequenceRow>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTalk_TalkSequenceRow>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkSequenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTalk_TalkSequenceRow>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkSequenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSequenceNames(FlatBufferBuilder builder, VectorOffset sequenceNamesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, sequenceNamesOffset.Value, 0);
	}

	public static VectorOffset CreateSequenceNamesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceNamesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceNamesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceNamesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSequenceNamesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSequenceTransitions(FlatBufferBuilder builder, VectorOffset sequenceTransitionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, sequenceTransitionsOffset.Value, 0);
	}

	public static VectorOffset CreateSequenceTransitionsVector(FlatBufferBuilder builder, Offset<Record_Int_ITalkSequenceTransitions>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceTransitionsVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_ITalkSequenceTransitions>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_ITalkSequenceTransitions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceTransitionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_ITalkSequenceTransitions>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_ITalkSequenceTransitions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceTransitionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_ITalkSequenceTransitions>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSequenceTransitionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSaveFinalPos(FlatBufferBuilder builder, bool saveFinalPos)
	{
		builder.AddBool(9, saveFinalPos, false);
	}

	public static void AddSeqBlendAnim(FlatBufferBuilder builder, Offset<ISetBlendAnim> seqBlendAnimOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, seqBlendAnimOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IShowTalk> EndIShowTalk(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTalk>(builder.EndTable());
	}

	public IShowTalkT UnPack()
	{
		IShowTalkT showTalkT = new IShowTalkT();
		UnPackTo(showTalkT);
		return showTalkT;
	}

	public void UnPackTo(IShowTalkT _o)
	{
		_o.ResetCamera = ResetCamera;
		_o.TalkItems = new List<ITalkItem_UnionUnion>();
		for (int i = 0; i < TalkItemsLength; i++)
		{
			ITalkItem_UnionUnion talkItem_UnionUnion = new ITalkItem_UnionUnion();
			talkItem_UnionUnion.Type = TalkItemsType(i);
			switch (TalkItemsType(i))
			{
			case ITalkItem_Union.ITalkItem:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItem>(i).HasValue ? this.TalkItems<ITalkItem>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemDialog:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemDialog>(i).HasValue ? this.TalkItems<ITalkItemDialog>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemOption:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemOption>(i).HasValue ? this.TalkItems<ITalkItemOption>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemSystemOption:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemSystemOption>(i).HasValue ? this.TalkItems<ITalkItemSystemOption>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemCenterText:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemCenterText>(i).HasValue ? this.TalkItems<ITalkItemCenterText>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemQte:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemQte>(i).HasValue ? this.TalkItems<ITalkItemQte>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemNoTextItem:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemNoTextItem>(i).HasValue ? this.TalkItems<ITalkItemNoTextItem>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemPhoneMessage:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemPhoneMessage>(i).HasValue ? this.TalkItems<ITalkItemPhoneMessage>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgTalk:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgTalk>(i).HasValue ? this.TalkItems<ITalkItemAvgTalk>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgEnter:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgEnter>(i).HasValue ? this.TalkItems<ITalkItemAvgEnter>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgExit:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgExit>(i).HasValue ? this.TalkItems<ITalkItemAvgExit>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgOption:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgOption>(i).HasValue ? this.TalkItems<ITalkItemAvgOption>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgNarration:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgNarration>(i).HasValue ? this.TalkItems<ITalkItemAvgNarration>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemAvgCenterText:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemAvgCenterText>(i).HasValue ? this.TalkItems<ITalkItemAvgCenterText>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemVisualNovelTalk:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemVisualNovelTalk>(i).HasValue ? this.TalkItems<ITalkItemVisualNovelTalk>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemVisualNovelNoTextItem:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemVisualNovelNoTextItem>(i).HasValue ? this.TalkItems<ITalkItemVisualNovelNoTextItem>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemVisualNovelNarration:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemVisualNovelNarration>(i).HasValue ? this.TalkItems<ITalkItemVisualNovelNarration>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemVisualNovelOption:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemVisualNovelOption>(i).HasValue ? this.TalkItems<ITalkItemVisualNovelOption>(i).Value.UnPack() : null);
				break;
			case ITalkItem_Union.ITalkItemVisualNovelCenterText:
				talkItem_UnionUnion.Value = (this.TalkItems<ITalkItemVisualNovelCenterText>(i).HasValue ? this.TalkItems<ITalkItemVisualNovelCenterText>(i).Value.UnPack() : null);
				break;
			}
			_o.TalkItems.Add(talkItem_UnionUnion);
		}
		_o.TalkOutline = (TalkOutline.HasValue ? TalkOutline.Value.UnPack() : null);
		_o.SequenceDataAsset = SequenceDataAsset;
		_o.TalkFrameEvents = new List<IShowTalkFrameEventT>();
		for (int j = 0; j < TalkFrameEventsLength; j++)
		{
			_o.TalkFrameEvents.Add(TalkFrameEvents(j).HasValue ? TalkFrameEvents(j).Value.UnPack() : null);
		}
		_o.TalkSequence = new List<IShowTalk_TalkSequenceRowT>();
		for (int k = 0; k < TalkSequenceLength; k++)
		{
			_o.TalkSequence.Add(TalkSequence(k).HasValue ? TalkSequence(k).Value.UnPack() : null);
		}
		_o.SequenceNames = new List<string>();
		for (int l = 0; l < SequenceNamesLength; l++)
		{
			_o.SequenceNames.Add(SequenceNames(l));
		}
		_o.SequenceTransitions = new List<Record_Int_ITalkSequenceTransitionsT>();
		for (int m = 0; m < SequenceTransitionsLength; m++)
		{
			_o.SequenceTransitions.Add(SequenceTransitions(m).HasValue ? SequenceTransitions(m).Value.UnPack() : null);
		}
		_o.SaveFinalPos = SaveFinalPos;
		_o.SeqBlendAnim = (SeqBlendAnim.HasValue ? SeqBlendAnim.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IShowTalk> Pack(FlatBufferBuilder builder, IShowTalkT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset talkItems_typeOffset = default;
		if (_o.TalkItems != null)
		{
			ITalkItem_Union[] array = new ITalkItem_Union[_o.TalkItems.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.TalkItems[i].Type;
			}
			talkItems_typeOffset = CreateTalkItemsTypeVector(builder, array);
		}
		VectorOffset talkItemsOffset = default;
		if (_o.TalkItems != null)
		{
			int[] array2 = new int[_o.TalkItems.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ITalkItem_UnionUnion.Pack(builder, _o.TalkItems[j]);
			}
			talkItemsOffset = CreateTalkItemsVector(builder, array2);
		}
		Offset<IShowTalkOutline> talkOutlineOffset = ((_o.TalkOutline == null) ? default(Offset<IShowTalkOutline>) : IShowTalkOutline.Pack(builder, _o.TalkOutline));
		StringOffset sequenceDataAssetOffset = ((_o.SequenceDataAsset == null) ? default(StringOffset) : builder.CreateString(_o.SequenceDataAsset));
		VectorOffset talkFrameEventsOffset = default;
		if (_o.TalkFrameEvents != null)
		{
			Offset<IShowTalkFrameEvent>[] array3 = new Offset<IShowTalkFrameEvent>[_o.TalkFrameEvents.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IShowTalkFrameEvent.Pack(builder, _o.TalkFrameEvents[k]);
			}
			talkFrameEventsOffset = CreateTalkFrameEventsVector(builder, array3);
		}
		VectorOffset talkSequenceOffset = default;
		if (_o.TalkSequence != null)
		{
			Offset<IShowTalk_TalkSequenceRow>[] array4 = new Offset<IShowTalk_TalkSequenceRow>[_o.TalkSequence.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IShowTalk_TalkSequenceRow.Pack(builder, _o.TalkSequence[l]);
			}
			talkSequenceOffset = CreateTalkSequenceVector(builder, array4);
		}
		VectorOffset sequenceNamesOffset = default;
		if (_o.SequenceNames != null)
		{
			StringOffset[] array5 = new StringOffset[_o.SequenceNames.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = builder.CreateString(_o.SequenceNames[m]);
			}
			sequenceNamesOffset = CreateSequenceNamesVector(builder, array5);
		}
		VectorOffset sequenceTransitionsOffset = default;
		if (_o.SequenceTransitions != null)
		{
			Offset<Record_Int_ITalkSequenceTransitions>[] array6 = new Offset<Record_Int_ITalkSequenceTransitions>[_o.SequenceTransitions.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = Record_Int_ITalkSequenceTransitions.Pack(builder, _o.SequenceTransitions[n]);
			}
			sequenceTransitionsOffset = CreateSequenceTransitionsVector(builder, array6);
		}
		Offset<ISetBlendAnim> seqBlendAnimOffset = ((_o.SeqBlendAnim == null) ? default(Offset<ISetBlendAnim>) : ISetBlendAnim.Pack(builder, _o.SeqBlendAnim));
		return CreateIShowTalk(builder, _o.ResetCamera, talkItems_typeOffset, talkItemsOffset, talkOutlineOffset, sequenceDataAssetOffset, talkFrameEventsOffset, talkSequenceOffset, sequenceNamesOffset, sequenceTransitionsOffset, _o.SaveFinalPos, seqBlendAnimOffset, _o.NullMask);
	}
}
