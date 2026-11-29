using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleChildQuestCompleted : IFlatbufferObject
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

	public int ChildQuestId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowTracking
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

	public bool ShowComplete
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlyShowWhileRunning
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int VarsTypeLength
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CustomIcon
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITitlePreState? TitlePreState
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(ITitlePreState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IQuestScheduleChildQuestCompleted GetRootAsIQuestScheduleChildQuestCompleted(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleChildQuestCompleted(_bb, default);
	}

	public static IQuestScheduleChildQuestCompleted GetRootAsIQuestScheduleChildQuestCompleted(ByteBuffer _bb, IQuestScheduleChildQuestCompleted obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleChildQuestCompleted __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TVarRef VarsType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return TVarRef.NONE;
		}
		return (TVarRef)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVarRef> GetVarsTypeBytes()
	{
		return __p.__vector_as_span<TVarRef>(14, 1);
	}

	public TVarRef[] GetVarsTypeArray()
	{
		int num = __p.__offset(14);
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
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IQuestScheduleChildQuestCompleted> CreateIQuestScheduleChildQuestCompleted(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None, int ChildQuestId = 0, bool ShowTracking = false, bool ShowComplete = false, bool OnlyShowWhileRunning = false, VectorOffset Vars_typeOffset = default(VectorOffset), VectorOffset VarsOffset = default(VectorOffset), int CustomIcon = 0, Offset<ITitlePreState> TitlePreStateOffset = default(Offset<ITitlePreState>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddTitlePreState(builder, TitlePreStateOffset);
		AddCustomIcon(builder, CustomIcon);
		AddVars(builder, VarsOffset);
		AddVarsType(builder, Vars_typeOffset);
		AddChildQuestId(builder, ChildQuestId);
		AddNullMask(builder, NullMask);
		AddOnlyShowWhileRunning(builder, OnlyShowWhileRunning);
		AddShowComplete(builder, ShowComplete);
		AddShowTracking(builder, ShowTracking);
		AddType(builder, Type);
		return EndIQuestScheduleChildQuestCompleted(builder);
	}

	public static void StartIQuestScheduleChildQuestCompleted(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(1, childQuestId, 0);
	}

	public static void AddShowTracking(FlatBufferBuilder builder, bool showTracking)
	{
		builder.AddBool(2, showTracking, false);
	}

	public static void AddShowComplete(FlatBufferBuilder builder, bool showComplete)
	{
		builder.AddBool(3, showComplete, false);
	}

	public static void AddOnlyShowWhileRunning(FlatBufferBuilder builder, bool onlyShowWhileRunning)
	{
		builder.AddBool(4, onlyShowWhileRunning, false);
	}

	public static void AddVarsType(FlatBufferBuilder builder, VectorOffset varsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, varsTypeOffset.Value, 0);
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
		builder.AddOffset(6, varsOffset.Value, 0);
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

	public static void AddCustomIcon(FlatBufferBuilder builder, int customIcon)
	{
		builder.AddInt(7, customIcon, 0);
	}

	public static void AddTitlePreState(FlatBufferBuilder builder, Offset<ITitlePreState> titlePreStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, titlePreStateOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IQuestScheduleChildQuestCompleted> EndIQuestScheduleChildQuestCompleted(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleChildQuestCompleted>(builder.EndTable());
	}

	public IQuestScheduleChildQuestCompletedT UnPack()
	{
		IQuestScheduleChildQuestCompletedT questScheduleChildQuestCompletedT = new IQuestScheduleChildQuestCompletedT();
		UnPackTo(questScheduleChildQuestCompletedT);
		return questScheduleChildQuestCompletedT;
	}

	public void UnPackTo(IQuestScheduleChildQuestCompletedT _o)
	{
		_o.Type = Type;
		_o.ChildQuestId = ChildQuestId;
		_o.ShowTracking = ShowTracking;
		_o.ShowComplete = ShowComplete;
		_o.OnlyShowWhileRunning = OnlyShowWhileRunning;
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
		_o.CustomIcon = CustomIcon;
		_o.TitlePreState = (TitlePreState.HasValue ? TitlePreState.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestScheduleChildQuestCompleted> Pack(FlatBufferBuilder builder, IQuestScheduleChildQuestCompletedT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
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
		Offset<ITitlePreState> titlePreStateOffset = ((_o.TitlePreState == null) ? default(Offset<ITitlePreState>) : ITitlePreState.Pack(builder, _o.TitlePreState));
		return CreateIQuestScheduleChildQuestCompleted(builder, _o.Type, _o.ChildQuestId, _o.ShowTracking, _o.ShowComplete, _o.OnlyShowWhileRunning, vars_typeOffset, varsOffset, _o.CustomIcon, titlePreStateOffset, _o.NullMask);
	}
}
