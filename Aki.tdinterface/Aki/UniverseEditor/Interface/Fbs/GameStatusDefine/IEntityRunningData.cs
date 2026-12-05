using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IEntityRunningData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InstId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConfigID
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

	public bool IsProxy
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEntityProxyType ProxyState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EEntityProxyType.None;
			}
			return (EEntityProxyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAwake
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsVisable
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

	public bool IsLock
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

	public bool IsInAOI
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsInRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string State
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int VarsLength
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

	public int OptionsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AllActionsLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InRangeEntityStateInfoLength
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

	public static IEntityRunningData GetRootAsIEntityRunningData(ByteBuffer _bb)
	{
		return GetRootAsIEntityRunningData(_bb, default);
	}

	public static IEntityRunningData GetRootAsIEntityRunningData(ByteBuffer _bb, IEntityRunningData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityRunningData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Record_String_String? Vars(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_String).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Options(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOptionsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetOptionsArray()
	{
		return __p.__vector_as_array<int>(26);
	}

	public Record_Int_EActionState? AllActions(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_EActionState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_Int? InRangeEntityStateInfo(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Int).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityRunningData> CreateIEntityRunningData(FlatBufferBuilder builder, int InstId = 0, int configID = 0, bool IsProxy = false, EEntityProxyType ProxyState = EEntityProxyType.None, bool isAwake = false, bool isVisable = false, bool isLock = false, bool isInAOI = false, bool isInRange = false, StringOffset stateOffset = default(StringOffset), VectorOffset VarsOffset = default(VectorOffset), VectorOffset OptionsOffset = default(VectorOffset), VectorOffset AllActionsOffset = default(VectorOffset), VectorOffset InRangeEntityStateInfoOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		AddInRangeEntityStateInfo(builder, InRangeEntityStateInfoOffset);
		AddAllActions(builder, AllActionsOffset);
		AddOptions(builder, OptionsOffset);
		AddVars(builder, VarsOffset);
		AddState(builder, stateOffset);
		AddConfigID(builder, configID);
		AddInstId(builder, InstId);
		AddNullMask(builder, NullMask);
		AddIsInRange(builder, isInRange);
		AddIsInAOI(builder, isInAOI);
		AddIsLock(builder, isLock);
		AddIsVisable(builder, isVisable);
		AddIsAwake(builder, isAwake);
		AddProxyState(builder, ProxyState);
		AddIsProxy(builder, IsProxy);
		return EndIEntityRunningData(builder);
	}

	public static void StartIEntityRunningData(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
	}

	public static void AddInstId(FlatBufferBuilder builder, int instId)
	{
		builder.AddInt(0, instId, 0);
	}

	public static void AddConfigID(FlatBufferBuilder builder, int configID)
	{
		builder.AddInt(1, configID, 0);
	}

	public static void AddIsProxy(FlatBufferBuilder builder, bool isProxy)
	{
		builder.AddBool(2, isProxy, false);
	}

	public static void AddProxyState(FlatBufferBuilder builder, EEntityProxyType proxyState)
	{
		builder.AddByte(3, (byte)proxyState, (byte)0);
	}

	public static void AddIsAwake(FlatBufferBuilder builder, bool isAwake)
	{
		builder.AddBool(4, isAwake, false);
	}

	public static void AddIsVisable(FlatBufferBuilder builder, bool isVisable)
	{
		builder.AddBool(5, isVisable, false);
	}

	public static void AddIsLock(FlatBufferBuilder builder, bool isLock)
	{
		builder.AddBool(6, isLock, false);
	}

	public static void AddIsInAOI(FlatBufferBuilder builder, bool isInAOI)
	{
		builder.AddBool(7, isInAOI, false);
	}

	public static void AddIsInRange(FlatBufferBuilder builder, bool isInRange)
	{
		builder.AddBool(8, isInRange, false);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, stateOffset.Value, 0);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, Offset<Record_String_String>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_String_String>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_String_String>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_String_String>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOptions(FlatBufferBuilder builder, VectorOffset optionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, optionsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAllActions(FlatBufferBuilder builder, VectorOffset allActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, allActionsOffset.Value, 0);
	}

	public static VectorOffset CreateAllActionsVector(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_EActionState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_EActionState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAllActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddInRangeEntityStateInfo(FlatBufferBuilder builder, VectorOffset inRangeEntityStateInfoOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, inRangeEntityStateInfoOffset.Value, 0);
	}

	public static VectorOffset CreateInRangeEntityStateInfoVector(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInRangeEntityStateInfoVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_Int>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInRangeEntityStateInfoVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_Int>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_Int>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInRangeEntityStateInfoVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_Int>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInRangeEntityStateInfoVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(14, nullMask, (byte)0);
	}

	public static Offset<IEntityRunningData> EndIEntityRunningData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityRunningData>(builder.EndTable());
	}

	public IEntityRunningDataT UnPack()
	{
		IEntityRunningDataT entityRunningDataT = new IEntityRunningDataT();
		UnPackTo(entityRunningDataT);
		return entityRunningDataT;
	}

	public void UnPackTo(IEntityRunningDataT _o)
	{
		_o.InstId = InstId;
		_o.ConfigID = ConfigID;
		_o.IsProxy = IsProxy;
		_o.ProxyState = ProxyState;
		_o.IsAwake = IsAwake;
		_o.IsVisable = IsVisable;
		_o.IsLock = IsLock;
		_o.IsInAOI = IsInAOI;
		_o.IsInRange = IsInRange;
		_o.State = State;
		_o.Vars = new List<Record_String_StringT>();
		for (int i = 0; i < VarsLength; i++)
		{
			_o.Vars.Add(Vars(i).HasValue ? Vars(i).Value.UnPack() : null);
		}
		_o.Options = new List<int>();
		for (int j = 0; j < OptionsLength; j++)
		{
			_o.Options.Add(Options(j));
		}
		_o.AllActions = new List<Record_Int_EActionStateT>();
		for (int k = 0; k < AllActionsLength; k++)
		{
			_o.AllActions.Add(AllActions(k).HasValue ? AllActions(k).Value.UnPack() : null);
		}
		_o.InRangeEntityStateInfo = new List<Record_Int_IntT>();
		for (int l = 0; l < InRangeEntityStateInfoLength; l++)
		{
			_o.InRangeEntityStateInfo.Add(InRangeEntityStateInfo(l).HasValue ? InRangeEntityStateInfo(l).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityRunningData> Pack(FlatBufferBuilder builder, IEntityRunningDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			Offset<Record_String_String>[] array = new Offset<Record_String_String>[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Record_String_String.Pack(builder, _o.Vars[i]);
			}
			varsOffset = CreateVarsVector(builder, array);
		}
		VectorOffset optionsOffset = default;
		if (_o.Options != null)
		{
			int[] data = _o.Options.ToArray();
			optionsOffset = CreateOptionsVector(builder, data);
		}
		VectorOffset allActionsOffset = default;
		if (_o.AllActions != null)
		{
			Offset<Record_Int_EActionState>[] array2 = new Offset<Record_Int_EActionState>[_o.AllActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = Record_Int_EActionState.Pack(builder, _o.AllActions[j]);
			}
			allActionsOffset = CreateAllActionsVector(builder, array2);
		}
		VectorOffset inRangeEntityStateInfoOffset = default;
		if (_o.InRangeEntityStateInfo != null)
		{
			Offset<Record_Int_Int>[] array3 = new Offset<Record_Int_Int>[_o.InRangeEntityStateInfo.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = Record_Int_Int.Pack(builder, _o.InRangeEntityStateInfo[k]);
			}
			inRangeEntityStateInfoOffset = CreateInRangeEntityStateInfoVector(builder, array3);
		}
		return CreateIEntityRunningData(builder, _o.InstId, _o.ConfigID, _o.IsProxy, _o.ProxyState, _o.IsAwake, _o.IsVisable, _o.IsLock, _o.IsInAOI, _o.IsInRange, stateOffset, varsOffset, optionsOffset, allActionsOffset, inRangeEntityStateInfoOffset, _o.NullMask);
	}
}
