using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IAllEntityGravityDirectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int AllConfigLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAllEntityGravityDirectionConfig GetRootAsIAllEntityGravityDirectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIAllEntityGravityDirectionConfig(_bb, default);
	}

	public static IAllEntityGravityDirectionConfig GetRootAsIAllEntityGravityDirectionConfig(ByteBuffer _bb, IAllEntityGravityDirectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAllEntityGravityDirectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityDirectionConfig? AllConfig(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityDirectionConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAllEntityGravityDirectionConfig> CreateIAllEntityGravityDirectionConfig(FlatBufferBuilder builder, VectorOffset AllConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddAllConfig(builder, AllConfigOffset);
		return EndIAllEntityGravityDirectionConfig(builder);
	}

	public static void StartIAllEntityGravityDirectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddAllConfig(FlatBufferBuilder builder, VectorOffset allConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, allConfigOffset.Value, 0);
	}

	public static VectorOffset CreateAllConfigVector(FlatBufferBuilder builder, Offset<IEntityDirectionConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAllConfigVectorBlock(FlatBufferBuilder builder, Offset<IEntityDirectionConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityDirectionConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityDirectionConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityDirectionConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAllConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityDirectionConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAllConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IAllEntityGravityDirectionConfig> EndIAllEntityGravityDirectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAllEntityGravityDirectionConfig>(builder.EndTable());
	}

	public IAllEntityGravityDirectionConfigT UnPack()
	{
		IAllEntityGravityDirectionConfigT allEntityGravityDirectionConfigT = new IAllEntityGravityDirectionConfigT();
		UnPackTo(allEntityGravityDirectionConfigT);
		return allEntityGravityDirectionConfigT;
	}

	public void UnPackTo(IAllEntityGravityDirectionConfigT _o)
	{
		_o.AllConfig = new List<IEntityDirectionConfigT>();
		for (int i = 0; i < AllConfigLength; i++)
		{
			_o.AllConfig.Add(AllConfig(i).HasValue ? AllConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<IAllEntityGravityDirectionConfig> Pack(FlatBufferBuilder builder, IAllEntityGravityDirectionConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset allConfigOffset = default;
		if (_o.AllConfig != null)
		{
			Offset<IEntityDirectionConfig>[] array = new Offset<IEntityDirectionConfig>[_o.AllConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityDirectionConfig.Pack(builder, _o.AllConfig[i]);
			}
			allConfigOffset = CreateAllConfigVector(builder, array);
		}
		return CreateIAllEntityGravityDirectionConfig(builder, allConfigOffset);
	}
}
