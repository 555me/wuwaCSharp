using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleUiType UiType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleUiType.Task;
			}
			return (EQuestScheduleUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuestScheduleMainTitle? MainTitle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestScheduleMainTitle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SubTitlesLength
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

	public ITrackTarget? TrackTarget
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayTrackRadius? TrackRadius
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayTrackRadius).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestScheduleConfig GetRootAsIQuestScheduleConfig(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleConfig(_bb, default);
	}

	public static IQuestScheduleConfig GetRootAsIQuestScheduleConfig(ByteBuffer _bb, IQuestScheduleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IQuestScheduleSubTitle? SubTitles(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IQuestScheduleSubTitle).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IQuestScheduleConfig> CreateIQuestScheduleConfig(FlatBufferBuilder builder, EQuestScheduleUiType UiType = EQuestScheduleUiType.Task, Offset<IQuestScheduleMainTitle> MainTitleOffset = default(Offset<IQuestScheduleMainTitle>), VectorOffset SubTitlesOffset = default(VectorOffset), Offset<ITrackTarget> TrackTargetOffset = default(Offset<ITrackTarget>), Offset<ILevelPlayTrackRadius> TrackRadiusOffset = default(Offset<ILevelPlayTrackRadius>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTrackRadius(builder, TrackRadiusOffset);
		AddTrackTarget(builder, TrackTargetOffset);
		AddSubTitles(builder, SubTitlesOffset);
		AddMainTitle(builder, MainTitleOffset);
		AddUiType(builder, UiType);
		return EndIQuestScheduleConfig(builder);
	}

	public static void StartIQuestScheduleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddUiType(FlatBufferBuilder builder, EQuestScheduleUiType uiType)
	{
		builder.AddByte(0, (byte)uiType, (byte)0);
	}

	public static void AddMainTitle(FlatBufferBuilder builder, Offset<IQuestScheduleMainTitle> mainTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mainTitleOffset.Value, 0);
	}

	public static void AddSubTitles(FlatBufferBuilder builder, VectorOffset subTitlesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, subTitlesOffset.Value, 0);
	}

	public static VectorOffset CreateSubTitlesVector(FlatBufferBuilder builder, Offset<IQuestScheduleSubTitle>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, Offset<IQuestScheduleSubTitle>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IQuestScheduleSubTitle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IQuestScheduleSubTitle>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IQuestScheduleSubTitle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSubTitlesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IQuestScheduleSubTitle>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSubTitlesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTrackTarget(FlatBufferBuilder builder, Offset<ITrackTarget> trackTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, trackTargetOffset.Value, 0);
	}

	public static void AddTrackRadius(FlatBufferBuilder builder, Offset<ILevelPlayTrackRadius> trackRadiusOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, trackRadiusOffset.Value, 0);
	}

	public static Offset<IQuestScheduleConfig> EndIQuestScheduleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleConfig>(builder.EndTable());
	}

	public IQuestScheduleConfigT UnPack()
	{
		IQuestScheduleConfigT questScheduleConfigT = new IQuestScheduleConfigT();
		UnPackTo(questScheduleConfigT);
		return questScheduleConfigT;
	}

	public void UnPackTo(IQuestScheduleConfigT _o)
	{
		_o.UiType = UiType;
		_o.MainTitle = (MainTitle.HasValue ? MainTitle.Value.UnPack() : null);
		_o.SubTitles = new List<IQuestScheduleSubTitleT>();
		for (int i = 0; i < SubTitlesLength; i++)
		{
			_o.SubTitles.Add(SubTitles(i).HasValue ? SubTitles(i).Value.UnPack() : null);
		}
		_o.TrackTarget = (TrackTarget.HasValue ? TrackTarget.Value.UnPack() : null);
		_o.TrackRadius = (TrackRadius.HasValue ? TrackRadius.Value.UnPack() : null);
	}

	public static Offset<IQuestScheduleConfig> Pack(FlatBufferBuilder builder, IQuestScheduleConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IQuestScheduleMainTitle> mainTitleOffset = ((_o.MainTitle == null) ? default(Offset<IQuestScheduleMainTitle>) : IQuestScheduleMainTitle.Pack(builder, _o.MainTitle));
		VectorOffset subTitlesOffset = default;
		if (_o.SubTitles != null)
		{
			Offset<IQuestScheduleSubTitle>[] array = new Offset<IQuestScheduleSubTitle>[_o.SubTitles.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IQuestScheduleSubTitle.Pack(builder, _o.SubTitles[i]);
			}
			subTitlesOffset = CreateSubTitlesVector(builder, array);
		}
		Offset<ITrackTarget> trackTargetOffset = ((_o.TrackTarget == null) ? default(Offset<ITrackTarget>) : ITrackTarget.Pack(builder, _o.TrackTarget));
		Offset<ILevelPlayTrackRadius> trackRadiusOffset = ((_o.TrackRadius == null) ? default(Offset<ILevelPlayTrackRadius>) : ILevelPlayTrackRadius.Pack(builder, _o.TrackRadius));
		return CreateIQuestScheduleConfig(builder, _o.UiType, mainTitleOffset, subTitlesOffset, trackTargetOffset, trackRadiusOffset);
	}
}
