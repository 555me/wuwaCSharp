using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionalStreamingSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStreamingSourceMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStreamingSourceMode.Fixed;
			}
			return (EStreamingSourceMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StreamingSourceConfigsLength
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

	public static IConditionalStreamingSource GetRootAsIConditionalStreamingSource(ByteBuffer _bb)
	{
		return GetRootAsIConditionalStreamingSource(_bb, default);
	}

	public static IConditionalStreamingSource GetRootAsIConditionalStreamingSource(ByteBuffer _bb, IConditionalStreamingSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionalStreamingSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionalStreamingSourceConfig? StreamingSourceConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionalStreamingSourceConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConditionalStreamingSource> CreateIConditionalStreamingSource(FlatBufferBuilder builder, EStreamingSourceMode Type = EStreamingSourceMode.Fixed, VectorOffset StreamingSourceConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStreamingSourceConfigs(builder, StreamingSourceConfigsOffset);
		AddType(builder, Type);
		return EndIConditionalStreamingSource(builder);
	}

	public static void StartIConditionalStreamingSource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EStreamingSourceMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStreamingSourceConfigs(FlatBufferBuilder builder, VectorOffset streamingSourceConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, streamingSourceConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateStreamingSourceConfigsVector(FlatBufferBuilder builder, Offset<IConditionalStreamingSourceConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingSourceConfigsVectorBlock(FlatBufferBuilder builder, Offset<IConditionalStreamingSourceConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionalStreamingSourceConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingSourceConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionalStreamingSourceConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionalStreamingSourceConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStreamingSourceConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionalStreamingSourceConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStreamingSourceConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IConditionalStreamingSource> EndIConditionalStreamingSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionalStreamingSource>(builder.EndTable());
	}

	public IConditionalStreamingSourceT UnPack()
	{
		IConditionalStreamingSourceT conditionalStreamingSourceT = new IConditionalStreamingSourceT();
		UnPackTo(conditionalStreamingSourceT);
		return conditionalStreamingSourceT;
	}

	public void UnPackTo(IConditionalStreamingSourceT _o)
	{
		_o.Type = Type;
		_o.StreamingSourceConfigs = new List<IConditionalStreamingSourceConfigT>();
		for (int i = 0; i < StreamingSourceConfigsLength; i++)
		{
			_o.StreamingSourceConfigs.Add(StreamingSourceConfigs(i).HasValue ? StreamingSourceConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IConditionalStreamingSource> Pack(FlatBufferBuilder builder, IConditionalStreamingSourceT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset streamingSourceConfigsOffset = default;
		if (_o.StreamingSourceConfigs != null)
		{
			Offset<IConditionalStreamingSourceConfig>[] array = new Offset<IConditionalStreamingSourceConfig>[_o.StreamingSourceConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionalStreamingSourceConfig.Pack(builder, _o.StreamingSourceConfigs[i]);
			}
			streamingSourceConfigsOffset = CreateStreamingSourceConfigsVector(builder, array);
		}
		return CreateIConditionalStreamingSource(builder, _o.Type, streamingSourceConfigsOffset);
	}
}
