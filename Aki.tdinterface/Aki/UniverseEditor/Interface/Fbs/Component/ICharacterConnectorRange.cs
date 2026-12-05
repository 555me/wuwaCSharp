using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICharacterConnectorRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECharacterConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECharacterConnectorLogicType.Range;
			}
			return (ECharacterConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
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

	public int EnterRange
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

	public int LeaveRange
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

	public int TagConditionsLength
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

	public static ICharacterConnectorRange GetRootAsICharacterConnectorRange(ByteBuffer _bb)
	{
		return GetRootAsICharacterConnectorRange(_bb, default);
	}

	public static ICharacterConnectorRange GetRootAsICharacterConnectorRange(ByteBuffer _bb, ICharacterConnectorRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterConnectorRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TagConditions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagConditionsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetTagConditionsArray()
	{
		return __p.__vector_as_array<int>(12);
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

	public static Offset<ICharacterConnectorRange> CreateICharacterConnectorRange(FlatBufferBuilder builder, ECharacterConnectorLogicType Type = ECharacterConnectorLogicType.Range, Offset<IConnectorEffectConfig> EffectConfigOffset = default(Offset<IConnectorEffectConfig>), int EnterRange = 0, int LeaveRange = 0, VectorOffset TagConditionsOffset = default(VectorOffset), VectorOffset MatchConditionsOffset = default(VectorOffset), VectorOffset KeepConditionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddKeepConditions(builder, KeepConditionsOffset);
		AddMatchConditions(builder, MatchConditionsOffset);
		AddTagConditions(builder, TagConditionsOffset);
		AddLeaveRange(builder, LeaveRange);
		AddEnterRange(builder, EnterRange);
		AddEffectConfig(builder, EffectConfigOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICharacterConnectorRange(builder);
	}

	public static void StartICharacterConnectorRange(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ECharacterConnectorLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IConnectorEffectConfig> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectConfigOffset.Value, 0);
	}

	public static void AddEnterRange(FlatBufferBuilder builder, int enterRange)
	{
		builder.AddInt(2, enterRange, 0);
	}

	public static void AddLeaveRange(FlatBufferBuilder builder, int leaveRange)
	{
		builder.AddInt(3, leaveRange, 0);
	}

	public static void AddTagConditions(FlatBufferBuilder builder, VectorOffset tagConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tagConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateTagConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTagConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTagConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ICharacterConnectorRange> EndICharacterConnectorRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterConnectorRange>(builder.EndTable());
	}

	public ICharacterConnectorRangeT UnPack()
	{
		ICharacterConnectorRangeT characterConnectorRangeT = new ICharacterConnectorRangeT();
		UnPackTo(characterConnectorRangeT);
		return characterConnectorRangeT;
	}

	public void UnPackTo(ICharacterConnectorRangeT _o)
	{
		_o.Type = Type;
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
		_o.EnterRange = EnterRange;
		_o.LeaveRange = LeaveRange;
		_o.TagConditions = new List<int>();
		for (int i = 0; i < TagConditionsLength; i++)
		{
			_o.TagConditions.Add(TagConditions(i));
		}
		_o.MatchConditions = new List<IDynamicEntityMatchT>();
		for (int j = 0; j < MatchConditionsLength; j++)
		{
			_o.MatchConditions.Add(MatchConditions(j).HasValue ? MatchConditions(j).Value.UnPack() : null);
		}
		_o.KeepConditions = new List<IDynamicEntityMatchT>();
		for (int k = 0; k < KeepConditionsLength; k++)
		{
			_o.KeepConditions.Add(KeepConditions(k).HasValue ? KeepConditions(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICharacterConnectorRange> Pack(FlatBufferBuilder builder, ICharacterConnectorRangeT _o)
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
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConnectorEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IConnectorEffectConfig>) : IConnectorEffectConfig.Pack(builder, _o.EffectConfig));
		VectorOffset tagConditionsOffset = default;
		if (_o.TagConditions != null)
		{
			int[] data = _o.TagConditions.ToArray();
			tagConditionsOffset = CreateTagConditionsVector(builder, data);
		}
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
		return CreateICharacterConnectorRange(builder, _o.Type, effectConfigOffset, _o.EnterRange, _o.LeaveRange, tagConditionsOffset, matchConditionsOffset, keepConditionsOffset, _o.NullMask);
	}
}
