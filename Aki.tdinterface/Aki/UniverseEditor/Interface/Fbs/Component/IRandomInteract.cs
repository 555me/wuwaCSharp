using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RandomCount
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

	public int OptionsLength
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

	public static IRandomInteract GetRootAsIRandomInteract(ByteBuffer _bb)
	{
		return GetRootAsIRandomInteract(_bb, default);
	}

	public static IRandomInteract GetRootAsIRandomInteract(ByteBuffer _bb, IRandomInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRandomInteractOption? Options(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRandomInteractOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRandomInteract> CreateIRandomInteract(FlatBufferBuilder builder, int RandomCount = 0, VectorOffset OptionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOptions(builder, OptionsOffset);
		AddRandomCount(builder, RandomCount);
		return EndIRandomInteract(builder);
	}

	public static void StartIRandomInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRandomCount(FlatBufferBuilder builder, int randomCount)
	{
		builder.AddInt(0, randomCount, 0);
	}

	public static void AddOptions(FlatBufferBuilder builder, VectorOffset optionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionsVector(FlatBufferBuilder builder, Offset<IRandomInteractOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, Offset<IRandomInteractOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRandomInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRandomInteractOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRandomInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRandomInteractOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRandomInteract> EndIRandomInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRandomInteract>(builder.EndTable());
	}

	public IRandomInteractT UnPack()
	{
		IRandomInteractT randomInteractT = new IRandomInteractT();
		UnPackTo(randomInteractT);
		return randomInteractT;
	}

	public void UnPackTo(IRandomInteractT _o)
	{
		_o.RandomCount = RandomCount;
		_o.Options = new List<IRandomInteractOptionT>();
		for (int i = 0; i < OptionsLength; i++)
		{
			_o.Options.Add(Options(i).HasValue ? Options(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRandomInteract> Pack(FlatBufferBuilder builder, IRandomInteractT _o)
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
		VectorOffset optionsOffset = default;
		if (_o.Options != null)
		{
			Offset<IRandomInteractOption>[] array = new Offset<IRandomInteractOption>[_o.Options.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRandomInteractOption.Pack(builder, _o.Options[i]);
			}
			optionsOffset = CreateOptionsVector(builder, array);
		}
		return CreateIRandomInteract(builder, _o.RandomCount, optionsOffset);
	}
}
