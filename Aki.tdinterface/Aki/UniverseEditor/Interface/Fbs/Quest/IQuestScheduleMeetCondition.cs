using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleMeetCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VarsTypeLength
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

	public int VarsLength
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

	public ETimeLeftIconType IconType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ETimeLeftIconType.AkiWorld;
			}
			return (ETimeLeftIconType)__p.bb.Get(num + __p.bb_pos);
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

	public static IQuestScheduleMeetCondition GetRootAsIQuestScheduleMeetCondition(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleMeetCondition(_bb, default);
	}

	public static IQuestScheduleMeetCondition GetRootAsIQuestScheduleMeetCondition(ByteBuffer _bb, IQuestScheduleMeetCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleMeetCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TVarRef VarsType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TVarRef.NONE;
		}
		return (TVarRef)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVarRef> GetVarsTypeBytes()
	{
		return __p.__vector_as_span<TVarRef>(8, 1);
	}

	public TVarRef[] GetVarsTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVarRef[] array = new TVarRef[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVarRef)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Vars<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IQuestScheduleMeetCondition> CreateIQuestScheduleMeetCondition(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), VectorOffset Vars_typeOffset = default(VectorOffset), VectorOffset VarsOffset = default(VectorOffset), ETimeLeftIconType IconType = ETimeLeftIconType.AkiWorld, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddVars(builder, VarsOffset);
		AddVarsType(builder, Vars_typeOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddIconType(builder, IconType);
		AddType(builder, Type);
		return EndIQuestScheduleMeetCondition(builder);
	}

	public static void StartIQuestScheduleMeetCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddVarsType(FlatBufferBuilder builder, VectorOffset varsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateVarsTypeVector(FlatBufferBuilder builder, TVarRef[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsTypeVectorBlock(FlatBufferBuilder builder, TVarRef[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVarRef>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVarRef> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVarRef>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVarRef>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIconType(FlatBufferBuilder builder, ETimeLeftIconType iconType)
	{
		builder.AddByte(4, (byte)iconType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IQuestScheduleMeetCondition> EndIQuestScheduleMeetCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleMeetCondition>(builder.EndTable());
	}

	public IQuestScheduleMeetConditionT UnPack()
	{
		IQuestScheduleMeetConditionT questScheduleMeetConditionT = new IQuestScheduleMeetConditionT();
		UnPackTo(questScheduleMeetConditionT);
		return questScheduleMeetConditionT;
	}

	public void UnPackTo(IQuestScheduleMeetConditionT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Vars = new List<TVarRefUnion>();
		for (int i = 0; i < VarsLength; i++)
		{
			TVarRefUnion tVarRefUnion = new TVarRefUnion();
			tVarRefUnion.Type = VarsType(i);
			switch (VarsType(i))
			{
			case TVarRef.IConstVarRef:
				tVarRefUnion.Value = (this.Vars<IConstVarRef>(i).HasValue ? this.Vars<IConstVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.IGlobalVarRef:
				tVarRefUnion.Value = (this.Vars<IGlobalVarRef>(i).HasValue ? this.Vars<IGlobalVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.IOtherVarRef:
				tVarRefUnion.Value = (this.Vars<IOtherVarRef>(i).HasValue ? this.Vars<IOtherVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.ISelfVarRef:
				tVarRefUnion.Value = (this.Vars<ISelfVarRef>(i).HasValue ? this.Vars<ISelfVarRef>(i).Value.UnPack() : null);
				break;
			case TVarRef.ISystemVarRef:
				tVarRefUnion.Value = (this.Vars<ISystemVarRef>(i).HasValue ? this.Vars<ISystemVarRef>(i).Value.UnPack() : null);
				break;
			}
			_o.Vars.Add(tVarRefUnion);
		}
		_o.IconType = IconType;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestScheduleMeetCondition> Pack(FlatBufferBuilder builder, IQuestScheduleMeetConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		VectorOffset vars_typeOffset = default;
		if (_o.Vars != null)
		{
			TVarRef[] array = new TVarRef[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Vars[i].Type;
			}
			vars_typeOffset = CreateVarsTypeVector(builder, array);
		}
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			int[] array2 = new int[_o.Vars.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TVarRefUnion.Pack(builder, _o.Vars[j]);
			}
			varsOffset = CreateVarsVector(builder, array2);
		}
		return CreateIQuestScheduleMeetCondition(builder, _o.Type, conditionOffset, vars_typeOffset, varsOffset, _o.IconType, _o.NullMask);
	}
}
