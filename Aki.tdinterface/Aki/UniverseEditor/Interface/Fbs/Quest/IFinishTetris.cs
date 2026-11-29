using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishTetris : IFlatbufferObject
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

	public int OriginPosEntityId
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

	public TTetrisPlayMode PlayModeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TTetrisPlayMode.NONE;
			}
			return (TTetrisPlayMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETetrisDirection Direction
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ETetrisDirection.UpDown;
			}
			return (ETetrisDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float PrepareTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FallSpeed
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ITetrisIndexedBoard? PresetBlocks
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(ITetrisIndexedBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AvailableCombineBlocksLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TVarRef IsSuccessVarType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef IsInitializedVarType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(32);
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

	public static IFinishTetris GetRootAsIFinishTetris(ByteBuffer _bb)
	{
		return GetRootAsIFinishTetris(_bb, default);
	}

	public static IFinishTetris GetRootAsIFinishTetris(ByteBuffer _bb, IFinishTetris obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishTetris __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PlayMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITetrisPlayModeEndless PlayModeAsITetrisPlayModeEndless()
	{
		return this.PlayMode<ITetrisPlayModeEndless>().Value;
	}

	public ITetrisPlayModeMainLine PlayModeAsITetrisPlayModeMainLine()
	{
		return this.PlayMode<ITetrisPlayModeMainLine>().Value;
	}

	public ITetrisPlayModeNormal PlayModeAsITetrisPlayModeNormal()
	{
		return this.PlayMode<ITetrisPlayModeNormal>().Value;
	}

	public string AvailableCombineBlocks(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public TTable? IsSuccessVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsSuccessVarAsIConstVarRef()
	{
		return this.IsSuccessVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsSuccessVarAsIGlobalVarRef()
	{
		return this.IsSuccessVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsSuccessVarAsIOtherVarRef()
	{
		return this.IsSuccessVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsSuccessVarAsISelfVarRef()
	{
		return this.IsSuccessVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsSuccessVarAsISystemVarRef()
	{
		return this.IsSuccessVar<ISystemVarRef>().Value;
	}

	public TTable? IsInitializedVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef IsInitializedVarAsIConstVarRef()
	{
		return this.IsInitializedVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef IsInitializedVarAsIGlobalVarRef()
	{
		return this.IsInitializedVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef IsInitializedVarAsIOtherVarRef()
	{
		return this.IsInitializedVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef IsInitializedVarAsISelfVarRef()
	{
		return this.IsInitializedVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef IsInitializedVarAsISystemVarRef()
	{
		return this.IsInitializedVar<ISystemVarRef>().Value;
	}

	public static Offset<IFinishTetris> CreateIFinishTetris(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), int OriginPosEntityId = 0, TTetrisPlayMode PlayMode_type = TTetrisPlayMode.NONE, int PlayModeOffset = 0, ETetrisDirection Direction = ETetrisDirection.UpDown, float PrepareTime = 0f, float FallSpeed = 0f, Offset<ITetrisIndexedBoard> PresetBlocksOffset = default(Offset<ITetrisIndexedBoard>), VectorOffset AvailableCombineBlocksOffset = default(VectorOffset), TVarRef IsSuccessVar_type = TVarRef.NONE, int IsSuccessVarOffset = 0, TVarRef IsInitializedVar_type = TVarRef.NONE, int IsInitializedVarOffset = 0, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		AddIsInitializedVar(builder, IsInitializedVarOffset);
		AddIsSuccessVar(builder, IsSuccessVarOffset);
		AddAvailableCombineBlocks(builder, AvailableCombineBlocksOffset);
		AddPresetBlocks(builder, PresetBlocksOffset);
		AddFallSpeed(builder, FallSpeed);
		AddPrepareTime(builder, PrepareTime);
		AddPlayMode(builder, PlayModeOffset);
		AddOriginPosEntityId(builder, OriginPosEntityId);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddIsInitializedVarType(builder, IsInitializedVar_type);
		AddIsSuccessVarType(builder, IsSuccessVar_type);
		AddDirection(builder, Direction);
		AddPlayModeType(builder, PlayMode_type);
		AddType(builder, Type);
		return EndIFinishTetris(builder);
	}

	public static void StartIFinishTetris(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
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

	public static void AddOriginPosEntityId(FlatBufferBuilder builder, int originPosEntityId)
	{
		builder.AddInt(2, originPosEntityId, 0);
	}

	public static void AddPlayModeType(FlatBufferBuilder builder, TTetrisPlayMode playModeType)
	{
		builder.AddByte(3, (byte)playModeType, (byte)0);
	}

	public static void AddPlayMode(FlatBufferBuilder builder, int playModeOffset)
	{
		builder.AddOffset(4, playModeOffset, 0);
	}

	public static void AddDirection(FlatBufferBuilder builder, ETetrisDirection direction)
	{
		builder.AddByte(5, (byte)direction, (byte)0);
	}

	public static void AddPrepareTime(FlatBufferBuilder builder, float prepareTime)
	{
		builder.AddFloat(6, prepareTime, 0.0);
	}

	public static void AddFallSpeed(FlatBufferBuilder builder, float fallSpeed)
	{
		builder.AddFloat(7, fallSpeed, 0.0);
	}

	public static void AddPresetBlocks(FlatBufferBuilder builder, Offset<ITetrisIndexedBoard> presetBlocksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, presetBlocksOffset.Value, 0);
	}

	public static void AddAvailableCombineBlocks(FlatBufferBuilder builder, VectorOffset availableCombineBlocksOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, availableCombineBlocksOffset.Value, 0);
	}

	public static VectorOffset CreateAvailableCombineBlocksVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableCombineBlocksVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableCombineBlocksVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableCombineBlocksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAvailableCombineBlocksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsSuccessVarType(FlatBufferBuilder builder, TVarRef isSuccessVarType)
	{
		builder.AddByte(10, (byte)isSuccessVarType, (byte)0);
	}

	public static void AddIsSuccessVar(FlatBufferBuilder builder, int isSuccessVarOffset)
	{
		builder.AddOffset(11, isSuccessVarOffset, 0);
	}

	public static void AddIsInitializedVarType(FlatBufferBuilder builder, TVarRef isInitializedVarType)
	{
		builder.AddByte(12, (byte)isInitializedVarType, (byte)0);
	}

	public static void AddIsInitializedVar(FlatBufferBuilder builder, int isInitializedVarOffset)
	{
		builder.AddOffset(13, isInitializedVarOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(14, nullMask, (byte)0);
	}

	public static Offset<IFinishTetris> EndIFinishTetris(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishTetris>(builder.EndTable());
	}

	public IFinishTetrisT UnPack()
	{
		IFinishTetrisT finishTetrisT = new IFinishTetrisT();
		UnPackTo(finishTetrisT);
		return finishTetrisT;
	}

	public void UnPackTo(IFinishTetrisT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.OriginPosEntityId = OriginPosEntityId;
		_o.PlayMode = new TTetrisPlayModeUnion();
		_o.PlayMode.Type = PlayModeType;
		switch (PlayModeType)
		{
		case TTetrisPlayMode.ITetrisPlayModeEndless:
			_o.PlayMode.Value = (this.PlayMode<ITetrisPlayModeEndless>().HasValue ? this.PlayMode<ITetrisPlayModeEndless>().Value.UnPack() : null);
			break;
		case TTetrisPlayMode.ITetrisPlayModeMainLine:
			_o.PlayMode.Value = (this.PlayMode<ITetrisPlayModeMainLine>().HasValue ? this.PlayMode<ITetrisPlayModeMainLine>().Value.UnPack() : null);
			break;
		case TTetrisPlayMode.ITetrisPlayModeNormal:
			_o.PlayMode.Value = (this.PlayMode<ITetrisPlayModeNormal>().HasValue ? this.PlayMode<ITetrisPlayModeNormal>().Value.UnPack() : null);
			break;
		}
		_o.Direction = Direction;
		_o.PrepareTime = PrepareTime;
		_o.FallSpeed = FallSpeed;
		_o.PresetBlocks = (PresetBlocks.HasValue ? PresetBlocks.Value.UnPack() : null);
		_o.AvailableCombineBlocks = new List<string>();
		for (int i = 0; i < AvailableCombineBlocksLength; i++)
		{
			_o.AvailableCombineBlocks.Add(AvailableCombineBlocks(i));
		}
		_o.IsSuccessVar = new TVarRefUnion();
		_o.IsSuccessVar.Type = IsSuccessVarType;
		switch (IsSuccessVarType)
		{
		case TVarRef.IConstVarRef:
			_o.IsSuccessVar.Value = (this.IsSuccessVar<IConstVarRef>().HasValue ? this.IsSuccessVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.IsSuccessVar.Value = (this.IsSuccessVar<IGlobalVarRef>().HasValue ? this.IsSuccessVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.IsSuccessVar.Value = (this.IsSuccessVar<IOtherVarRef>().HasValue ? this.IsSuccessVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.IsSuccessVar.Value = (this.IsSuccessVar<ISelfVarRef>().HasValue ? this.IsSuccessVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.IsSuccessVar.Value = (this.IsSuccessVar<ISystemVarRef>().HasValue ? this.IsSuccessVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.IsInitializedVar = new TVarRefUnion();
		_o.IsInitializedVar.Type = IsInitializedVarType;
		switch (IsInitializedVarType)
		{
		case TVarRef.IConstVarRef:
			_o.IsInitializedVar.Value = (this.IsInitializedVar<IConstVarRef>().HasValue ? this.IsInitializedVar<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.IsInitializedVar.Value = (this.IsInitializedVar<IGlobalVarRef>().HasValue ? this.IsInitializedVar<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.IsInitializedVar.Value = (this.IsInitializedVar<IOtherVarRef>().HasValue ? this.IsInitializedVar<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.IsInitializedVar.Value = (this.IsInitializedVar<ISelfVarRef>().HasValue ? this.IsInitializedVar<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.IsInitializedVar.Value = (this.IsInitializedVar<ISystemVarRef>().HasValue ? this.IsInitializedVar<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFinishTetris> Pack(FlatBufferBuilder builder, IFinishTetrisT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TTetrisPlayMode playMode_type = ((_o.PlayMode != null) ? _o.PlayMode.Type : TTetrisPlayMode.NONE);
		int playModeOffset = ((_o.PlayMode != null) ? TTetrisPlayModeUnion.Pack(builder, _o.PlayMode) : 0);
		Offset<ITetrisIndexedBoard> presetBlocksOffset = ((_o.PresetBlocks == null) ? default(Offset<ITetrisIndexedBoard>) : ITetrisIndexedBoard.Pack(builder, _o.PresetBlocks));
		VectorOffset availableCombineBlocksOffset = default;
		if (_o.AvailableCombineBlocks != null)
		{
			StringOffset[] array = new StringOffset[_o.AvailableCombineBlocks.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.AvailableCombineBlocks[i]);
			}
			availableCombineBlocksOffset = CreateAvailableCombineBlocksVector(builder, array);
		}
		TVarRef isSuccessVar_type = ((_o.IsSuccessVar != null) ? _o.IsSuccessVar.Type : TVarRef.NONE);
		int isSuccessVarOffset = ((_o.IsSuccessVar != null) ? TVarRefUnion.Pack(builder, _o.IsSuccessVar) : 0);
		TVarRef isInitializedVar_type = ((_o.IsInitializedVar != null) ? _o.IsInitializedVar.Type : TVarRef.NONE);
		int isInitializedVarOffset = ((_o.IsInitializedVar != null) ? TVarRefUnion.Pack(builder, _o.IsInitializedVar) : 0);
		return CreateIFinishTetris(builder, _o.Type, preConditionsOffset, _o.OriginPosEntityId, playMode_type, playModeOffset, _o.Direction, _o.PrepareTime, _o.FallSpeed, presetBlocksOffset, availableCombineBlocksOffset, isSuccessVar_type, isSuccessVarOffset, isInitializedVar_type, isInitializedVarOffset, _o.NullMask);
	}
}
