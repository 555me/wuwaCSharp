using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcMoveType.Spline;
			}
			return (EPasserbyNpcMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RoutesLength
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

	public static IPasserbyNpcSplineMove GetRootAsIPasserbyNpcSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSplineMove(_bb, default);
	}

	public static IPasserbyNpcSplineMove GetRootAsIPasserbyNpcSplineMove(ByteBuffer _bb, IPasserbyNpcSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPasserbyNpcSpline? Routes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPasserbyNpcSpline).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPasserbyNpcSplineMove> CreateIPasserbyNpcSplineMove(FlatBufferBuilder builder, EPasserbyNpcMoveType Type = EPasserbyNpcMoveType.Spline, VectorOffset RoutesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRoutes(builder, RoutesOffset);
		AddType(builder, Type);
		return EndIPasserbyNpcSplineMove(builder);
	}

	public static void StartIPasserbyNpcSplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoutes(FlatBufferBuilder builder, VectorOffset routesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, routesOffset.Value, 0);
	}

	public static VectorOffset CreateRoutesVector(FlatBufferBuilder builder, Offset<IPasserbyNpcSpline>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoutesVectorBlock(FlatBufferBuilder builder, Offset<IPasserbyNpcSpline>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPasserbyNpcSpline>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoutesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPasserbyNpcSpline>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPasserbyNpcSpline>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoutesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPasserbyNpcSpline>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoutesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPasserbyNpcSplineMove> EndIPasserbyNpcSplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSplineMove>(builder.EndTable());
	}

	public IPasserbyNpcSplineMoveT UnPack()
	{
		IPasserbyNpcSplineMoveT passerbyNpcSplineMoveT = new IPasserbyNpcSplineMoveT();
		UnPackTo(passerbyNpcSplineMoveT);
		return passerbyNpcSplineMoveT;
	}

	public void UnPackTo(IPasserbyNpcSplineMoveT _o)
	{
		_o.Type = Type;
		_o.Routes = new List<IPasserbyNpcSplineT>();
		for (int i = 0; i < RoutesLength; i++)
		{
			_o.Routes.Add(Routes(i).HasValue ? Routes(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPasserbyNpcSplineMove> Pack(FlatBufferBuilder builder, IPasserbyNpcSplineMoveT _o)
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
		VectorOffset routesOffset = default;
		if (_o.Routes != null)
		{
			Offset<IPasserbyNpcSpline>[] array = new Offset<IPasserbyNpcSpline>[_o.Routes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPasserbyNpcSpline.Pack(builder, _o.Routes[i]);
			}
			routesOffset = CreateRoutesVector(builder, array);
		}
		return CreateIPasserbyNpcSplineMove(builder, _o.Type, routesOffset);
	}
}
