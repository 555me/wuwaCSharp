using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerRelativeAngle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IVectorInfo? BaseVector
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EVectorSpace BaseVectorSpace
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EVectorSpace.World;
			}
			return (EVectorSpace)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ValidAngleRangesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ICheckPlayerRelativeAngle GetRootAsICheckPlayerRelativeAngle(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerRelativeAngle(_bb, default);
	}

	public static ICheckPlayerRelativeAngle GetRootAsICheckPlayerRelativeAngle(ByteBuffer _bb, ICheckPlayerRelativeAngle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerRelativeAngle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAngleRange? ValidAngleRanges(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IAngleRange).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICheckPlayerRelativeAngle> CreateICheckPlayerRelativeAngle(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TargetEntityId = 0, Offset<IVectorInfo> BaseVectorOffset = default(Offset<IVectorInfo>), EVectorSpace BaseVectorSpace = EVectorSpace.World, VectorOffset ValidAngleRangesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddValidAngleRanges(builder, ValidAngleRangesOffset);
		AddBaseVector(builder, BaseVectorOffset);
		AddTargetEntityId(builder, TargetEntityId);
		AddNullMask(builder, NullMask);
		AddBaseVectorSpace(builder, BaseVectorSpace);
		AddType(builder, Type);
		return EndICheckPlayerRelativeAngle(builder);
	}

	public static void StartICheckPlayerRelativeAngle(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(1, targetEntityId, 0);
	}

	public static void AddBaseVector(FlatBufferBuilder builder, Offset<IVectorInfo> baseVectorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, baseVectorOffset.Value, 0);
	}

	public static void AddBaseVectorSpace(FlatBufferBuilder builder, EVectorSpace baseVectorSpace)
	{
		builder.AddByte(3, (byte)baseVectorSpace, (byte)0);
	}

	public static void AddValidAngleRanges(FlatBufferBuilder builder, VectorOffset validAngleRangesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, validAngleRangesOffset.Value, 0);
	}

	public static VectorOffset CreateValidAngleRangesVector(FlatBufferBuilder builder, Offset<IAngleRange>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValidAngleRangesVectorBlock(FlatBufferBuilder builder, Offset<IAngleRange>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAngleRange>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidAngleRangesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAngleRange>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAngleRange>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValidAngleRangesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAngleRange>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValidAngleRangesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICheckPlayerRelativeAngle> EndICheckPlayerRelativeAngle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerRelativeAngle>(builder.EndTable());
	}

	public ICheckPlayerRelativeAngleT UnPack()
	{
		ICheckPlayerRelativeAngleT checkPlayerRelativeAngleT = new ICheckPlayerRelativeAngleT();
		UnPackTo(checkPlayerRelativeAngleT);
		return checkPlayerRelativeAngleT;
	}

	public void UnPackTo(ICheckPlayerRelativeAngleT _o)
	{
		_o.Type = Type;
		_o.TargetEntityId = TargetEntityId;
		_o.BaseVector = (BaseVector.HasValue ? BaseVector.Value.UnPack() : null);
		_o.BaseVectorSpace = BaseVectorSpace;
		_o.ValidAngleRanges = new List<IAngleRangeT>();
		for (int i = 0; i < ValidAngleRangesLength; i++)
		{
			_o.ValidAngleRanges.Add(ValidAngleRanges(i).HasValue ? ValidAngleRanges(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckPlayerRelativeAngle> Pack(FlatBufferBuilder builder, ICheckPlayerRelativeAngleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> baseVectorOffset = ((_o.BaseVector == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.BaseVector));
		VectorOffset validAngleRangesOffset = default;
		if (_o.ValidAngleRanges != null)
		{
			Offset<IAngleRange>[] array = new Offset<IAngleRange>[_o.ValidAngleRanges.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAngleRange.Pack(builder, _o.ValidAngleRanges[i]);
			}
			validAngleRangesOffset = CreateValidAngleRangesVector(builder, array);
		}
		return CreateICheckPlayerRelativeAngle(builder, _o.Type, _o.TargetEntityId, baseVectorOffset, _o.BaseVectorSpace, validAngleRangesOffset, _o.NullMask);
	}
}
