using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorConstraintConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DisableInputLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IMotorConstraintConfig GetRootAsIMotorConstraintConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorConstraintConfig(_bb, default);
	}

	public static IMotorConstraintConfig GetRootAsIMotorConstraintConfig(ByteBuffer _bb, IMotorConstraintConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorConstraintConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EPlayerInputConstraintType DisableInput(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EPlayerInputConstraintType.Left;
		}
		return (EPlayerInputConstraintType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EPlayerInputConstraintType> GetDisableInputBytes()
	{
		return __p.__vector_as_span<EPlayerInputConstraintType>(4, 1);
	}

	public EPlayerInputConstraintType[] GetDisableInputArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EPlayerInputConstraintType[] array = new EPlayerInputConstraintType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EPlayerInputConstraintType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IMotorConstraintConfig> CreateIMotorConstraintConfig(FlatBufferBuilder builder, VectorOffset DisableInputOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisableInput(builder, DisableInputOffset);
		AddNullMask(builder, NullMask);
		return EndIMotorConstraintConfig(builder);
	}

	public static void StartIMotorConstraintConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDisableInput(FlatBufferBuilder builder, VectorOffset disableInputOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, disableInputOffset.Value, 0);
	}

	public static VectorOffset CreateDisableInputVector(FlatBufferBuilder builder, EPlayerInputConstraintType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, EPlayerInputConstraintType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EPlayerInputConstraintType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, ArraySegment<EPlayerInputConstraintType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EPlayerInputConstraintType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableInputVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EPlayerInputConstraintType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisableInputVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IMotorConstraintConfig> EndIMotorConstraintConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorConstraintConfig>(builder.EndTable());
	}

	public IMotorConstraintConfigT UnPack()
	{
		IMotorConstraintConfigT motorConstraintConfigT = new IMotorConstraintConfigT();
		UnPackTo(motorConstraintConfigT);
		return motorConstraintConfigT;
	}

	public void UnPackTo(IMotorConstraintConfigT _o)
	{
		_o.DisableInput = new List<EPlayerInputConstraintType>();
		for (int i = 0; i < DisableInputLength; i++)
		{
			_o.DisableInput.Add(DisableInput(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorConstraintConfig> Pack(FlatBufferBuilder builder, IMotorConstraintConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset disableInputOffset = default;
		if (_o.DisableInput != null)
		{
			EPlayerInputConstraintType[] data = _o.DisableInput.ToArray();
			disableInputOffset = CreateDisableInputVector(builder, data);
		}
		return CreateIMotorConstraintConfig(builder, disableInputOffset, _o.NullMask);
	}
}
