using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishRollBlock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CenterEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InteractEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InteractTypesLength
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

	public int LaunchMethodTypeLength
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

	public int LaunchMethodLength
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

	public int RollBlockGroupId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RollBlockTemplateId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TVarRef CurrentDifficultyVarRefType
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef AllDifficultyCountVarRefType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnterActionsLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExitActionsLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CompleteActionsLength
	{
		get
		{
			int num = __p.__offset(34);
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
			int num = __p.__offset(36);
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

	public static IFinishRollBlock GetRootAsIFinishRollBlock(ByteBuffer _bb)
	{
		return GetRootAsIFinishRollBlock(_bb, default);
	}

	public static IFinishRollBlock GetRootAsIFinishRollBlock(ByteBuffer _bb, IFinishRollBlock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishRollBlock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ERollBlockInteractType InteractTypes(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return ERollBlockInteractType.Normal;
		}
		return (ERollBlockInteractType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ERollBlockInteractType> GetInteractTypesBytes()
	{
		return __p.__vector_as_span<ERollBlockInteractType>(12, 1);
	}

	public ERollBlockInteractType[] GetInteractTypesArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ERollBlockInteractType[] array = new ERollBlockInteractType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ERollBlockInteractType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TRollBlockLaunchMethod LaunchMethodType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return TRollBlockLaunchMethod.NONE;
		}
		return (TRollBlockLaunchMethod)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TRollBlockLaunchMethod> GetLaunchMethodTypeBytes()
	{
		return __p.__vector_as_span<TRollBlockLaunchMethod>(14, 1);
	}

	public TRollBlockLaunchMethod[] GetLaunchMethodTypeArray()
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TRollBlockLaunchMethod[] array = new TRollBlockLaunchMethod[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TRollBlockLaunchMethod)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? LaunchMethod<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? CurrentDifficultyVarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef CurrentDifficultyVarRefAsIConstVarRef()
	{
		return this.CurrentDifficultyVarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef CurrentDifficultyVarRefAsIGlobalVarRef()
	{
		return this.CurrentDifficultyVarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef CurrentDifficultyVarRefAsIOtherVarRef()
	{
		return this.CurrentDifficultyVarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef CurrentDifficultyVarRefAsISelfVarRef()
	{
		return this.CurrentDifficultyVarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef CurrentDifficultyVarRefAsISystemVarRef()
	{
		return this.CurrentDifficultyVarRef<ISystemVarRef>().Value;
	}

	public TTable? AllDifficultyCountVarRef<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef AllDifficultyCountVarRefAsIConstVarRef()
	{
		return this.AllDifficultyCountVarRef<IConstVarRef>().Value;
	}

	public IGlobalVarRef AllDifficultyCountVarRefAsIGlobalVarRef()
	{
		return this.AllDifficultyCountVarRef<IGlobalVarRef>().Value;
	}

	public IOtherVarRef AllDifficultyCountVarRefAsIOtherVarRef()
	{
		return this.AllDifficultyCountVarRef<IOtherVarRef>().Value;
	}

	public ISelfVarRef AllDifficultyCountVarRefAsISelfVarRef()
	{
		return this.AllDifficultyCountVarRef<ISelfVarRef>().Value;
	}

	public ISystemVarRef AllDifficultyCountVarRefAsISystemVarRef()
	{
		return this.AllDifficultyCountVarRef<ISystemVarRef>().Value;
	}

	public IActionInfo? EnterActions(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ExitActions(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? CompleteActions(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFinishRollBlock> CreateIFinishRollBlock(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int CenterEntityId = 0, int InteractEntityId = 0, VectorOffset InteractTypesOffset = default(VectorOffset), VectorOffset LaunchMethod_typeOffset = default(VectorOffset), VectorOffset LaunchMethodOffset = default(VectorOffset), int RollBlockGroupId = 0, int RollBlockTemplateId = 0, TVarRef CurrentDifficultyVarRef_type = TVarRef.NONE, int CurrentDifficultyVarRefOffset = 0, TVarRef AllDifficultyCountVarRef_type = TVarRef.NONE, int AllDifficultyCountVarRefOffset = 0, VectorOffset EnterActionsOffset = default(VectorOffset), VectorOffset ExitActionsOffset = default(VectorOffset), VectorOffset CompleteActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddCompleteActions(builder, CompleteActionsOffset);
		AddExitActions(builder, ExitActionsOffset);
		AddEnterActions(builder, EnterActionsOffset);
		AddAllDifficultyCountVarRef(builder, AllDifficultyCountVarRefOffset);
		AddCurrentDifficultyVarRef(builder, CurrentDifficultyVarRefOffset);
		AddRollBlockTemplateId(builder, RollBlockTemplateId);
		AddRollBlockGroupId(builder, RollBlockGroupId);
		AddLaunchMethod(builder, LaunchMethodOffset);
		AddLaunchMethodType(builder, LaunchMethod_typeOffset);
		AddInteractTypes(builder, InteractTypesOffset);
		AddInteractEntityId(builder, InteractEntityId);
		AddCenterEntityId(builder, CenterEntityId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddAllDifficultyCountVarRefType(builder, AllDifficultyCountVarRef_type);
		AddCurrentDifficultyVarRefType(builder, CurrentDifficultyVarRef_type);
		AddType(builder, Type);
		return EndIFinishRollBlock(builder);
	}

	public static void StartIFinishRollBlock(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddCenterEntityId(FlatBufferBuilder builder, int centerEntityId)
	{
		builder.AddInt(2, centerEntityId, 0);
	}

	public static void AddInteractEntityId(FlatBufferBuilder builder, int interactEntityId)
	{
		builder.AddInt(3, interactEntityId, 0);
	}

	public static void AddInteractTypes(FlatBufferBuilder builder, VectorOffset interactTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, interactTypesOffset.Value, 0);
	}

	public static VectorOffset CreateInteractTypesVector(FlatBufferBuilder builder, ERollBlockInteractType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractTypesVectorBlock(FlatBufferBuilder builder, ERollBlockInteractType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ERollBlockInteractType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<ERollBlockInteractType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ERollBlockInteractType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ERollBlockInteractType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddLaunchMethodType(FlatBufferBuilder builder, VectorOffset launchMethodTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, launchMethodTypeOffset.Value, 0);
	}

	public static VectorOffset CreateLaunchMethodTypeVector(FlatBufferBuilder builder, TRollBlockLaunchMethod[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodTypeVectorBlock(FlatBufferBuilder builder, TRollBlockLaunchMethod[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TRollBlockLaunchMethod>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TRollBlockLaunchMethod> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TRollBlockLaunchMethod>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TRollBlockLaunchMethod>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLaunchMethodTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddLaunchMethod(FlatBufferBuilder builder, VectorOffset launchMethodOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, launchMethodOffset.Value, 0);
	}

	public static VectorOffset CreateLaunchMethodVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLaunchMethodVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLaunchMethodVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRollBlockGroupId(FlatBufferBuilder builder, int rollBlockGroupId)
	{
		builder.AddInt(7, rollBlockGroupId, 0);
	}

	public static void AddRollBlockTemplateId(FlatBufferBuilder builder, int rollBlockTemplateId)
	{
		builder.AddInt(8, rollBlockTemplateId, 0);
	}

	public static void AddCurrentDifficultyVarRefType(FlatBufferBuilder builder, TVarRef currentDifficultyVarRefType)
	{
		builder.AddByte(9, (byte)currentDifficultyVarRefType, (byte)0);
	}

	public static void AddCurrentDifficultyVarRef(FlatBufferBuilder builder, int currentDifficultyVarRefOffset)
	{
		builder.AddOffset(10, currentDifficultyVarRefOffset, 0);
	}

	public static void AddAllDifficultyCountVarRefType(FlatBufferBuilder builder, TVarRef allDifficultyCountVarRefType)
	{
		builder.AddByte(11, (byte)allDifficultyCountVarRefType, (byte)0);
	}

	public static void AddAllDifficultyCountVarRef(FlatBufferBuilder builder, int allDifficultyCountVarRefOffset)
	{
		builder.AddOffset(12, allDifficultyCountVarRefOffset, 0);
	}

	public static void AddEnterActions(FlatBufferBuilder builder, VectorOffset enterActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, enterActionsOffset.Value, 0);
	}

	public static VectorOffset CreateEnterActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitActions(FlatBufferBuilder builder, VectorOffset exitActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, exitActionsOffset.Value, 0);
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

	public static void AddCompleteActions(FlatBufferBuilder builder, VectorOffset completeActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, completeActionsOffset.Value, 0);
	}

	public static VectorOffset CreateCompleteActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompleteActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCompleteActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(16, nullMask, (byte)0);
	}

	public static Offset<IFinishRollBlock> EndIFinishRollBlock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishRollBlock>(builder.EndTable());
	}

	public IFinishRollBlockT UnPack()
	{
		IFinishRollBlockT finishRollBlockT = new IFinishRollBlockT();
		UnPackTo(finishRollBlockT);
		return finishRollBlockT;
	}

	public void UnPackTo(IFinishRollBlockT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.CenterEntityId = CenterEntityId;
		_o.InteractEntityId = InteractEntityId;
		_o.InteractTypes = new List<ERollBlockInteractType>();
		for (int i = 0; i < InteractTypesLength; i++)
		{
			_o.InteractTypes.Add(InteractTypes(i));
		}
		_o.LaunchMethod = new List<TRollBlockLaunchMethodUnion>();
		for (int j = 0; j < LaunchMethodLength; j++)
		{
			TRollBlockLaunchMethodUnion tRollBlockLaunchMethodUnion = new TRollBlockLaunchMethodUnion();
			tRollBlockLaunchMethodUnion.Type = LaunchMethodType(j);
			switch (LaunchMethodType(j))
			{
			case TRollBlockLaunchMethod.IRollBlockLaunchMethodInteract:
				tRollBlockLaunchMethodUnion.Value = (this.LaunchMethod<IRollBlockLaunchMethodInteract>(j).HasValue ? this.LaunchMethod<IRollBlockLaunchMethodInteract>(j).Value.UnPack() : null);
				break;
			case TRollBlockLaunchMethod.IRollBlockLaunchMethodRange:
				tRollBlockLaunchMethodUnion.Value = (this.LaunchMethod<IRollBlockLaunchMethodRange>(j).HasValue ? this.LaunchMethod<IRollBlockLaunchMethodRange>(j).Value.UnPack() : null);
				break;
			}
			_o.LaunchMethod.Add(tRollBlockLaunchMethodUnion);
		}
		_o.RollBlockGroupId = RollBlockGroupId;
		_o.RollBlockTemplateId = RollBlockTemplateId;
		_o.CurrentDifficultyVarRef = new TVarRefUnion();
		_o.CurrentDifficultyVarRef.Type = CurrentDifficultyVarRefType;
		switch (CurrentDifficultyVarRefType)
		{
		case TVarRef.IConstVarRef:
			_o.CurrentDifficultyVarRef.Value = (this.CurrentDifficultyVarRef<IConstVarRef>().HasValue ? this.CurrentDifficultyVarRef<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.CurrentDifficultyVarRef.Value = (this.CurrentDifficultyVarRef<IGlobalVarRef>().HasValue ? this.CurrentDifficultyVarRef<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.CurrentDifficultyVarRef.Value = (this.CurrentDifficultyVarRef<IOtherVarRef>().HasValue ? this.CurrentDifficultyVarRef<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.CurrentDifficultyVarRef.Value = (this.CurrentDifficultyVarRef<ISelfVarRef>().HasValue ? this.CurrentDifficultyVarRef<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.CurrentDifficultyVarRef.Value = (this.CurrentDifficultyVarRef<ISystemVarRef>().HasValue ? this.CurrentDifficultyVarRef<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.AllDifficultyCountVarRef = new TVarRefUnion();
		_o.AllDifficultyCountVarRef.Type = AllDifficultyCountVarRefType;
		switch (AllDifficultyCountVarRefType)
		{
		case TVarRef.IConstVarRef:
			_o.AllDifficultyCountVarRef.Value = (this.AllDifficultyCountVarRef<IConstVarRef>().HasValue ? this.AllDifficultyCountVarRef<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.AllDifficultyCountVarRef.Value = (this.AllDifficultyCountVarRef<IGlobalVarRef>().HasValue ? this.AllDifficultyCountVarRef<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.AllDifficultyCountVarRef.Value = (this.AllDifficultyCountVarRef<IOtherVarRef>().HasValue ? this.AllDifficultyCountVarRef<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.AllDifficultyCountVarRef.Value = (this.AllDifficultyCountVarRef<ISelfVarRef>().HasValue ? this.AllDifficultyCountVarRef<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.AllDifficultyCountVarRef.Value = (this.AllDifficultyCountVarRef<ISystemVarRef>().HasValue ? this.AllDifficultyCountVarRef<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.EnterActions = new List<IActionInfoT>();
		for (int k = 0; k < EnterActionsLength; k++)
		{
			_o.EnterActions.Add(EnterActions(k).HasValue ? EnterActions(k).Value.UnPack() : null);
		}
		_o.ExitActions = new List<IActionInfoT>();
		for (int l = 0; l < ExitActionsLength; l++)
		{
			_o.ExitActions.Add(ExitActions(l).HasValue ? ExitActions(l).Value.UnPack() : null);
		}
		_o.CompleteActions = new List<IActionInfoT>();
		for (int m = 0; m < CompleteActionsLength; m++)
		{
			_o.CompleteActions.Add(CompleteActions(m).HasValue ? CompleteActions(m).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFinishRollBlock> Pack(FlatBufferBuilder builder, IFinishRollBlockT _o)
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
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		VectorOffset interactTypesOffset = default;
		if (_o.InteractTypes != null)
		{
			ERollBlockInteractType[] data = _o.InteractTypes.ToArray();
			interactTypesOffset = CreateInteractTypesVector(builder, data);
		}
		VectorOffset launchMethod_typeOffset = default;
		if (_o.LaunchMethod != null)
		{
			TRollBlockLaunchMethod[] array = new TRollBlockLaunchMethod[_o.LaunchMethod.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.LaunchMethod[i].Type;
			}
			launchMethod_typeOffset = CreateLaunchMethodTypeVector(builder, array);
		}
		VectorOffset launchMethodOffset = default;
		if (_o.LaunchMethod != null)
		{
			int[] array2 = new int[_o.LaunchMethod.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TRollBlockLaunchMethodUnion.Pack(builder, _o.LaunchMethod[j]);
			}
			launchMethodOffset = CreateLaunchMethodVector(builder, array2);
		}
		TVarRef currentDifficultyVarRef_type = ((_o.CurrentDifficultyVarRef != null) ? _o.CurrentDifficultyVarRef.Type : TVarRef.NONE);
		int currentDifficultyVarRefOffset = ((_o.CurrentDifficultyVarRef != null) ? TVarRefUnion.Pack(builder, _o.CurrentDifficultyVarRef) : 0);
		TVarRef allDifficultyCountVarRef_type = ((_o.AllDifficultyCountVarRef != null) ? _o.AllDifficultyCountVarRef.Type : TVarRef.NONE);
		int allDifficultyCountVarRefOffset = ((_o.AllDifficultyCountVarRef != null) ? TVarRefUnion.Pack(builder, _o.AllDifficultyCountVarRef) : 0);
		VectorOffset enterActionsOffset = default;
		if (_o.EnterActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.EnterActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.EnterActions[k]);
			}
			enterActionsOffset = CreateEnterActionsVector(builder, array3);
		}
		VectorOffset exitActionsOffset = default;
		if (_o.ExitActions != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.ExitActions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.ExitActions[l]);
			}
			exitActionsOffset = CreateExitActionsVector(builder, array4);
		}
		VectorOffset completeActionsOffset = default;
		if (_o.CompleteActions != null)
		{
			Offset<IActionInfo>[] array5 = new Offset<IActionInfo>[_o.CompleteActions.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IActionInfo.Pack(builder, _o.CompleteActions[m]);
			}
			completeActionsOffset = CreateCompleteActionsVector(builder, array5);
		}
		return CreateIFinishRollBlock(builder, _o.Type, preConditionsOffset, _o.CenterEntityId, _o.InteractEntityId, interactTypesOffset, launchMethod_typeOffset, launchMethodOffset, _o.RollBlockGroupId, _o.RollBlockTemplateId, currentDifficultyVarRef_type, currentDifficultyVarRefOffset, allDifficultyCountVarRef_type, allDifficultyCountVarRefOffset, enterActionsOffset, exitActionsOffset, completeActionsOffset, _o.NullMask);
	}
}
