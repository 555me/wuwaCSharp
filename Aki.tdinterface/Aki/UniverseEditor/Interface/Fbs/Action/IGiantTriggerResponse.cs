using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGiantTriggerResponse : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResponseFunctionsTypeLength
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

	public int ResponseFunctionsLength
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

	public static IGiantTriggerResponse GetRootAsIGiantTriggerResponse(ByteBuffer _bb)
	{
		return GetRootAsIGiantTriggerResponse(_bb, default);
	}

	public static IGiantTriggerResponse GetRootAsIGiantTriggerResponse(ByteBuffer _bb, IGiantTriggerResponse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantTriggerResponse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TGiantResponseFunction ResponseFunctionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TGiantResponseFunction.NONE;
		}
		return (TGiantResponseFunction)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TGiantResponseFunction> GetResponseFunctionsTypeBytes()
	{
		return __p.__vector_as_span<TGiantResponseFunction>(4, 1);
	}

	public TGiantResponseFunction[] GetResponseFunctionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TGiantResponseFunction[] array = new TGiantResponseFunction[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TGiantResponseFunction)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ResponseFunctions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IGiantTriggerResponse> CreateIGiantTriggerResponse(FlatBufferBuilder builder, VectorOffset ResponseFunctions_typeOffset = default(VectorOffset), VectorOffset ResponseFunctionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddResponseFunctions(builder, ResponseFunctionsOffset);
		AddResponseFunctionsType(builder, ResponseFunctions_typeOffset);
		return EndIGiantTriggerResponse(builder);
	}

	public static void StartIGiantTriggerResponse(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddResponseFunctionsType(FlatBufferBuilder builder, VectorOffset responseFunctionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, responseFunctionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateResponseFunctionsTypeVector(FlatBufferBuilder builder, TGiantResponseFunction[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsTypeVectorBlock(FlatBufferBuilder builder, TGiantResponseFunction[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TGiantResponseFunction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TGiantResponseFunction> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TGiantResponseFunction>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TGiantResponseFunction>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResponseFunctionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddResponseFunctions(FlatBufferBuilder builder, VectorOffset responseFunctionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, responseFunctionsOffset.Value, 0);
	}

	public static VectorOffset CreateResponseFunctionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResponseFunctionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResponseFunctionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGiantTriggerResponse> EndIGiantTriggerResponse(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantTriggerResponse>(builder.EndTable());
	}

	public IGiantTriggerResponseT UnPack()
	{
		IGiantTriggerResponseT giantTriggerResponseT = new IGiantTriggerResponseT();
		UnPackTo(giantTriggerResponseT);
		return giantTriggerResponseT;
	}

	public void UnPackTo(IGiantTriggerResponseT _o)
	{
		_o.ResponseFunctions = new List<TGiantResponseFunctionUnion>();
		for (int i = 0; i < ResponseFunctionsLength; i++)
		{
			TGiantResponseFunctionUnion tGiantResponseFunctionUnion = new TGiantResponseFunctionUnion();
			tGiantResponseFunctionUnion.Type = ResponseFunctionsType(i);
			switch (ResponseFunctionsType(i))
			{
			case TGiantResponseFunction.IGiantResponsePlayAnimation:
				tGiantResponseFunctionUnion.Value = (this.ResponseFunctions<IGiantResponsePlayAnimation>(i).HasValue ? this.ResponseFunctions<IGiantResponsePlayAnimation>(i).Value.UnPack() : null);
				break;
			case TGiantResponseFunction.IGiantResponsePlayFlow:
				tGiantResponseFunctionUnion.Value = (this.ResponseFunctions<IGiantResponsePlayFlow>(i).HasValue ? this.ResponseFunctions<IGiantResponsePlayFlow>(i).Value.UnPack() : null);
				break;
			}
			_o.ResponseFunctions.Add(tGiantResponseFunctionUnion);
		}
	}

	public static Offset<IGiantTriggerResponse> Pack(FlatBufferBuilder builder, IGiantTriggerResponseT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset responseFunctions_typeOffset = default;
		if (_o.ResponseFunctions != null)
		{
			TGiantResponseFunction[] array = new TGiantResponseFunction[_o.ResponseFunctions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.ResponseFunctions[i].Type;
			}
			responseFunctions_typeOffset = CreateResponseFunctionsTypeVector(builder, array);
		}
		VectorOffset responseFunctionsOffset = default;
		if (_o.ResponseFunctions != null)
		{
			int[] array2 = new int[_o.ResponseFunctions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TGiantResponseFunctionUnion.Pack(builder, _o.ResponseFunctions[j]);
			}
			responseFunctionsOffset = CreateResponseFunctionsVector(builder, array2);
		}
		return CreateIGiantTriggerResponse(builder, responseFunctions_typeOffset, responseFunctionsOffset);
	}
}
