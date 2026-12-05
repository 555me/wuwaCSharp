using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConnectorLogicType.Range;
			}
			return (EConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string ActiveState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int EnterRange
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

	public int LeaveRange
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

	public int MatchConditionsLength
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

	public int KeepConditionsLength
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

	public string ConnectedState
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DisconnectedState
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IConnectorRange GetRootAsIConnectorRange(ByteBuffer _bb)
	{
		return GetRootAsIConnectorRange(_bb, default);
	}

	public static IConnectorRange GetRootAsIConnectorRange(ByteBuffer _bb, IConnectorRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActiveStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetActiveStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public IDynamicEntityMatch? MatchConditions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicEntityMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IDynamicEntityMatch? KeepConditions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicEntityMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetConnectedStateBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetConnectedStateArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Span<byte> GetDisconnectedStateBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDisconnectedStateArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public static Offset<IConnectorRange> CreateIConnectorRange(FlatBufferBuilder builder, EConnectorLogicType Type = EConnectorLogicType.Range, Offset<IConnectorEffectConfig> EffectConfigOffset = default(Offset<IConnectorEffectConfig>), StringOffset ActiveStateOffset = default(StringOffset), int EnterRange = 0, int LeaveRange = 0, VectorOffset MatchConditionsOffset = default(VectorOffset), VectorOffset KeepConditionsOffset = default(VectorOffset), StringOffset ConnectedStateOffset = default(StringOffset), StringOffset DisconnectedStateOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddDisconnectedState(builder, DisconnectedStateOffset);
		AddConnectedState(builder, ConnectedStateOffset);
		AddKeepConditions(builder, KeepConditionsOffset);
		AddMatchConditions(builder, MatchConditionsOffset);
		AddLeaveRange(builder, LeaveRange);
		AddEnterRange(builder, EnterRange);
		AddActiveState(builder, ActiveStateOffset);
		AddEffectConfig(builder, EffectConfigOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIConnectorRange(builder);
	}

	public static void StartIConnectorRange(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EConnectorLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IConnectorEffectConfig> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectConfigOffset.Value, 0);
	}

	public static void AddActiveState(FlatBufferBuilder builder, StringOffset activeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, activeStateOffset.Value, 0);
	}

	public static void AddEnterRange(FlatBufferBuilder builder, int enterRange)
	{
		builder.AddInt(3, enterRange, 0);
	}

	public static void AddLeaveRange(FlatBufferBuilder builder, int leaveRange)
	{
		builder.AddInt(4, leaveRange, 0);
	}

	public static void AddMatchConditions(FlatBufferBuilder builder, VectorOffset matchConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, matchConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateMatchConditionsVector(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchConditionsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicEntityMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicEntityMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepConditions(FlatBufferBuilder builder, VectorOffset keepConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, keepConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateKeepConditionsVector(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicEntityMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicEntityMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKeepConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddConnectedState(FlatBufferBuilder builder, StringOffset connectedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, connectedStateOffset.Value, 0);
	}

	public static void AddDisconnectedState(FlatBufferBuilder builder, StringOffset disconnectedStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, disconnectedStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IConnectorRange> EndIConnectorRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorRange>(builder.EndTable());
	}

	public IConnectorRangeT UnPack()
	{
		IConnectorRangeT connectorRangeT = new IConnectorRangeT();
		UnPackTo(connectorRangeT);
		return connectorRangeT;
	}

	public void UnPackTo(IConnectorRangeT _o)
	{
		_o.Type = Type;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
		_o.ActiveState = ActiveState;
		_o.EnterRange = EnterRange;
		_o.LeaveRange = LeaveRange;
		_o.MatchConditions = new List<IDynamicEntityMatchT>();
		for (int i = 0; i < MatchConditionsLength; i++)
		{
			_o.MatchConditions.Add(MatchConditions(i).HasValue ? MatchConditions(i).Value.UnPack() : null);
		}
		_o.KeepConditions = new List<IDynamicEntityMatchT>();
		for (int j = 0; j < KeepConditionsLength; j++)
		{
			_o.KeepConditions.Add(KeepConditions(j).HasValue ? KeepConditions(j).Value.UnPack() : null);
		}
		_o.ConnectedState = ConnectedState;
		_o.DisconnectedState = DisconnectedState;
		_o.NullMask = NullMask;
	}

	public static Offset<IConnectorRange> Pack(FlatBufferBuilder builder, IConnectorRangeT _o)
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
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConnectorEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IConnectorEffectConfig>) : IConnectorEffectConfig.Pack(builder, _o.EffectConfig));
		StringOffset activeStateOffset = ((_o.ActiveState == null) ? default(StringOffset) : builder.CreateString(_o.ActiveState));
		VectorOffset matchConditionsOffset = default;
		if (_o.MatchConditions != null)
		{
			Offset<IDynamicEntityMatch>[] array = new Offset<IDynamicEntityMatch>[_o.MatchConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicEntityMatch.Pack(builder, _o.MatchConditions[i]);
			}
			matchConditionsOffset = CreateMatchConditionsVector(builder, array);
		}
		VectorOffset keepConditionsOffset = default;
		if (_o.KeepConditions != null)
		{
			Offset<IDynamicEntityMatch>[] array2 = new Offset<IDynamicEntityMatch>[_o.KeepConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IDynamicEntityMatch.Pack(builder, _o.KeepConditions[j]);
			}
			keepConditionsOffset = CreateKeepConditionsVector(builder, array2);
		}
		StringOffset connectedStateOffset = ((_o.ConnectedState == null) ? default(StringOffset) : builder.CreateString(_o.ConnectedState));
		StringOffset disconnectedStateOffset = ((_o.DisconnectedState == null) ? default(StringOffset) : builder.CreateString(_o.DisconnectedState));
		return CreateIConnectorRange(builder, _o.Type, effectConfigOffset, activeStateOffset, _o.EnterRange, _o.LeaveRange, matchConditionsOffset, keepConditionsOffset, connectedStateOffset, disconnectedStateOffset, _o.NullMask);
	}
}
