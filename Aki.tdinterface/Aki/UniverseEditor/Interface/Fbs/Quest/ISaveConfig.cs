using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISaveConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsTemp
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

	public bool EnableRollbackWhileSwitchOnlineMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableRollbackWhileReconnect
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

	public IPosRollbackConfig? PosRollbackCfg
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPosRollbackConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EnterActionsLength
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

	public int InitConditionActionsLength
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

	public static ISaveConfig GetRootAsISaveConfig(ByteBuffer _bb)
	{
		return GetRootAsISaveConfig(_bb, default);
	}

	public static ISaveConfig GetRootAsISaveConfig(ByteBuffer _bb, ISaveConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISaveConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? EnterActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IInitConditionActions? InitConditionActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IInitConditionActions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISaveConfig> CreateISaveConfig(FlatBufferBuilder builder, bool IsTemp = false, bool EnableRollbackWhileSwitchOnlineMode = false, bool DisableRollbackWhileReconnect = false, Offset<IPosRollbackConfig> PosRollbackCfgOffset = default(Offset<IPosRollbackConfig>), VectorOffset EnterActionsOffset = default(VectorOffset), VectorOffset InitConditionActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddInitConditionActions(builder, InitConditionActionsOffset);
		AddEnterActions(builder, EnterActionsOffset);
		AddPosRollbackCfg(builder, PosRollbackCfgOffset);
		AddNullMask(builder, NullMask);
		AddDisableRollbackWhileReconnect(builder, DisableRollbackWhileReconnect);
		AddEnableRollbackWhileSwitchOnlineMode(builder, EnableRollbackWhileSwitchOnlineMode);
		AddIsTemp(builder, IsTemp);
		return EndISaveConfig(builder);
	}

	public static void StartISaveConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddIsTemp(FlatBufferBuilder builder, bool isTemp)
	{
		builder.AddBool(0, isTemp, false);
	}

	public static void AddEnableRollbackWhileSwitchOnlineMode(FlatBufferBuilder builder, bool enableRollbackWhileSwitchOnlineMode)
	{
		builder.AddBool(1, enableRollbackWhileSwitchOnlineMode, false);
	}

	public static void AddDisableRollbackWhileReconnect(FlatBufferBuilder builder, bool disableRollbackWhileReconnect)
	{
		builder.AddBool(2, disableRollbackWhileReconnect, false);
	}

	public static void AddPosRollbackCfg(FlatBufferBuilder builder, Offset<IPosRollbackConfig> posRollbackCfgOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, posRollbackCfgOffset.Value, 0);
	}

	public static void AddEnterActions(FlatBufferBuilder builder, VectorOffset enterActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, enterActionsOffset.Value, 0);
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

	public static void AddInitConditionActions(FlatBufferBuilder builder, VectorOffset initConditionActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, initConditionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateInitConditionActionsVector(FlatBufferBuilder builder, Offset<IInitConditionActions>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConditionActionsVectorBlock(FlatBufferBuilder builder, Offset<IInitConditionActions>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInitConditionActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConditionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInitConditionActions>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInitConditionActions>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitConditionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInitConditionActions>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitConditionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ISaveConfig> EndISaveConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISaveConfig>(builder.EndTable());
	}

	public ISaveConfigT UnPack()
	{
		ISaveConfigT saveConfigT = new ISaveConfigT();
		UnPackTo(saveConfigT);
		return saveConfigT;
	}

	public void UnPackTo(ISaveConfigT _o)
	{
		_o.IsTemp = IsTemp;
		_o.EnableRollbackWhileSwitchOnlineMode = EnableRollbackWhileSwitchOnlineMode;
		_o.DisableRollbackWhileReconnect = DisableRollbackWhileReconnect;
		_o.PosRollbackCfg = (PosRollbackCfg.HasValue ? PosRollbackCfg.Value.UnPack() : null);
		_o.EnterActions = new List<IActionInfoT>();
		for (int i = 0; i < EnterActionsLength; i++)
		{
			_o.EnterActions.Add(EnterActions(i).HasValue ? EnterActions(i).Value.UnPack() : null);
		}
		_o.InitConditionActions = new List<IInitConditionActionsT>();
		for (int j = 0; j < InitConditionActionsLength; j++)
		{
			_o.InitConditionActions.Add(InitConditionActions(j).HasValue ? InitConditionActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISaveConfig> Pack(FlatBufferBuilder builder, ISaveConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosRollbackConfig> posRollbackCfgOffset = ((_o.PosRollbackCfg == null) ? default(Offset<IPosRollbackConfig>) : IPosRollbackConfig.Pack(builder, _o.PosRollbackCfg));
		VectorOffset enterActionsOffset = default;
		if (_o.EnterActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.EnterActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.EnterActions[i]);
			}
			enterActionsOffset = CreateEnterActionsVector(builder, array);
		}
		VectorOffset initConditionActionsOffset = default;
		if (_o.InitConditionActions != null)
		{
			Offset<IInitConditionActions>[] array2 = new Offset<IInitConditionActions>[_o.InitConditionActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IInitConditionActions.Pack(builder, _o.InitConditionActions[j]);
			}
			initConditionActionsOffset = CreateInitConditionActionsVector(builder, array2);
		}
		return CreateISaveConfig(builder, _o.IsTemp, _o.EnableRollbackWhileSwitchOnlineMode, _o.DisableRollbackWhileReconnect, posRollbackCfgOffset, enterActionsOffset, initConditionActionsOffset, _o.NullMask);
	}
}
