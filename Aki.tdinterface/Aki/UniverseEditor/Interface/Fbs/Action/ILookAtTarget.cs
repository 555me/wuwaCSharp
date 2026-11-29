using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILookAtTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDefaultLookAtType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDefaultLookAtType.LookAtBubbleEntity;
			}
			return (EDefaultLookAtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LookAtConfigsLength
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

	public static ILookAtTarget GetRootAsILookAtTarget(ByteBuffer _bb)
	{
		return GetRootAsILookAtTarget(_bb, default);
	}

	public static ILookAtTarget GetRootAsILookAtTarget(ByteBuffer _bb, ILookAtTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILookAtTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INpcLookAtConfig? LookAtConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INpcLookAtConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILookAtTarget> CreateILookAtTarget(FlatBufferBuilder builder, EDefaultLookAtType Type = EDefaultLookAtType.LookAtBubbleEntity, VectorOffset LookAtConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLookAtConfigs(builder, LookAtConfigsOffset);
		AddType(builder, Type);
		return EndILookAtTarget(builder);
	}

	public static void StartILookAtTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDefaultLookAtType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLookAtConfigs(FlatBufferBuilder builder, VectorOffset lookAtConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, lookAtConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateLookAtConfigsVector(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, Offset<INpcLookAtConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INpcLookAtConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INpcLookAtConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLookAtConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INpcLookAtConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLookAtConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILookAtTarget> EndILookAtTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILookAtTarget>(builder.EndTable());
	}

	public ILookAtTargetT UnPack()
	{
		ILookAtTargetT lookAtTargetT = new ILookAtTargetT();
		UnPackTo(lookAtTargetT);
		return lookAtTargetT;
	}

	public void UnPackTo(ILookAtTargetT _o)
	{
		_o.Type = Type;
		_o.LookAtConfigs = new List<INpcLookAtConfigT>();
		for (int i = 0; i < LookAtConfigsLength; i++)
		{
			_o.LookAtConfigs.Add(LookAtConfigs(i).HasValue ? LookAtConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILookAtTarget> Pack(FlatBufferBuilder builder, ILookAtTargetT _o)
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
		VectorOffset lookAtConfigsOffset = default;
		if (_o.LookAtConfigs != null)
		{
			Offset<INpcLookAtConfig>[] array = new Offset<INpcLookAtConfig>[_o.LookAtConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INpcLookAtConfig.Pack(builder, _o.LookAtConfigs[i]);
			}
			lookAtConfigsOffset = CreateLookAtConfigsVector(builder, array);
		}
		return CreateILookAtTarget(builder, _o.Type, lookAtConfigsOffset);
	}
}
