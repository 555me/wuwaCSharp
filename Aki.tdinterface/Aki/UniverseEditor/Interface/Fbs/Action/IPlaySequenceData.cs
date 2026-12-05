using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlaySequenceData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Path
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

	public bool ResetCamera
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

	public bool KeepCamera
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

	public bool PreLoadRenderAssets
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

	public int FrameEventsLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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

	public static IPlaySequenceData GetRootAsIPlaySequenceData(ByteBuffer _bb)
	{
		return GetRootAsIPlaySequenceData(_bb, default);
	}

	public static IPlaySequenceData GetRootAsIPlaySequenceData(ByteBuffer _bb, IPlaySequenceData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlaySequenceData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ISequenceFrameEvent? FrameEvents(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ISequenceFrameEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlaySequenceData> CreateIPlaySequenceData(FlatBufferBuilder builder, StringOffset PathOffset = default(StringOffset), bool ResetCamera = false, bool KeepCamera = false, bool PreLoadRenderAssets = false, VectorOffset FrameEventsOffset = default(VectorOffset), bool SaveFinalPos = false, Offset<ISetBlendAnim> SeqBlendAnimOffset = default(Offset<ISetBlendAnim>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddSeqBlendAnim(builder, SeqBlendAnimOffset);
		AddFrameEvents(builder, FrameEventsOffset);
		AddPath(builder, PathOffset);
		AddNullMask(builder, NullMask);
		AddSaveFinalPos(builder, SaveFinalPos);
		AddPreLoadRenderAssets(builder, PreLoadRenderAssets);
		AddKeepCamera(builder, KeepCamera);
		AddResetCamera(builder, ResetCamera);
		return EndIPlaySequenceData(builder);
	}

	public static void StartIPlaySequenceData(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pathOffset.Value, 0);
	}

	public static void AddResetCamera(FlatBufferBuilder builder, bool resetCamera)
	{
		builder.AddBool(1, resetCamera, false);
	}

	public static void AddKeepCamera(FlatBufferBuilder builder, bool keepCamera)
	{
		builder.AddBool(2, keepCamera, false);
	}

	public static void AddPreLoadRenderAssets(FlatBufferBuilder builder, bool preLoadRenderAssets)
	{
		builder.AddBool(3, preLoadRenderAssets, false);
	}

	public static void AddFrameEvents(FlatBufferBuilder builder, VectorOffset frameEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, frameEventsOffset.Value, 0);
	}

	public static VectorOffset CreateFrameEventsVector(FlatBufferBuilder builder, Offset<ISequenceFrameEvent>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFrameEventsVectorBlock(FlatBufferBuilder builder, Offset<ISequenceFrameEvent>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISequenceFrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFrameEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISequenceFrameEvent>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISequenceFrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFrameEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISequenceFrameEvent>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFrameEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSaveFinalPos(FlatBufferBuilder builder, bool saveFinalPos)
	{
		builder.AddBool(5, saveFinalPos, false);
	}

	public static void AddSeqBlendAnim(FlatBufferBuilder builder, Offset<ISetBlendAnim> seqBlendAnimOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, seqBlendAnimOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IPlaySequenceData> EndIPlaySequenceData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlaySequenceData>(builder.EndTable());
	}

	public IPlaySequenceDataT UnPack()
	{
		IPlaySequenceDataT playSequenceDataT = new IPlaySequenceDataT();
		UnPackTo(playSequenceDataT);
		return playSequenceDataT;
	}

	public void UnPackTo(IPlaySequenceDataT _o)
	{
		_o.Path = Path;
		_o.ResetCamera = ResetCamera;
		_o.KeepCamera = KeepCamera;
		_o.PreLoadRenderAssets = PreLoadRenderAssets;
		_o.FrameEvents = new List<ISequenceFrameEventT>();
		for (int i = 0; i < FrameEventsLength; i++)
		{
			_o.FrameEvents.Add(FrameEvents(i).HasValue ? FrameEvents(i).Value.UnPack() : null);
		}
		_o.SaveFinalPos = SaveFinalPos;
		_o.SeqBlendAnim = (SeqBlendAnim.HasValue ? SeqBlendAnim.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPlaySequenceData> Pack(FlatBufferBuilder builder, IPlaySequenceDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		VectorOffset frameEventsOffset = default;
		if (_o.FrameEvents != null)
		{
			Offset<ISequenceFrameEvent>[] array = new Offset<ISequenceFrameEvent>[_o.FrameEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISequenceFrameEvent.Pack(builder, _o.FrameEvents[i]);
			}
			frameEventsOffset = CreateFrameEventsVector(builder, array);
		}
		Offset<ISetBlendAnim> seqBlendAnimOffset = ((_o.SeqBlendAnim == null) ? default(Offset<ISetBlendAnim>) : ISetBlendAnim.Pack(builder, _o.SeqBlendAnim));
		return CreateIPlaySequenceData(builder, pathOffset, _o.ResetCamera, _o.KeepCamera, _o.PreLoadRenderAssets, frameEventsOffset, _o.SaveFinalPos, seqBlendAnimOffset, _o.NullMask);
	}
}
