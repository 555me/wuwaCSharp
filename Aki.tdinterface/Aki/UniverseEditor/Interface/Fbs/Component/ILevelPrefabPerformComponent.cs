using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelPrefabPerformComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int TowardEntityLength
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

	public ILevelPrefabParamsConfig? PrefabParams
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPrefabParamsConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CompTransformLength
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

	public static ILevelPrefabPerformComponent GetRootAsILevelPrefabPerformComponent(ByteBuffer _bb)
	{
		return GetRootAsILevelPrefabPerformComponent(_bb, default);
	}

	public static ILevelPrefabPerformComponent GetRootAsILevelPrefabPerformComponent(ByteBuffer _bb, ILevelPrefabPerformComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPrefabPerformComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITowardEntityConfig? TowardEntity(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITowardEntityConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPrefabCompTransform? CompTransform(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPrefabCompTransform).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPrefabPerformComponent> CreateILevelPrefabPerformComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset TowardEntityOffset = default(VectorOffset), Offset<ILevelPrefabParamsConfig> PrefabParamsOffset = default(Offset<ILevelPrefabParamsConfig>), VectorOffset CompTransformOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCompTransform(builder, CompTransformOffset);
		AddPrefabParams(builder, PrefabParamsOffset);
		AddTowardEntity(builder, TowardEntityOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndILevelPrefabPerformComponent(builder);
	}

	public static void StartILevelPrefabPerformComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTowardEntity(FlatBufferBuilder builder, VectorOffset towardEntityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, towardEntityOffset.Value, 0);
	}

	public static VectorOffset CreateTowardEntityVector(FlatBufferBuilder builder, Offset<ITowardEntityConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTowardEntityVectorBlock(FlatBufferBuilder builder, Offset<ITowardEntityConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITowardEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTowardEntityVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITowardEntityConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITowardEntityConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTowardEntityVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITowardEntityConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTowardEntityVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPrefabParams(FlatBufferBuilder builder, Offset<ILevelPrefabParamsConfig> prefabParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, prefabParamsOffset.Value, 0);
	}

	public static void AddCompTransform(FlatBufferBuilder builder, VectorOffset compTransformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, compTransformOffset.Value, 0);
	}

	public static VectorOffset CreateCompTransformVector(FlatBufferBuilder builder, Offset<IPrefabCompTransform>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCompTransformVectorBlock(FlatBufferBuilder builder, Offset<IPrefabCompTransform>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPrefabCompTransform>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompTransformVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPrefabCompTransform>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPrefabCompTransform>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCompTransformVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPrefabCompTransform>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCompTransformVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelPrefabPerformComponent> EndILevelPrefabPerformComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPrefabPerformComponent>(builder.EndTable());
	}

	public ILevelPrefabPerformComponentT UnPack()
	{
		ILevelPrefabPerformComponentT levelPrefabPerformComponentT = new ILevelPrefabPerformComponentT();
		UnPackTo(levelPrefabPerformComponentT);
		return levelPrefabPerformComponentT;
	}

	public void UnPackTo(ILevelPrefabPerformComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TowardEntity = new List<ITowardEntityConfigT>();
		for (int i = 0; i < TowardEntityLength; i++)
		{
			_o.TowardEntity.Add(TowardEntity(i).HasValue ? TowardEntity(i).Value.UnPack() : null);
		}
		_o.PrefabParams = (PrefabParams.HasValue ? PrefabParams.Value.UnPack() : null);
		_o.CompTransform = new List<IPrefabCompTransformT>();
		for (int j = 0; j < CompTransformLength; j++)
		{
			_o.CompTransform.Add(CompTransform(j).HasValue ? CompTransform(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPrefabPerformComponent> Pack(FlatBufferBuilder builder, ILevelPrefabPerformComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset towardEntityOffset = default;
		if (_o.TowardEntity != null)
		{
			Offset<ITowardEntityConfig>[] array = new Offset<ITowardEntityConfig>[_o.TowardEntity.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITowardEntityConfig.Pack(builder, _o.TowardEntity[i]);
			}
			towardEntityOffset = CreateTowardEntityVector(builder, array);
		}
		Offset<ILevelPrefabParamsConfig> prefabParamsOffset = ((_o.PrefabParams == null) ? default(Offset<ILevelPrefabParamsConfig>) : ILevelPrefabParamsConfig.Pack(builder, _o.PrefabParams));
		VectorOffset compTransformOffset = default;
		if (_o.CompTransform != null)
		{
			Offset<IPrefabCompTransform>[] array2 = new Offset<IPrefabCompTransform>[_o.CompTransform.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IPrefabCompTransform.Pack(builder, _o.CompTransform[j]);
			}
			compTransformOffset = CreateCompTransformVector(builder, array2);
		}
		return CreateILevelPrefabPerformComponent(builder, _o.Disabled, towardEntityOffset, prefabParamsOffset, compTransformOffset, _o.NullMask);
	}
}
