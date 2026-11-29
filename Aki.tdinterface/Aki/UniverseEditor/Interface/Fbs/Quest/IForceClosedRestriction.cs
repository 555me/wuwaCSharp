using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IForceClosedRestriction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? RangeCenter
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RangeRadius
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

	public int RangeEntitiesLength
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

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosA? FailedReturnPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(Aki.UniverseEditor.Interface.Fbs.Action.IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FailedReturnPosEntityId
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

	public int AllowDungeonListLength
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

	public bool OnlyFailOnceOutsideDungeon
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IForceClosedRestriction GetRootAsIForceClosedRestriction(ByteBuffer _bb)
	{
		return GetRootAsIForceClosedRestriction(_bb, default);
	}

	public static IForceClosedRestriction GetRootAsIForceClosedRestriction(ByteBuffer _bb, IForceClosedRestriction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IForceClosedRestriction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int AllowDungeonList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAllowDungeonListBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetAllowDungeonListArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public static Offset<IForceClosedRestriction> CreateIForceClosedRestriction(FlatBufferBuilder builder, Offset<IVectorInfo> RangeCenterOffset = default(Offset<IVectorInfo>), int RangeRadius = 0, VectorOffset RangeEntitiesOffset = default(VectorOffset), Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> FailedReturnPosOffset = default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>), int FailedReturnPosEntityId = 0, VectorOffset AllowDungeonListOffset = default(VectorOffset), bool OnlyFailOnceOutsideDungeon = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddAllowDungeonList(builder, AllowDungeonListOffset);
		AddFailedReturnPosEntityId(builder, FailedReturnPosEntityId);
		AddFailedReturnPos(builder, FailedReturnPosOffset);
		AddRangeEntities(builder, RangeEntitiesOffset);
		AddRangeRadius(builder, RangeRadius);
		AddRangeCenter(builder, RangeCenterOffset);
		AddNullMask(builder, NullMask);
		AddOnlyFailOnceOutsideDungeon(builder, OnlyFailOnceOutsideDungeon);
		return EndIForceClosedRestriction(builder);
	}

	public static void StartIForceClosedRestriction(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddRangeCenter(FlatBufferBuilder builder, Offset<IVectorInfo> rangeCenterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rangeCenterOffset.Value, 0);
	}

	public static void AddRangeRadius(FlatBufferBuilder builder, int rangeRadius)
	{
		builder.AddInt(1, rangeRadius, 0);
	}

	public static void AddRangeEntities(FlatBufferBuilder builder, VectorOffset rangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFailedReturnPos(FlatBufferBuilder builder, Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> failedReturnPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, failedReturnPosOffset.Value, 0);
	}

	public static void AddFailedReturnPosEntityId(FlatBufferBuilder builder, int failedReturnPosEntityId)
	{
		builder.AddInt(4, failedReturnPosEntityId, 0);
	}

	public static void AddAllowDungeonList(FlatBufferBuilder builder, VectorOffset allowDungeonListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, allowDungeonListOffset.Value, 0);
	}

	public static VectorOffset CreateAllowDungeonListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAllowDungeonListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllowDungeonListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllowDungeonListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAllowDungeonListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnlyFailOnceOutsideDungeon(FlatBufferBuilder builder, bool onlyFailOnceOutsideDungeon)
	{
		builder.AddBool(6, onlyFailOnceOutsideDungeon, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IForceClosedRestriction> EndIForceClosedRestriction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IForceClosedRestriction>(builder.EndTable());
	}

	public IForceClosedRestrictionT UnPack()
	{
		IForceClosedRestrictionT forceClosedRestrictionT = new IForceClosedRestrictionT();
		UnPackTo(forceClosedRestrictionT);
		return forceClosedRestrictionT;
	}

	public void UnPackTo(IForceClosedRestrictionT _o)
	{
		_o.RangeCenter = (RangeCenter.HasValue ? RangeCenter.Value.UnPack() : null);
		_o.RangeRadius = RangeRadius;
		_o.RangeEntities = new List<int>();
		for (int i = 0; i < RangeEntitiesLength; i++)
		{
			_o.RangeEntities.Add(RangeEntities(i));
		}
		_o.FailedReturnPos = (FailedReturnPos.HasValue ? FailedReturnPos.Value.UnPack() : null);
		_o.FailedReturnPosEntityId = FailedReturnPosEntityId;
		_o.AllowDungeonList = new List<int>();
		for (int j = 0; j < AllowDungeonListLength; j++)
		{
			_o.AllowDungeonList.Add(AllowDungeonList(j));
		}
		_o.OnlyFailOnceOutsideDungeon = OnlyFailOnceOutsideDungeon;
		_o.NullMask = NullMask;
	}

	public static Offset<IForceClosedRestriction> Pack(FlatBufferBuilder builder, IForceClosedRestrictionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> rangeCenterOffset = ((_o.RangeCenter == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RangeCenter));
		VectorOffset rangeEntitiesOffset = default;
		if (_o.RangeEntities != null)
		{
			int[] data = _o.RangeEntities.ToArray();
			rangeEntitiesOffset = CreateRangeEntitiesVector(builder, data);
		}
		Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA> failedReturnPosOffset = ((_o.FailedReturnPos == null) ? default(Offset<Aki.UniverseEditor.Interface.Fbs.Action.IPosA>) : Aki.UniverseEditor.Interface.Fbs.Action.IPosA.Pack(builder, _o.FailedReturnPos));
		VectorOffset allowDungeonListOffset = default;
		if (_o.AllowDungeonList != null)
		{
			int[] data2 = _o.AllowDungeonList.ToArray();
			allowDungeonListOffset = CreateAllowDungeonListVector(builder, data2);
		}
		return CreateIForceClosedRestriction(builder, rangeCenterOffset, _o.RangeRadius, rangeEntitiesOffset, failedReturnPosOffset, _o.FailedReturnPosEntityId, allowDungeonListOffset, _o.OnlyFailOnceOutsideDungeon, _o.NullMask);
	}
}
