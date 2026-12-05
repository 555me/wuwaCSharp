using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBulletCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CreateConditionsTypeLength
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

	public int CreateConditionsLength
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

	public static IBulletCfg GetRootAsIBulletCfg(ByteBuffer _bb)
	{
		return GetRootAsIBulletCfg(_bb, default);
	}

	public static IBulletCfg GetRootAsIBulletCfg(ByteBuffer _bb, IBulletCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TBulletCreateCondition CreateConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TBulletCreateCondition.NONE;
		}
		return (TBulletCreateCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TBulletCreateCondition> GetCreateConditionsTypeBytes()
	{
		return __p.__vector_as_span<TBulletCreateCondition>(4, 1);
	}

	public TBulletCreateCondition[] GetCreateConditionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TBulletCreateCondition[] array = new TBulletCreateCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TBulletCreateCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? CreateConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IBulletCfg> CreateIBulletCfg(FlatBufferBuilder builder, VectorOffset CreateConditions_typeOffset = default(VectorOffset), VectorOffset CreateConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCreateConditions(builder, CreateConditionsOffset);
		AddCreateConditionsType(builder, CreateConditions_typeOffset);
		return EndIBulletCfg(builder);
	}

	public static void StartIBulletCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCreateConditionsType(FlatBufferBuilder builder, VectorOffset createConditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, createConditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateCreateConditionsTypeVector(FlatBufferBuilder builder, TBulletCreateCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TBulletCreateCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TBulletCreateCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TBulletCreateCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TBulletCreateCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TBulletCreateCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCreateConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddCreateConditions(FlatBufferBuilder builder, VectorOffset createConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, createConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateCreateConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCreateConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBulletCfg> EndIBulletCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBulletCfg>(builder.EndTable());
	}

	public IBulletCfgT UnPack()
	{
		IBulletCfgT bulletCfgT = new IBulletCfgT();
		UnPackTo(bulletCfgT);
		return bulletCfgT;
	}

	public void UnPackTo(IBulletCfgT _o)
	{
		_o.CreateConditions = new List<TBulletCreateConditionUnion>();
		for (int i = 0; i < CreateConditionsLength; i++)
		{
			TBulletCreateConditionUnion tBulletCreateConditionUnion = new TBulletCreateConditionUnion();
			tBulletCreateConditionUnion.Type = CreateConditionsType(i);
			switch (CreateConditionsType(i))
			{
			case TBulletCreateCondition.IOnCollisionCondition:
				tBulletCreateConditionUnion.Value = (this.CreateConditions<IOnCollisionCondition>(i).HasValue ? this.CreateConditions<IOnCollisionCondition>(i).Value.UnPack() : null);
				break;
			case TBulletCreateCondition.IOnHitCondition:
				tBulletCreateConditionUnion.Value = (this.CreateConditions<IOnHitCondition>(i).HasValue ? this.CreateConditions<IOnHitCondition>(i).Value.UnPack() : null);
				break;
			case TBulletCreateCondition.IOnMatchingCondition:
				tBulletCreateConditionUnion.Value = (this.CreateConditions<IOnMatchingCondition>(i).HasValue ? this.CreateConditions<IOnMatchingCondition>(i).Value.UnPack() : null);
				break;
			case TBulletCreateCondition.IOnOpenGravityCollisionCondition:
				tBulletCreateConditionUnion.Value = (this.CreateConditions<IOnOpenGravityCollisionCondition>(i).HasValue ? this.CreateConditions<IOnOpenGravityCollisionCondition>(i).Value.UnPack() : null);
				break;
			case TBulletCreateCondition.IOnThrowTriggerTimeCondition:
				tBulletCreateConditionUnion.Value = (this.CreateConditions<IOnThrowTriggerTimeCondition>(i).HasValue ? this.CreateConditions<IOnThrowTriggerTimeCondition>(i).Value.UnPack() : null);
				break;
			}
			_o.CreateConditions.Add(tBulletCreateConditionUnion);
		}
	}

	public static Offset<IBulletCfg> Pack(FlatBufferBuilder builder, IBulletCfgT _o)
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
		VectorOffset createConditions_typeOffset = default;
		if (_o.CreateConditions != null)
		{
			TBulletCreateCondition[] array = new TBulletCreateCondition[_o.CreateConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.CreateConditions[i].Type;
			}
			createConditions_typeOffset = CreateCreateConditionsTypeVector(builder, array);
		}
		VectorOffset createConditionsOffset = default;
		if (_o.CreateConditions != null)
		{
			int[] array2 = new int[_o.CreateConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TBulletCreateConditionUnion.Pack(builder, _o.CreateConditions[j]);
			}
			createConditionsOffset = CreateCreateConditionsVector(builder, array2);
		}
		return CreateIBulletCfg(builder, createConditions_typeOffset, createConditionsOffset);
	}
}
