using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillGraffitiPuzzle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointPairsLength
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

	public float AlignDuration
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int HighlightEntityIdsLength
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

	public int HighlightTag
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActionsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillGraffitiPuzzle GetRootAsIExploreSkillGraffitiPuzzle(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillGraffitiPuzzle(_bb, default);
	}

	public static IExploreSkillGraffitiPuzzle GetRootAsIExploreSkillGraffitiPuzzle(ByteBuffer _bb, IExploreSkillGraffitiPuzzle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillGraffitiPuzzle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGraffitiPointPair? PointPairs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IGraffitiPointPair).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int HighlightEntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHighlightEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetHighlightEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExploreSkillGraffitiPuzzle> CreateIExploreSkillGraffitiPuzzle(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, VectorOffset PointPairsOffset = default(VectorOffset), float AlignDuration = 0f, VectorOffset HighlightEntityIdsOffset = default(VectorOffset), int HighlightTag = 0, VectorOffset ActionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddActions(builder, ActionsOffset);
		AddHighlightTag(builder, HighlightTag);
		AddHighlightEntityIds(builder, HighlightEntityIdsOffset);
		AddAlignDuration(builder, AlignDuration);
		AddPointPairs(builder, PointPairsOffset);
		AddType(builder, Type);
		return EndIExploreSkillGraffitiPuzzle(builder);
	}

	public static void StartIExploreSkillGraffitiPuzzle(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPointPairs(FlatBufferBuilder builder, VectorOffset pointPairsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointPairsOffset.Value, 0);
	}

	public static VectorOffset CreatePointPairsVector(FlatBufferBuilder builder, Offset<IGraffitiPointPair>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointPairsVectorBlock(FlatBufferBuilder builder, Offset<IGraffitiPointPair>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGraffitiPointPair>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointPairsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGraffitiPointPair>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGraffitiPointPair>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointPairsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGraffitiPointPair>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointPairsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAlignDuration(FlatBufferBuilder builder, float alignDuration)
	{
		builder.AddFloat(2, alignDuration, 0.0);
	}

	public static void AddHighlightEntityIds(FlatBufferBuilder builder, VectorOffset highlightEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, highlightEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateHighlightEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHighlightEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHighlightEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHighlightEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHighlightEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddHighlightTag(FlatBufferBuilder builder, int highlightTag)
	{
		builder.AddInt(4, highlightTag, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IExploreSkillGraffitiPuzzle> EndIExploreSkillGraffitiPuzzle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillGraffitiPuzzle>(builder.EndTable());
	}

	public IExploreSkillGraffitiPuzzleT UnPack()
	{
		IExploreSkillGraffitiPuzzleT exploreSkillGraffitiPuzzleT = new IExploreSkillGraffitiPuzzleT();
		UnPackTo(exploreSkillGraffitiPuzzleT);
		return exploreSkillGraffitiPuzzleT;
	}

	public void UnPackTo(IExploreSkillGraffitiPuzzleT _o)
	{
		_o.Type = Type;
		_o.PointPairs = new List<IGraffitiPointPairT>();
		for (int i = 0; i < PointPairsLength; i++)
		{
			_o.PointPairs.Add(PointPairs(i).HasValue ? PointPairs(i).Value.UnPack() : null);
		}
		_o.AlignDuration = AlignDuration;
		_o.HighlightEntityIds = new List<int>();
		for (int j = 0; j < HighlightEntityIdsLength; j++)
		{
			_o.HighlightEntityIds.Add(HighlightEntityIds(j));
		}
		_o.HighlightTag = HighlightTag;
		_o.Actions = new List<IActionInfoT>();
		for (int k = 0; k < ActionsLength; k++)
		{
			_o.Actions.Add(Actions(k).HasValue ? Actions(k).Value.UnPack() : null);
		}
	}

	public static Offset<IExploreSkillGraffitiPuzzle> Pack(FlatBufferBuilder builder, IExploreSkillGraffitiPuzzleT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pointPairsOffset = default;
		if (_o.PointPairs != null)
		{
			Offset<IGraffitiPointPair>[] array = new Offset<IGraffitiPointPair>[_o.PointPairs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IGraffitiPointPair.Pack(builder, _o.PointPairs[i]);
			}
			pointPairsOffset = CreatePointPairsVector(builder, array);
		}
		VectorOffset highlightEntityIdsOffset = default;
		if (_o.HighlightEntityIds != null)
		{
			int[] data = _o.HighlightEntityIds.ToArray();
			highlightEntityIdsOffset = CreateHighlightEntityIdsVector(builder, data);
		}
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.Actions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.Actions[j]);
			}
			actionsOffset = CreateActionsVector(builder, array2);
		}
		return CreateIExploreSkillGraffitiPuzzle(builder, _o.Type, pointPairsOffset, _o.AlignDuration, highlightEntityIdsOffset, _o.HighlightTag, actionsOffset);
	}
}
