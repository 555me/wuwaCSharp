using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int AiId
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

	public IPatrol? Patrol
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPatrol).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInitState InitStateType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TInitState.NONE;
			}
			return (TInitState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CenterPoint
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitBlackBoardTypeLength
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

	public int InitBlackBoardLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string WeaponId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AiTeamLevelId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StateRepPerfListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IAiAlertSystemConfig? AlertSystemConfig
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IAiAlertSystemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static IAiComponent GetRootAsIAiComponent(ByteBuffer _bb)
	{
		return GetRootAsIAiComponent(_bb, default);
	}

	public static IAiComponent GetRootAsIAiComponent(ByteBuffer _bb, IAiComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InitState<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInitStateBarrierLock InitStateAsIInitStateBarrierLock()
	{
		return this.InitState<IInitStateBarrierLock>().Value;
	}

	public IInitStateBirth InitStateAsIInitStateBirth()
	{
		return this.InitState<IInitStateBirth>().Value;
	}

	public IInitStateDigital InitStateAsIInitStateDigital()
	{
		return this.InitState<IInitStateDigital>().Value;
	}

	public IInitStateMagneticStorm InitStateAsIInitStateMagneticStorm()
	{
		return this.InitState<IInitStateMagneticStorm>().Value;
	}

	public IInitStateStandby InitStateAsIInitStateStandby()
	{
		return this.InitState<IInitStateStandby>().Value;
	}

	public IInitStateWuYinQu InitStateAsIInitStateWuYinQu()
	{
		return this.InitState<IInitStateWuYinQu>().Value;
	}

	public TBlackBoard InitBlackBoardType(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return TBlackBoard.NONE;
		}
		return (TBlackBoard)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TBlackBoard> GetInitBlackBoardTypeBytes()
	{
		return __p.__vector_as_span<TBlackBoard>(16, 1);
	}

	public TBlackBoard[] GetInitBlackBoardTypeArray()
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TBlackBoard[] array = new TBlackBoard[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TBlackBoard)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? InitBlackBoard<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetWeaponIdBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetWeaponIdArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public IStateRepPerfItem? StateRepPerfList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IStateRepPerfItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAiComponent> CreateIAiComponent(FlatBufferBuilder builder, bool Disabled = false, int AiId = 0, Offset<IPatrol> PatrolOffset = default(Offset<IPatrol>), TInitState InitState_type = TInitState.NONE, int InitStateOffset = 0, int CenterPoint = 0, VectorOffset InitBlackBoard_typeOffset = default(VectorOffset), VectorOffset InitBlackBoardOffset = default(VectorOffset), StringOffset WeaponIdOffset = default(StringOffset), int AiTeamLevelId = 0, VectorOffset StateRepPerfListOffset = default(VectorOffset), Offset<IAiAlertSystemConfig> AlertSystemConfigOffset = default(Offset<IAiAlertSystemConfig>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddAlertSystemConfig(builder, AlertSystemConfigOffset);
		AddStateRepPerfList(builder, StateRepPerfListOffset);
		AddAiTeamLevelId(builder, AiTeamLevelId);
		AddWeaponId(builder, WeaponIdOffset);
		AddInitBlackBoard(builder, InitBlackBoardOffset);
		AddInitBlackBoardType(builder, InitBlackBoard_typeOffset);
		AddCenterPoint(builder, CenterPoint);
		AddInitState(builder, InitStateOffset);
		AddPatrol(builder, PatrolOffset);
		AddAiId(builder, AiId);
		AddNullMask(builder, NullMask);
		AddInitStateType(builder, InitState_type);
		AddDisabled(builder, Disabled);
		return EndIAiComponent(builder);
	}

	public static void StartIAiComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAiId(FlatBufferBuilder builder, int aiId)
	{
		builder.AddInt(1, aiId, 0);
	}

	public static void AddPatrol(FlatBufferBuilder builder, Offset<IPatrol> patrolOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, patrolOffset.Value, 0);
	}

	public static void AddInitStateType(FlatBufferBuilder builder, TInitState initStateType)
	{
		builder.AddByte(3, (byte)initStateType, (byte)0);
	}

	public static void AddInitState(FlatBufferBuilder builder, int initStateOffset)
	{
		builder.AddOffset(4, initStateOffset, 0);
	}

	public static void AddCenterPoint(FlatBufferBuilder builder, int centerPoint)
	{
		builder.AddInt(5, centerPoint, 0);
	}

	public static void AddInitBlackBoardType(FlatBufferBuilder builder, VectorOffset initBlackBoardTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, initBlackBoardTypeOffset.Value, 0);
	}

	public static VectorOffset CreateInitBlackBoardTypeVector(FlatBufferBuilder builder, TBlackBoard[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardTypeVectorBlock(FlatBufferBuilder builder, TBlackBoard[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TBlackBoard>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TBlackBoard> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TBlackBoard>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TBlackBoard>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitBlackBoardTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddInitBlackBoard(FlatBufferBuilder builder, VectorOffset initBlackBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, initBlackBoardOffset.Value, 0);
	}

	public static VectorOffset CreateInitBlackBoardVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitBlackBoardVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitBlackBoardVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWeaponId(FlatBufferBuilder builder, StringOffset weaponIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, weaponIdOffset.Value, 0);
	}

	public static void AddAiTeamLevelId(FlatBufferBuilder builder, int aiTeamLevelId)
	{
		builder.AddInt(9, aiTeamLevelId, 0);
	}

	public static void AddStateRepPerfList(FlatBufferBuilder builder, VectorOffset stateRepPerfListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, stateRepPerfListOffset.Value, 0);
	}

	public static VectorOffset CreateStateRepPerfListVector(FlatBufferBuilder builder, Offset<IStateRepPerfItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRepPerfListVectorBlock(FlatBufferBuilder builder, Offset<IStateRepPerfItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateRepPerfItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRepPerfListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateRepPerfItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateRepPerfItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateRepPerfListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateRepPerfItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateRepPerfListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAlertSystemConfig(FlatBufferBuilder builder, Offset<IAiAlertSystemConfig> alertSystemConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, alertSystemConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IAiComponent> EndIAiComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAiComponent>(builder.EndTable());
	}

	public IAiComponentT UnPack()
	{
		IAiComponentT aiComponentT = new IAiComponentT();
		UnPackTo(aiComponentT);
		return aiComponentT;
	}

	public void UnPackTo(IAiComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AiId = AiId;
		_o.Patrol = (Patrol.HasValue ? Patrol.Value.UnPack() : null);
		_o.InitState = new TInitStateUnion();
		_o.InitState.Type = InitStateType;
		switch (InitStateType)
		{
		case TInitState.IInitStateBarrierLock:
			_o.InitState.Value = (this.InitState<IInitStateBarrierLock>().HasValue ? this.InitState<IInitStateBarrierLock>().Value.UnPack() : null);
			break;
		case TInitState.IInitStateBirth:
			_o.InitState.Value = (this.InitState<IInitStateBirth>().HasValue ? this.InitState<IInitStateBirth>().Value.UnPack() : null);
			break;
		case TInitState.IInitStateDigital:
			_o.InitState.Value = (this.InitState<IInitStateDigital>().HasValue ? this.InitState<IInitStateDigital>().Value.UnPack() : null);
			break;
		case TInitState.IInitStateMagneticStorm:
			_o.InitState.Value = (this.InitState<IInitStateMagneticStorm>().HasValue ? this.InitState<IInitStateMagneticStorm>().Value.UnPack() : null);
			break;
		case TInitState.IInitStateStandby:
			_o.InitState.Value = (this.InitState<IInitStateStandby>().HasValue ? this.InitState<IInitStateStandby>().Value.UnPack() : null);
			break;
		case TInitState.IInitStateWuYinQu:
			_o.InitState.Value = (this.InitState<IInitStateWuYinQu>().HasValue ? this.InitState<IInitStateWuYinQu>().Value.UnPack() : null);
			break;
		}
		_o.CenterPoint = CenterPoint;
		_o.InitBlackBoard = new List<TBlackBoardUnion>();
		for (int i = 0; i < InitBlackBoardLength; i++)
		{
			TBlackBoardUnion tBlackBoardUnion = new TBlackBoardUnion();
			tBlackBoardUnion.Type = InitBlackBoardType(i);
			switch (InitBlackBoardType(i))
			{
			case TBlackBoard.IBlackBoardBoolean:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardBoolean>(i).HasValue ? this.InitBlackBoard<IBlackBoardBoolean>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardEntityId:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardEntityId>(i).HasValue ? this.InitBlackBoard<IBlackBoardEntityId>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardEntityPos:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardEntityPos>(i).HasValue ? this.InitBlackBoard<IBlackBoardEntityPos>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardFloat:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardFloat>(i).HasValue ? this.InitBlackBoard<IBlackBoardFloat>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardInt:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardInt>(i).HasValue ? this.InitBlackBoard<IBlackBoardInt>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardString:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardString>(i).HasValue ? this.InitBlackBoard<IBlackBoardString>(i).Value.UnPack() : null);
				break;
			case TBlackBoard.IBlackBoardVector:
				tBlackBoardUnion.Value = (this.InitBlackBoard<IBlackBoardVector>(i).HasValue ? this.InitBlackBoard<IBlackBoardVector>(i).Value.UnPack() : null);
				break;
			}
			_o.InitBlackBoard.Add(tBlackBoardUnion);
		}
		_o.WeaponId = WeaponId;
		_o.AiTeamLevelId = AiTeamLevelId;
		_o.StateRepPerfList = new List<IStateRepPerfItemT>();
		for (int j = 0; j < StateRepPerfListLength; j++)
		{
			_o.StateRepPerfList.Add(StateRepPerfList(j).HasValue ? StateRepPerfList(j).Value.UnPack() : null);
		}
		_o.AlertSystemConfig = (AlertSystemConfig.HasValue ? AlertSystemConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAiComponent> Pack(FlatBufferBuilder builder, IAiComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPatrol> patrolOffset = ((_o.Patrol == null) ? default(Offset<IPatrol>) : IPatrol.Pack(builder, _o.Patrol));
		TInitState initState_type = ((_o.InitState != null) ? _o.InitState.Type : TInitState.NONE);
		int initStateOffset = ((_o.InitState != null) ? TInitStateUnion.Pack(builder, _o.InitState) : 0);
		VectorOffset initBlackBoard_typeOffset = default;
		if (_o.InitBlackBoard != null)
		{
			TBlackBoard[] array = new TBlackBoard[_o.InitBlackBoard.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.InitBlackBoard[i].Type;
			}
			initBlackBoard_typeOffset = CreateInitBlackBoardTypeVector(builder, array);
		}
		VectorOffset initBlackBoardOffset = default;
		if (_o.InitBlackBoard != null)
		{
			int[] array2 = new int[_o.InitBlackBoard.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TBlackBoardUnion.Pack(builder, _o.InitBlackBoard[j]);
			}
			initBlackBoardOffset = CreateInitBlackBoardVector(builder, array2);
		}
		StringOffset weaponIdOffset = ((_o.WeaponId == null) ? default(StringOffset) : builder.CreateString(_o.WeaponId));
		VectorOffset stateRepPerfListOffset = default;
		if (_o.StateRepPerfList != null)
		{
			Offset<IStateRepPerfItem>[] array3 = new Offset<IStateRepPerfItem>[_o.StateRepPerfList.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IStateRepPerfItem.Pack(builder, _o.StateRepPerfList[k]);
			}
			stateRepPerfListOffset = CreateStateRepPerfListVector(builder, array3);
		}
		Offset<IAiAlertSystemConfig> alertSystemConfigOffset = ((_o.AlertSystemConfig == null) ? default(Offset<IAiAlertSystemConfig>) : IAiAlertSystemConfig.Pack(builder, _o.AlertSystemConfig));
		return CreateIAiComponent(builder, _o.Disabled, _o.AiId, patrolOffset, initState_type, initStateOffset, _o.CenterPoint, initBlackBoard_typeOffset, initBlackBoardOffset, weaponIdOffset, _o.AiTeamLevelId, stateRepPerfListOffset, alertSystemConfigOffset, _o.NullMask);
	}
}
