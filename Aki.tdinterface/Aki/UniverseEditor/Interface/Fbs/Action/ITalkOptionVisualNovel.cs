using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionVisualNovel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return (ETalkOptionParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlotOptionId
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

	public int OptionPerformancesTypeLength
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

	public int OptionPerformancesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITalkOptionVisualNovelDoubleConfirm? DoubleConfirm
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITalkOptionVisualNovelDoubleConfirm).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITalkOptionVisualNovel GetRootAsITalkOptionVisualNovel(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionVisualNovel(_bb, default);
	}

	public static ITalkOptionVisualNovel GetRootAsITalkOptionVisualNovel(ByteBuffer _bb, ITalkOptionVisualNovel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionVisualNovel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TVisualNovelPerformance OptionPerformancesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TVisualNovelPerformance.NONE;
		}
		return (TVisualNovelPerformance)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVisualNovelPerformance> GetOptionPerformancesTypeBytes()
	{
		return __p.__vector_as_span<TVisualNovelPerformance>(8, 1);
	}

	public TVisualNovelPerformance[] GetOptionPerformancesTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVisualNovelPerformance[] array = new TVisualNovelPerformance[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVisualNovelPerformance)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? OptionPerformances<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITalkOptionVisualNovel> CreateITalkOptionVisualNovel(FlatBufferBuilder builder, ETalkOptionParamType Type = ETalkOptionParamType.QteSucceed, int PlotOptionId = 0, VectorOffset OptionPerformances_typeOffset = default(VectorOffset), VectorOffset OptionPerformancesOffset = default(VectorOffset), Offset<ITalkOptionVisualNovelDoubleConfirm> DoubleConfirmOffset = default(Offset<ITalkOptionVisualNovelDoubleConfirm>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDoubleConfirm(builder, DoubleConfirmOffset);
		AddOptionPerformances(builder, OptionPerformancesOffset);
		AddOptionPerformancesType(builder, OptionPerformances_typeOffset);
		AddPlotOptionId(builder, PlotOptionId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITalkOptionVisualNovel(builder);
	}

	public static void StartITalkOptionVisualNovel(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPlotOptionId(FlatBufferBuilder builder, int plotOptionId)
	{
		builder.AddInt(1, plotOptionId, 0);
	}

	public static void AddOptionPerformancesType(FlatBufferBuilder builder, VectorOffset optionPerformancesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, optionPerformancesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateOptionPerformancesTypeVector(FlatBufferBuilder builder, TVisualNovelPerformance[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesTypeVectorBlock(FlatBufferBuilder builder, TVisualNovelPerformance[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVisualNovelPerformance>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVisualNovelPerformance> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVisualNovelPerformance>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVisualNovelPerformance>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionPerformancesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddOptionPerformances(FlatBufferBuilder builder, VectorOffset optionPerformancesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, optionPerformancesOffset.Value, 0);
	}

	public static VectorOffset CreateOptionPerformancesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPerformancesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionPerformancesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDoubleConfirm(FlatBufferBuilder builder, Offset<ITalkOptionVisualNovelDoubleConfirm> doubleConfirmOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, doubleConfirmOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ITalkOptionVisualNovel> EndITalkOptionVisualNovel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionVisualNovel>(builder.EndTable());
	}

	public ITalkOptionVisualNovelT UnPack()
	{
		ITalkOptionVisualNovelT talkOptionVisualNovelT = new ITalkOptionVisualNovelT();
		UnPackTo(talkOptionVisualNovelT);
		return talkOptionVisualNovelT;
	}

	public void UnPackTo(ITalkOptionVisualNovelT _o)
	{
		_o.Type = Type;
		_o.PlotOptionId = PlotOptionId;
		_o.OptionPerformances = new List<TVisualNovelPerformanceUnion>();
		for (int i = 0; i < OptionPerformancesLength; i++)
		{
			TVisualNovelPerformanceUnion tVisualNovelPerformanceUnion = new TVisualNovelPerformanceUnion();
			tVisualNovelPerformanceUnion.Type = OptionPerformancesType(i);
			switch (OptionPerformancesType(i))
			{
			case TVisualNovelPerformance.IVisualNovelPerformanceActivityAction:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceActivityAction>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceActivityAction>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceBackgroundMove:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceBackgroundMove>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceBackgroundMove>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceCgMove:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceCgMove>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceCgMove>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceEnter:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceEnter>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceEnter>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceEnterBlackScreen:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceEnterBlackScreen>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceEnterBlackScreen>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceExit:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceExit>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceExit>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceLeaveBlackScreen:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceLeaveBlackScreen>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceLeaveBlackScreen>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceModifyRole:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceModifyRole>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceModifyRole>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceMove:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceMove>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceMove>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformancePlayScreenEffect:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformancePlayScreenEffect>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformancePlayScreenEffect>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformancePortraitEffect:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformancePortraitEffect>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformancePortraitEffect>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceRoleIntroduction:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceRoleIntroduction>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceRoleIntroduction>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceSendAudioEvent:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceSendAudioEvent>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceSendAudioEvent>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceStopScreenEffect:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceStopScreenEffect>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceStopScreenEffect>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceSwitchAudioState:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceSwitchAudioState>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceSwitchAudioState>(i).Value.UnPack() : null);
				break;
			case TVisualNovelPerformance.IVisualNovelPerformanceTransition:
				tVisualNovelPerformanceUnion.Value = (this.OptionPerformances<IVisualNovelPerformanceTransition>(i).HasValue ? this.OptionPerformances<IVisualNovelPerformanceTransition>(i).Value.UnPack() : null);
				break;
			}
			_o.OptionPerformances.Add(tVisualNovelPerformanceUnion);
		}
		_o.DoubleConfirm = (DoubleConfirm.HasValue ? DoubleConfirm.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITalkOptionVisualNovel> Pack(FlatBufferBuilder builder, ITalkOptionVisualNovelT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset optionPerformances_typeOffset = default;
		if (_o.OptionPerformances != null)
		{
			TVisualNovelPerformance[] array = new TVisualNovelPerformance[_o.OptionPerformances.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.OptionPerformances[i].Type;
			}
			optionPerformances_typeOffset = CreateOptionPerformancesTypeVector(builder, array);
		}
		VectorOffset optionPerformancesOffset = default;
		if (_o.OptionPerformances != null)
		{
			int[] array2 = new int[_o.OptionPerformances.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TVisualNovelPerformanceUnion.Pack(builder, _o.OptionPerformances[j]);
			}
			optionPerformancesOffset = CreateOptionPerformancesVector(builder, array2);
		}
		Offset<ITalkOptionVisualNovelDoubleConfirm> doubleConfirmOffset = ((_o.DoubleConfirm == null) ? default(Offset<ITalkOptionVisualNovelDoubleConfirm>) : ITalkOptionVisualNovelDoubleConfirm.Pack(builder, _o.DoubleConfirm));
		return CreateITalkOptionVisualNovel(builder, _o.Type, _o.PlotOptionId, optionPerformances_typeOffset, optionPerformancesOffset, doubleConfirmOffset, _o.NullMask);
	}
}
