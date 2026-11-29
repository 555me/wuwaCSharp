using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillMechascoutDrag : IFlatbufferObject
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

	public TMechascoutDragType DragTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TMechascoutDragType.NONE;
			}
			return (TMechascoutDragType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TriggerPointListLength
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

	public int FinishedActionsLength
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

	public static IExploreSkillMechascoutDrag GetRootAsIExploreSkillMechascoutDrag(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillMechascoutDrag(_bb, default);
	}

	public static IExploreSkillMechascoutDrag GetRootAsIExploreSkillMechascoutDrag(ByteBuffer _bb, IExploreSkillMechascoutDrag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillMechascoutDrag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DragType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechascoutDragInstant DragTypeAsIMechascoutDragInstant()
	{
		return this.DragType<IMechascoutDragInstant>().Value;
	}

	public IMechascoutDragLongPress DragTypeAsIMechascoutDragLongPress()
	{
		return this.DragType<IMechascoutDragLongPress>().Value;
	}

	public int TriggerPointList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTriggerPointListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetTriggerPointListArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public IActionInfo? FinishedActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExploreSkillMechascoutDrag> CreateIExploreSkillMechascoutDrag(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant, TMechascoutDragType DragType_type = TMechascoutDragType.NONE, int DragTypeOffset = 0, VectorOffset TriggerPointListOffset = default(VectorOffset), VectorOffset FinishedActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFinishedActions(builder, FinishedActionsOffset);
		AddTriggerPointList(builder, TriggerPointListOffset);
		AddDragType(builder, DragTypeOffset);
		AddNullMask(builder, NullMask);
		AddDragTypeType(builder, DragType_type);
		AddType(builder, Type);
		return EndIExploreSkillMechascoutDrag(builder);
	}

	public static void StartIExploreSkillMechascoutDrag(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDragTypeType(FlatBufferBuilder builder, TMechascoutDragType dragTypeType)
	{
		builder.AddByte(1, (byte)dragTypeType, (byte)0);
	}

	public static void AddDragType(FlatBufferBuilder builder, int dragTypeOffset)
	{
		builder.AddOffset(2, dragTypeOffset, 0);
	}

	public static void AddTriggerPointList(FlatBufferBuilder builder, VectorOffset triggerPointListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, triggerPointListOffset.Value, 0);
	}

	public static VectorOffset CreateTriggerPointListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerPointListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerPointListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTriggerPointListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTriggerPointListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishedActions(FlatBufferBuilder builder, VectorOffset finishedActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, finishedActionsOffset.Value, 0);
	}

	public static VectorOffset CreateFinishedActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinishedActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinishedActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IExploreSkillMechascoutDrag> EndIExploreSkillMechascoutDrag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillMechascoutDrag>(builder.EndTable());
	}

	public IExploreSkillMechascoutDragT UnPack()
	{
		IExploreSkillMechascoutDragT exploreSkillMechascoutDragT = new IExploreSkillMechascoutDragT();
		UnPackTo(exploreSkillMechascoutDragT);
		return exploreSkillMechascoutDragT;
	}

	public void UnPackTo(IExploreSkillMechascoutDragT _o)
	{
		_o.Type = Type;
		_o.DragType = new TMechascoutDragTypeUnion();
		_o.DragType.Type = DragTypeType;
		switch (DragTypeType)
		{
		case TMechascoutDragType.IMechascoutDragInstant:
			_o.DragType.Value = (this.DragType<IMechascoutDragInstant>().HasValue ? this.DragType<IMechascoutDragInstant>().Value.UnPack() : null);
			break;
		case TMechascoutDragType.IMechascoutDragLongPress:
			_o.DragType.Value = (this.DragType<IMechascoutDragLongPress>().HasValue ? this.DragType<IMechascoutDragLongPress>().Value.UnPack() : null);
			break;
		}
		_o.TriggerPointList = new List<int>();
		for (int i = 0; i < TriggerPointListLength; i++)
		{
			_o.TriggerPointList.Add(TriggerPointList(i));
		}
		_o.FinishedActions = new List<IActionInfoT>();
		for (int j = 0; j < FinishedActionsLength; j++)
		{
			_o.FinishedActions.Add(FinishedActions(j).HasValue ? FinishedActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExploreSkillMechascoutDrag> Pack(FlatBufferBuilder builder, IExploreSkillMechascoutDragT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMechascoutDragType dragType_type = ((_o.DragType != null) ? _o.DragType.Type : TMechascoutDragType.NONE);
		int dragTypeOffset = ((_o.DragType != null) ? TMechascoutDragTypeUnion.Pack(builder, _o.DragType) : 0);
		VectorOffset triggerPointListOffset = default;
		if (_o.TriggerPointList != null)
		{
			int[] data = _o.TriggerPointList.ToArray();
			triggerPointListOffset = CreateTriggerPointListVector(builder, data);
		}
		VectorOffset finishedActionsOffset = default;
		if (_o.FinishedActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.FinishedActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.FinishedActions[i]);
			}
			finishedActionsOffset = CreateFinishedActionsVector(builder, array);
		}
		return CreateIExploreSkillMechascoutDrag(builder, _o.Type, dragType_type, dragTypeOffset, triggerPointListOffset, finishedActionsOffset, _o.NullMask);
	}
}
