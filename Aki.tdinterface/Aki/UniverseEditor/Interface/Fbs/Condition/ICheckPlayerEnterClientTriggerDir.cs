using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerEnterClientTriggerDir : IFlatbufferObject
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

	public ECheckEnterClientTriggerTargetType TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECheckEnterClientTriggerTargetType.Player;
			}
			return (ECheckEnterClientTriggerTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DirConfigsTypeLength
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

	public int DirConfigsLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static ICheckPlayerEnterClientTriggerDir GetRootAsICheckPlayerEnterClientTriggerDir(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerEnterClientTriggerDir(_bb, default);
	}

	public static ICheckPlayerEnterClientTriggerDir GetRootAsICheckPlayerEnterClientTriggerDir(ByteBuffer _bb, ICheckPlayerEnterClientTriggerDir obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerEnterClientTriggerDir __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TCheckEnterTriggerDirType DirConfigsType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TCheckEnterTriggerDirType.NONE;
		}
		return (TCheckEnterTriggerDirType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TCheckEnterTriggerDirType> GetDirConfigsTypeBytes()
	{
		return __p.__vector_as_span<TCheckEnterTriggerDirType>(8, 1);
	}

	public TCheckEnterTriggerDirType[] GetDirConfigsTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TCheckEnterTriggerDirType[] array = new TCheckEnterTriggerDirType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TCheckEnterTriggerDirType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? DirConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICheckPlayerEnterClientTriggerDir> CreateICheckPlayerEnterClientTriggerDir(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECheckEnterClientTriggerTargetType TargetType = ECheckEnterClientTriggerTargetType.Player, VectorOffset DirConfigs_typeOffset = default(VectorOffset), VectorOffset DirConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDirConfigs(builder, DirConfigsOffset);
		AddDirConfigsType(builder, DirConfigs_typeOffset);
		AddNullMask(builder, NullMask);
		AddTargetType(builder, TargetType);
		AddType(builder, Type);
		return EndICheckPlayerEnterClientTriggerDir(builder);
	}

	public static void StartICheckPlayerEnterClientTriggerDir(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, ECheckEnterClientTriggerTargetType targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddDirConfigsType(FlatBufferBuilder builder, VectorOffset dirConfigsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, dirConfigsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateDirConfigsTypeVector(FlatBufferBuilder builder, TCheckEnterTriggerDirType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsTypeVectorBlock(FlatBufferBuilder builder, TCheckEnterTriggerDirType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TCheckEnterTriggerDirType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TCheckEnterTriggerDirType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TCheckEnterTriggerDirType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TCheckEnterTriggerDirType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDirConfigsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddDirConfigs(FlatBufferBuilder builder, VectorOffset dirConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, dirConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateDirConfigsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDirConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDirConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICheckPlayerEnterClientTriggerDir> EndICheckPlayerEnterClientTriggerDir(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerEnterClientTriggerDir>(builder.EndTable());
	}

	public ICheckPlayerEnterClientTriggerDirT UnPack()
	{
		ICheckPlayerEnterClientTriggerDirT checkPlayerEnterClientTriggerDirT = new ICheckPlayerEnterClientTriggerDirT();
		UnPackTo(checkPlayerEnterClientTriggerDirT);
		return checkPlayerEnterClientTriggerDirT;
	}

	public void UnPackTo(ICheckPlayerEnterClientTriggerDirT _o)
	{
		_o.Type = Type;
		_o.TargetType = TargetType;
		_o.DirConfigs = new List<TCheckEnterTriggerDirTypeUnion>();
		for (int i = 0; i < DirConfigsLength; i++)
		{
			TCheckEnterTriggerDirTypeUnion tCheckEnterTriggerDirTypeUnion = new TCheckEnterTriggerDirTypeUnion();
			tCheckEnterTriggerDirTypeUnion.Type = DirConfigsType(i);
			switch (DirConfigsType(i))
			{
			case TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeForwardAngle:
				tCheckEnterTriggerDirTypeUnion.Value = (this.DirConfigs<ICheckEnterTriggerDirTypeForwardAngle>(i).HasValue ? this.DirConfigs<ICheckEnterTriggerDirTypeForwardAngle>(i).Value.UnPack() : null);
				break;
			case TCheckEnterTriggerDirType.ICheckEnterTriggerDirTypeVelocityDirAngle:
				tCheckEnterTriggerDirTypeUnion.Value = (this.DirConfigs<ICheckEnterTriggerDirTypeVelocityDirAngle>(i).HasValue ? this.DirConfigs<ICheckEnterTriggerDirTypeVelocityDirAngle>(i).Value.UnPack() : null);
				break;
			}
			_o.DirConfigs.Add(tCheckEnterTriggerDirTypeUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckPlayerEnterClientTriggerDir> Pack(FlatBufferBuilder builder, ICheckPlayerEnterClientTriggerDirT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset dirConfigs_typeOffset = default;
		if (_o.DirConfigs != null)
		{
			TCheckEnterTriggerDirType[] array = new TCheckEnterTriggerDirType[_o.DirConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.DirConfigs[i].Type;
			}
			dirConfigs_typeOffset = CreateDirConfigsTypeVector(builder, array);
		}
		VectorOffset dirConfigsOffset = default;
		if (_o.DirConfigs != null)
		{
			int[] array2 = new int[_o.DirConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TCheckEnterTriggerDirTypeUnion.Pack(builder, _o.DirConfigs[j]);
			}
			dirConfigsOffset = CreateDirConfigsVector(builder, array2);
		}
		return CreateICheckPlayerEnterClientTriggerDir(builder, _o.Type, _o.TargetType, dirConfigs_typeOffset, dirConfigsOffset, _o.NullMask);
	}
}
