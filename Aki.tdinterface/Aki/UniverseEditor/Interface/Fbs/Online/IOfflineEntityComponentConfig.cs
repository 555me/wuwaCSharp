using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Online;

public struct IOfflineEntityComponentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ComponentsLength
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

	public static IOfflineEntityComponentConfig GetRootAsIOfflineEntityComponentConfig(ByteBuffer _bb)
	{
		return GetRootAsIOfflineEntityComponentConfig(_bb, default);
	}

	public static IOfflineEntityComponentConfig GetRootAsIOfflineEntityComponentConfig(ByteBuffer _bb, IOfflineEntityComponentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOfflineEntityComponentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EComponent Components(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return EComponent.AirWallSpawnerComponent;
		}
		return (EComponent)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EComponent> GetComponentsBytes()
	{
		return __p.__vector_as_span<EComponent>(4, 1);
	}

	public EComponent[] GetComponentsArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EComponent[] array = new EComponent[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EComponent)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IOfflineEntityComponentConfig> CreateIOfflineEntityComponentConfig(FlatBufferBuilder builder, VectorOffset ComponentsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddComponents(builder, ComponentsOffset);
		return EndIOfflineEntityComponentConfig(builder);
	}

	public static void StartIOfflineEntityComponentConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddComponents(FlatBufferBuilder builder, VectorOffset componentsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, componentsOffset.Value, 0);
	}

	public static VectorOffset CreateComponentsVector(FlatBufferBuilder builder, EComponent[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateComponentsVectorBlock(FlatBufferBuilder builder, EComponent[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EComponent>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateComponentsVectorBlock(FlatBufferBuilder builder, ArraySegment<EComponent> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EComponent>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateComponentsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EComponent>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartComponentsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<IOfflineEntityComponentConfig> EndIOfflineEntityComponentConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOfflineEntityComponentConfig>(builder.EndTable());
	}

	public IOfflineEntityComponentConfigT UnPack()
	{
		IOfflineEntityComponentConfigT offlineEntityComponentConfigT = new IOfflineEntityComponentConfigT();
		UnPackTo(offlineEntityComponentConfigT);
		return offlineEntityComponentConfigT;
	}

	public void UnPackTo(IOfflineEntityComponentConfigT _o)
	{
		_o.Components = new List<EComponent>();
		for (int i = 0; i < ComponentsLength; i++)
		{
			_o.Components.Add(Components(i));
		}
	}

	public static Offset<IOfflineEntityComponentConfig> Pack(FlatBufferBuilder builder, IOfflineEntityComponentConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset componentsOffset = default;
		if (_o.Components != null)
		{
			EComponent[] data = _o.Components.ToArray();
			componentsOffset = CreateComponentsVector(builder, data);
		}
		return CreateIOfflineEntityComponentConfig(builder, componentsOffset);
	}
}
