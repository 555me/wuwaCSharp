using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayVoicePassengersConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PassengersLength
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

	public bool MatchNone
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPlayVoicePassengersConfig GetRootAsIPlayVoicePassengersConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlayVoicePassengersConfig(_bb, default);
	}

	public static IPlayVoicePassengersConfig GetRootAsIPlayVoicePassengersConfig(ByteBuffer _bb, IPlayVoicePassengersConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayVoicePassengersConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Passengers(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPassengersBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetPassengersArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IPlayVoicePassengersConfig> CreateIPlayVoicePassengersConfig(FlatBufferBuilder builder, VectorOffset PassengersOffset = default(VectorOffset), bool MatchNone = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPassengers(builder, PassengersOffset);
		AddNullMask(builder, NullMask);
		AddMatchNone(builder, MatchNone);
		return EndIPlayVoicePassengersConfig(builder);
	}

	public static void StartIPlayVoicePassengersConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPassengers(FlatBufferBuilder builder, VectorOffset passengersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, passengersOffset.Value, 0);
	}

	public static VectorOffset CreatePassengersVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePassengersVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePassengersVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePassengersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPassengersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMatchNone(FlatBufferBuilder builder, bool matchNone)
	{
		builder.AddBool(1, matchNone, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPlayVoicePassengersConfig> EndIPlayVoicePassengersConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayVoicePassengersConfig>(builder.EndTable());
	}

	public IPlayVoicePassengersConfigT UnPack()
	{
		IPlayVoicePassengersConfigT playVoicePassengersConfigT = new IPlayVoicePassengersConfigT();
		UnPackTo(playVoicePassengersConfigT);
		return playVoicePassengersConfigT;
	}

	public void UnPackTo(IPlayVoicePassengersConfigT _o)
	{
		_o.Passengers = new List<int>();
		for (int i = 0; i < PassengersLength; i++)
		{
			_o.Passengers.Add(Passengers(i));
		}
		_o.MatchNone = MatchNone;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayVoicePassengersConfig> Pack(FlatBufferBuilder builder, IPlayVoicePassengersConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset passengersOffset = default;
		if (_o.Passengers != null)
		{
			int[] data = _o.Passengers.ToArray();
			passengersOffset = CreatePassengersVector(builder, data);
		}
		return CreateIPlayVoicePassengersConfig(builder, passengersOffset, _o.MatchNone, _o.NullMask);
	}
}
