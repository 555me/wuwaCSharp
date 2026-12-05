using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILogicNodeOccupation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int OccupationsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string TidDesc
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

	public int ExitActionsLength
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

	public int ReenterActionsLength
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

	public int BanInteractEntitiesLength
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

	public bool ReclaimOccupationWhenEnter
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ILogicNodeOccupation GetRootAsILogicNodeOccupation(ByteBuffer _bb)
	{
		return GetRootAsILogicNodeOccupation(_bb, default);
	}

	public static ILogicNodeOccupation GetRootAsILogicNodeOccupation(ByteBuffer _bb, ILogicNodeOccupation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILogicNodeOccupation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Occupations(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTidDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidDescArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IActionInfo? ExitActions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ReenterActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int BanInteractEntities(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBanInteractEntitiesBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBanInteractEntitiesArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public static Offset<ILogicNodeOccupation> CreateILogicNodeOccupation(FlatBufferBuilder builder, VectorOffset OccupationsOffset = default(VectorOffset), StringOffset TidDescOffset = default(StringOffset), VectorOffset ExitActionsOffset = default(VectorOffset), VectorOffset ReenterActionsOffset = default(VectorOffset), VectorOffset BanInteractEntitiesOffset = default(VectorOffset), bool ReclaimOccupationWhenEnter = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddBanInteractEntities(builder, BanInteractEntitiesOffset);
		AddReenterActions(builder, ReenterActionsOffset);
		AddExitActions(builder, ExitActionsOffset);
		AddTidDesc(builder, TidDescOffset);
		AddOccupations(builder, OccupationsOffset);
		AddNullMask(builder, NullMask);
		AddReclaimOccupationWhenEnter(builder, ReclaimOccupationWhenEnter);
		return EndILogicNodeOccupation(builder);
	}

	public static void StartILogicNodeOccupation(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddOccupations(FlatBufferBuilder builder, VectorOffset occupationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, occupationsOffset.Value, 0);
	}

	public static VectorOffset CreateOccupationsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTidDesc(FlatBufferBuilder builder, StringOffset tidDescOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidDescOffset.Value, 0);
	}

	public static void AddExitActions(FlatBufferBuilder builder, VectorOffset exitActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exitActionsOffset.Value, 0);
	}

	public static VectorOffset CreateExitActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReenterActions(FlatBufferBuilder builder, VectorOffset reenterActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, reenterActionsOffset.Value, 0);
	}

	public static VectorOffset CreateReenterActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReenterActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReenterActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReenterActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReenterActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBanInteractEntities(FlatBufferBuilder builder, VectorOffset banInteractEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, banInteractEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateBanInteractEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBanInteractEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBanInteractEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBanInteractEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBanInteractEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReclaimOccupationWhenEnter(FlatBufferBuilder builder, bool reclaimOccupationWhenEnter)
	{
		builder.AddBool(5, reclaimOccupationWhenEnter, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ILogicNodeOccupation> EndILogicNodeOccupation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILogicNodeOccupation>(builder.EndTable());
	}

	public ILogicNodeOccupationT UnPack()
	{
		ILogicNodeOccupationT logicNodeOccupationT = new ILogicNodeOccupationT();
		UnPackTo(logicNodeOccupationT);
		return logicNodeOccupationT;
	}

	public void UnPackTo(ILogicNodeOccupationT _o)
	{
		_o.Occupations = new List<string>();
		for (int i = 0; i < OccupationsLength; i++)
		{
			_o.Occupations.Add(Occupations(i));
		}
		_o.TidDesc = TidDesc;
		_o.ExitActions = new List<IActionInfoT>();
		for (int j = 0; j < ExitActionsLength; j++)
		{
			_o.ExitActions.Add(ExitActions(j).HasValue ? ExitActions(j).Value.UnPack() : null);
		}
		_o.ReenterActions = new List<IActionInfoT>();
		for (int k = 0; k < ReenterActionsLength; k++)
		{
			_o.ReenterActions.Add(ReenterActions(k).HasValue ? ReenterActions(k).Value.UnPack() : null);
		}
		_o.BanInteractEntities = new List<int>();
		for (int l = 0; l < BanInteractEntitiesLength; l++)
		{
			_o.BanInteractEntities.Add(BanInteractEntities(l));
		}
		_o.ReclaimOccupationWhenEnter = ReclaimOccupationWhenEnter;
		_o.NullMask = NullMask;
	}

	public static Offset<ILogicNodeOccupation> Pack(FlatBufferBuilder builder, ILogicNodeOccupationT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset occupationsOffset = default;
		if (_o.Occupations != null)
		{
			StringOffset[] array = new StringOffset[_o.Occupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Occupations[i]);
			}
			occupationsOffset = CreateOccupationsVector(builder, array);
		}
		StringOffset tidDescOffset = ((_o.TidDesc == null) ? default(StringOffset) : builder.CreateString(_o.TidDesc));
		VectorOffset exitActionsOffset = default;
		if (_o.ExitActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.ExitActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.ExitActions[j]);
			}
			exitActionsOffset = CreateExitActionsVector(builder, array2);
		}
		VectorOffset reenterActionsOffset = default;
		if (_o.ReenterActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.ReenterActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.ReenterActions[k]);
			}
			reenterActionsOffset = CreateReenterActionsVector(builder, array3);
		}
		VectorOffset banInteractEntitiesOffset = default;
		if (_o.BanInteractEntities != null)
		{
			int[] data = _o.BanInteractEntities.ToArray();
			banInteractEntitiesOffset = CreateBanInteractEntitiesVector(builder, data);
		}
		return CreateILogicNodeOccupation(builder, occupationsOffset, tidDescOffset, exitActionsOffset, reenterActionsOffset, banInteractEntitiesOffset, _o.ReclaimOccupationWhenEnter, _o.NullMask);
	}
}
