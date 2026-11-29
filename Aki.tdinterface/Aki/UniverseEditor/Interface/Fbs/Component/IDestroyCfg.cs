using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDestroyCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConditionsTypeLength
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

	public int ConditionsLength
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

	public bool StopPhysicAfterDestroyed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IDestroyCfg GetRootAsIDestroyCfg(ByteBuffer _bb)
	{
		return GetRootAsIDestroyCfg(_bb, default);
	}

	public static IDestroyCfg GetRootAsIDestroyCfg(ByteBuffer _bb, IDestroyCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTeleControlDestroyCondition ConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TTeleControlDestroyCondition.NONE;
		}
		return (TTeleControlDestroyCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTeleControlDestroyCondition> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<TTeleControlDestroyCondition>(4, 1);
	}

	public TTeleControlDestroyCondition[] GetConditionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTeleControlDestroyCondition[] array = new TTeleControlDestroyCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTeleControlDestroyCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Conditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IDestroyCfg> CreateIDestroyCfg(FlatBufferBuilder builder, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset), bool StopPhysicAfterDestroyed = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddNullMask(builder, NullMask);
		AddStopPhysicAfterDestroyed(builder, StopPhysicAfterDestroyed);
		return EndIDestroyCfg(builder);
	}

	public static void StartIDestroyCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddConditionsType(FlatBufferBuilder builder, VectorOffset conditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, TTeleControlDestroyCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TTeleControlDestroyCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTeleControlDestroyCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTeleControlDestroyCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTeleControlDestroyCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTeleControlDestroyCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddStopPhysicAfterDestroyed(FlatBufferBuilder builder, bool stopPhysicAfterDestroyed)
	{
		builder.AddBool(2, stopPhysicAfterDestroyed, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDestroyCfg> EndIDestroyCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyCfg>(builder.EndTable());
	}

	public IDestroyCfgT UnPack()
	{
		IDestroyCfgT destroyCfgT = new IDestroyCfgT();
		UnPackTo(destroyCfgT);
		return destroyCfgT;
	}

	public void UnPackTo(IDestroyCfgT _o)
	{
		_o.Conditions = new List<TTeleControlDestroyConditionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			TTeleControlDestroyConditionUnion tTeleControlDestroyConditionUnion = new TTeleControlDestroyConditionUnion();
			tTeleControlDestroyConditionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case TTeleControlDestroyCondition.ICreateBulletDestroyCondition:
				tTeleControlDestroyConditionUnion.Value = (this.Conditions<ICreateBulletDestroyCondition>(i).HasValue ? this.Conditions<ICreateBulletDestroyCondition>(i).Value.UnPack() : null);
				break;
			case TTeleControlDestroyCondition.ILetGoDestroyCondition:
				tTeleControlDestroyConditionUnion.Value = (this.Conditions<ILetGoDestroyCondition>(i).HasValue ? this.Conditions<ILetGoDestroyCondition>(i).Value.UnPack() : null);
				break;
			case TTeleControlDestroyCondition.IThrowDestroyCondition:
				tTeleControlDestroyConditionUnion.Value = (this.Conditions<IThrowDestroyCondition>(i).HasValue ? this.Conditions<IThrowDestroyCondition>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(tTeleControlDestroyConditionUnion);
		}
		_o.StopPhysicAfterDestroyed = StopPhysicAfterDestroyed;
		_o.NullMask = NullMask;
	}

	public static Offset<IDestroyCfg> Pack(FlatBufferBuilder builder, IDestroyCfgT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset conditions_typeOffset = default;
		if (_o.Conditions != null)
		{
			TTeleControlDestroyCondition[] array = new TTeleControlDestroyCondition[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Conditions[i].Type;
			}
			conditions_typeOffset = CreateConditionsTypeVector(builder, array);
		}
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			int[] array2 = new int[_o.Conditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTeleControlDestroyConditionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateIDestroyCfg(builder, conditions_typeOffset, conditionsOffset, _o.StopPhysicAfterDestroyed, _o.NullMask);
	}
}
