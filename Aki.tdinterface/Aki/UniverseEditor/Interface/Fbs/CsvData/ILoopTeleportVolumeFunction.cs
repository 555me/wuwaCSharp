using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ILoopTeleportVolumeFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Desc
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

	public int DungeonId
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

	public int VolumeId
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

	public IConditionGroup? Conditions
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public int ClientLogicLength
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

	public static ILoopTeleportVolumeFunction GetRootAsILoopTeleportVolumeFunction(ByteBuffer _bb)
	{
		return GetRootAsILoopTeleportVolumeFunction(_bb, default);
	}

	public static ILoopTeleportVolumeFunction GetRootAsILoopTeleportVolumeFunction(ByteBuffer _bb, ILoopTeleportVolumeFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopTeleportVolumeFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6);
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

	public ILoopTeleportClientPlayEffectLogic? ClientLogic(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(ILoopTeleportClientPlayEffectLogic).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILoopTeleportVolumeFunction> CreateILoopTeleportVolumeFunction(FlatBufferBuilder builder, int Id = 0, StringOffset DescOffset = default(StringOffset), int DungeonId = 0, int VolumeId = 0, Offset<IConditionGroup> ConditionsOffset = default(Offset<IConditionGroup>), VectorOffset ActionsOffset = default(VectorOffset), VectorOffset ClientLogicOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddClientLogic(builder, ClientLogicOffset);
		AddActions(builder, ActionsOffset);
		AddConditions(builder, ConditionsOffset);
		AddVolumeId(builder, VolumeId);
		AddDungeonId(builder, DungeonId);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		return EndILoopTeleportVolumeFunction(builder);
	}

	public static void StartILoopTeleportVolumeFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, descOffset.Value, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(2, dungeonId, 0);
	}

	public static void AddVolumeId(FlatBufferBuilder builder, int volumeId)
	{
		builder.AddInt(3, volumeId, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IConditionGroup> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionsOffset.Value, 0);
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

	public static void AddClientLogic(FlatBufferBuilder builder, VectorOffset clientLogicOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, clientLogicOffset.Value, 0);
	}

	public static VectorOffset CreateClientLogicVector(FlatBufferBuilder builder, Offset<ILoopTeleportClientPlayEffectLogic>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, Offset<ILoopTeleportClientPlayEffectLogic>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILoopTeleportClientPlayEffectLogic>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILoopTeleportClientPlayEffectLogic>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILoopTeleportClientPlayEffectLogic>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClientLogicVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILoopTeleportClientPlayEffectLogic>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClientLogicVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ILoopTeleportVolumeFunction> EndILoopTeleportVolumeFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILoopTeleportVolumeFunction>(builder.EndTable());
	}

	public ILoopTeleportVolumeFunctionT UnPack()
	{
		ILoopTeleportVolumeFunctionT loopTeleportVolumeFunctionT = new ILoopTeleportVolumeFunctionT();
		UnPackTo(loopTeleportVolumeFunctionT);
		return loopTeleportVolumeFunctionT;
	}

	public void UnPackTo(ILoopTeleportVolumeFunctionT _o)
	{
		_o.Id = Id;
		_o.Desc = Desc;
		_o.DungeonId = DungeonId;
		_o.VolumeId = VolumeId;
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.ClientLogic = new List<ILoopTeleportClientPlayEffectLogicT>();
		for (int j = 0; j < ClientLogicLength; j++)
		{
			_o.ClientLogic.Add(ClientLogic(j).HasValue ? ClientLogic(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILoopTeleportVolumeFunction> Pack(FlatBufferBuilder builder, ILoopTeleportVolumeFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		Offset<IConditionGroup> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Conditions));
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		VectorOffset clientLogicOffset = default;
		if (_o.ClientLogic != null)
		{
			Offset<ILoopTeleportClientPlayEffectLogic>[] array2 = new Offset<ILoopTeleportClientPlayEffectLogic>[_o.ClientLogic.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ILoopTeleportClientPlayEffectLogic.Pack(builder, _o.ClientLogic[j]);
			}
			clientLogicOffset = CreateClientLogicVector(builder, array2);
		}
		return CreateILoopTeleportVolumeFunction(builder, _o.Id, descOffset, _o.DungeonId, _o.VolumeId, conditionsOffset, actionsOffset, clientLogicOffset, _o.NullMask);
	}
}
