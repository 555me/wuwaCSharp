using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionPreOption : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionPreConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionPreConditionType.PreOption;
			}
			return (ETalkOptionPreConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PreOptionsLength
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ITalkOptionPreOption GetRootAsITalkOptionPreOption(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionPreOption(_bb, default);
	}

	public static ITalkOptionPreOption GetRootAsITalkOptionPreOption(ByteBuffer _bb, ITalkOptionPreOption obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionPreOption __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PreOptions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreOptionsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPreOptionsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ITalkOptionPreOption> CreateITalkOptionPreOption(FlatBufferBuilder builder, ETalkOptionPreConditionType Type = ETalkOptionPreConditionType.PreOption, VectorOffset PreOptionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreOptions(builder, PreOptionsOffset);
		AddType(builder, Type);
		return EndITalkOptionPreOption(builder);
	}

	public static void StartITalkOptionPreOption(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionPreConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreOptions(FlatBufferBuilder builder, VectorOffset preOptionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preOptionsOffset.Value, 0);
	}

	public static VectorOffset CreatePreOptionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePreOptionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePreOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePreOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPreOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITalkOptionPreOption> EndITalkOptionPreOption(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionPreOption>(builder.EndTable());
	}

	public ITalkOptionPreOptionT UnPack()
	{
		ITalkOptionPreOptionT talkOptionPreOptionT = new ITalkOptionPreOptionT();
		UnPackTo(talkOptionPreOptionT);
		return talkOptionPreOptionT;
	}

	public void UnPackTo(ITalkOptionPreOptionT _o)
	{
		_o.Type = Type;
		_o.PreOptions = new List<int>();
		for (int i = 0; i < PreOptionsLength; i++)
		{
			_o.PreOptions.Add(PreOptions(i));
		}
	}

	public static Offset<ITalkOptionPreOption> Pack(FlatBufferBuilder builder, ITalkOptionPreOptionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset preOptionsOffset = default;
		if (_o.PreOptions != null)
		{
			int[] data = _o.PreOptions.ToArray();
			preOptionsOffset = CreatePreOptionsVector(builder, data);
		}
		return CreateITalkOptionPreOption(builder, _o.Type, preOptionsOffset);
	}
}
