using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IHideRangeInfo : IFlatbufferObject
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

	public int HideRangeEntitiesLength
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

	public int HideRangeLevelPlayLength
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

	public int ShowRangeEntitiesLength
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

	public int ShowRangeLevelPlayLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHideRangeInfo GetRootAsIHideRangeInfo(ByteBuffer _bb)
	{
		return GetRootAsIHideRangeInfo(_bb, default);
	}

	public static IHideRangeInfo GetRootAsIHideRangeInfo(ByteBuffer _bb, IHideRangeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideRangeInfo __assign(int _i, ByteBuffer _bb)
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

	public int HideRangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHideRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetHideRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public int HideRangeLevelPlay(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHideRangeLevelPlayBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetHideRangeLevelPlayArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int ShowRangeEntities(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetShowRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public int ShowRangeLevelPlay(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowRangeLevelPlayBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetShowRangeLevelPlayArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public static Offset<IHideRangeInfo> CreateIHideRangeInfo(FlatBufferBuilder builder, StringOffset PathOffset = default(StringOffset), VectorOffset HideRangeEntitiesOffset = default(VectorOffset), VectorOffset HideRangeLevelPlayOffset = default(VectorOffset), VectorOffset ShowRangeEntitiesOffset = default(VectorOffset), VectorOffset ShowRangeLevelPlayOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddShowRangeLevelPlay(builder, ShowRangeLevelPlayOffset);
		AddShowRangeEntities(builder, ShowRangeEntitiesOffset);
		AddHideRangeLevelPlay(builder, HideRangeLevelPlayOffset);
		AddHideRangeEntities(builder, HideRangeEntitiesOffset);
		AddPath(builder, PathOffset);
		return EndIHideRangeInfo(builder);
	}

	public static void StartIHideRangeInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pathOffset.Value, 0);
	}

	public static void AddHideRangeEntities(FlatBufferBuilder builder, VectorOffset hideRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hideRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateHideRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHideRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddHideRangeLevelPlay(FlatBufferBuilder builder, VectorOffset hideRangeLevelPlayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, hideRangeLevelPlayOffset.Value, 0);
	}

	public static VectorOffset CreateHideRangeLevelPlayVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeLevelPlayVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeLevelPlayVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeLevelPlayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHideRangeLevelPlayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddShowRangeEntities(FlatBufferBuilder builder, VectorOffset showRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, showRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateShowRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShowRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddShowRangeLevelPlay(FlatBufferBuilder builder, VectorOffset showRangeLevelPlayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, showRangeLevelPlayOffset.Value, 0);
	}

	public static VectorOffset CreateShowRangeLevelPlayVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeLevelPlayVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeLevelPlayVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowRangeLevelPlayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShowRangeLevelPlayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHideRangeInfo> EndIHideRangeInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideRangeInfo>(builder.EndTable());
	}

	public IHideRangeInfoT UnPack()
	{
		IHideRangeInfoT hideRangeInfoT = new IHideRangeInfoT();
		UnPackTo(hideRangeInfoT);
		return hideRangeInfoT;
	}

	public void UnPackTo(IHideRangeInfoT _o)
	{
		_o.Path = Path;
		_o.HideRangeEntities = new List<int>();
		for (int i = 0; i < HideRangeEntitiesLength; i++)
		{
			_o.HideRangeEntities.Add(HideRangeEntities(i));
		}
		_o.HideRangeLevelPlay = new List<int>();
		for (int j = 0; j < HideRangeLevelPlayLength; j++)
		{
			_o.HideRangeLevelPlay.Add(HideRangeLevelPlay(j));
		}
		_o.ShowRangeEntities = new List<int>();
		for (int k = 0; k < ShowRangeEntitiesLength; k++)
		{
			_o.ShowRangeEntities.Add(ShowRangeEntities(k));
		}
		_o.ShowRangeLevelPlay = new List<int>();
		for (int l = 0; l < ShowRangeLevelPlayLength; l++)
		{
			_o.ShowRangeLevelPlay.Add(ShowRangeLevelPlay(l));
		}
	}

	public static Offset<IHideRangeInfo> Pack(FlatBufferBuilder builder, IHideRangeInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		VectorOffset hideRangeEntitiesOffset = default;
		if (_o.HideRangeEntities != null)
		{
			int[] data = _o.HideRangeEntities.ToArray();
			hideRangeEntitiesOffset = CreateHideRangeEntitiesVector(builder, data);
		}
		VectorOffset hideRangeLevelPlayOffset = default;
		if (_o.HideRangeLevelPlay != null)
		{
			int[] data2 = _o.HideRangeLevelPlay.ToArray();
			hideRangeLevelPlayOffset = CreateHideRangeLevelPlayVector(builder, data2);
		}
		VectorOffset showRangeEntitiesOffset = default;
		if (_o.ShowRangeEntities != null)
		{
			int[] data3 = _o.ShowRangeEntities.ToArray();
			showRangeEntitiesOffset = CreateShowRangeEntitiesVector(builder, data3);
		}
		VectorOffset showRangeLevelPlayOffset = default;
		if (_o.ShowRangeLevelPlay != null)
		{
			int[] data4 = _o.ShowRangeLevelPlay.ToArray();
			showRangeLevelPlayOffset = CreateShowRangeLevelPlayVector(builder, data4);
		}
		return CreateIHideRangeInfo(builder, pathOffset, hideRangeEntitiesOffset, hideRangeLevelPlayOffset, showRangeEntitiesOffset, showRangeLevelPlayOffset);
	}
}
