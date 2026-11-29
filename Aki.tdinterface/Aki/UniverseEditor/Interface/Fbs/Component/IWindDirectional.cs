using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWindDirectional : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWindSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWindSourceType.Directional;
			}
			return (EWindSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rot
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GradesLength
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

	public static IWindDirectional GetRootAsIWindDirectional(ByteBuffer _bb)
	{
		return GetRootAsIWindDirectional(_bb, default);
	}

	public static IWindDirectional GetRootAsIWindDirectional(ByteBuffer _bb, IWindDirectional obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWindDirectional __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWindDirectionalStateGrade? Grades(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IWindDirectionalStateGrade).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWindDirectional> CreateIWindDirectional(FlatBufferBuilder builder, EWindSourceType Type = EWindSourceType.Directional, Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>), VectorOffset GradesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGrades(builder, GradesOffset);
		AddRot(builder, RotOffset);
		AddType(builder, Type);
		return EndIWindDirectional(builder);
	}

	public static void StartIWindDirectional(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWindSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rotOffset.Value, 0);
	}

	public static void AddGrades(FlatBufferBuilder builder, VectorOffset gradesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gradesOffset.Value, 0);
	}

	public static VectorOffset CreateGradesVector(FlatBufferBuilder builder, Offset<IWindDirectionalStateGrade>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGradesVectorBlock(FlatBufferBuilder builder, Offset<IWindDirectionalStateGrade>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWindDirectionalStateGrade>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGradesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWindDirectionalStateGrade>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWindDirectionalStateGrade>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGradesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWindDirectionalStateGrade>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGradesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWindDirectional> EndIWindDirectional(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWindDirectional>(builder.EndTable());
	}

	public IWindDirectionalT UnPack()
	{
		IWindDirectionalT windDirectionalT = new IWindDirectionalT();
		UnPackTo(windDirectionalT);
		return windDirectionalT;
	}

	public void UnPackTo(IWindDirectionalT _o)
	{
		_o.Type = Type;
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
		_o.Grades = new List<IWindDirectionalStateGradeT>();
		for (int i = 0; i < GradesLength; i++)
		{
			_o.Grades.Add(Grades(i).HasValue ? Grades(i).Value.UnPack() : null);
		}
	}

	public static Offset<IWindDirectional> Pack(FlatBufferBuilder builder, IWindDirectionalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		VectorOffset gradesOffset = default;
		if (_o.Grades != null)
		{
			Offset<IWindDirectionalStateGrade>[] array = new Offset<IWindDirectionalStateGrade>[_o.Grades.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IWindDirectionalStateGrade.Pack(builder, _o.Grades[i]);
			}
			gradesOffset = CreateGradesVector(builder, array);
		}
		return CreateIWindDirectional(builder, _o.Type, rotOffset, gradesOffset);
	}
}
