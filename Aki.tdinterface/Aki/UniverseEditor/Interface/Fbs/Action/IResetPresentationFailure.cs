using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPresentationFailure : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EResetPresentationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EResetPresentationType.Failure;
			}
			return (EResetPresentationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int GamePlayCuesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetPresentationFailure GetRootAsIResetPresentationFailure(ByteBuffer _bb)
	{
		return GetRootAsIResetPresentationFailure(_bb, default);
	}

	public static IResetPresentationFailure GetRootAsIResetPresentationFailure(ByteBuffer _bb, IResetPresentationFailure obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPresentationFailure __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int GamePlayCues(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGamePlayCuesBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetGamePlayCuesArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IResetPresentationFailure> CreateIResetPresentationFailure(FlatBufferBuilder builder, EResetPresentationType Type = EResetPresentationType.Failure, float Duration = 0f, VectorOffset GamePlayCuesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGamePlayCues(builder, GamePlayCuesOffset);
		AddDuration(builder, Duration);
		AddType(builder, Type);
		return EndIResetPresentationFailure(builder);
	}

	public static void StartIResetPresentationFailure(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EResetPresentationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static void AddGamePlayCues(FlatBufferBuilder builder, VectorOffset gamePlayCuesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gamePlayCuesOffset.Value, 0);
	}

	public static VectorOffset CreateGamePlayCuesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGamePlayCuesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGamePlayCuesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGamePlayCuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGamePlayCuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IResetPresentationFailure> EndIResetPresentationFailure(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetPresentationFailure>(builder.EndTable());
	}

	public IResetPresentationFailureT UnPack()
	{
		IResetPresentationFailureT resetPresentationFailureT = new IResetPresentationFailureT();
		UnPackTo(resetPresentationFailureT);
		return resetPresentationFailureT;
	}

	public void UnPackTo(IResetPresentationFailureT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
		_o.GamePlayCues = new List<int>();
		for (int i = 0; i < GamePlayCuesLength; i++)
		{
			_o.GamePlayCues.Add(GamePlayCues(i));
		}
	}

	public static Offset<IResetPresentationFailure> Pack(FlatBufferBuilder builder, IResetPresentationFailureT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset gamePlayCuesOffset = default;
		if (_o.GamePlayCues != null)
		{
			int[] data = _o.GamePlayCues.ToArray();
			gamePlayCuesOffset = CreateGamePlayCuesVector(builder, data);
		}
		return CreateIResetPresentationFailure(builder, _o.Type, _o.Duration, gamePlayCuesOffset);
	}
}
