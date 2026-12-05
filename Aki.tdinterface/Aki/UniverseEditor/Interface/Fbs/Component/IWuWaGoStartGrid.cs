using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoStartGrid : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWuWaGoGridLinkData? LinkData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int HintStepsTypeLength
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

	public int HintStepsLength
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

	public static IWuWaGoStartGrid GetRootAsIWuWaGoStartGrid(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoStartGrid(_bb, default);
	}

	public static IWuWaGoStartGrid GetRootAsIWuWaGoStartGrid(ByteBuffer _bb, IWuWaGoStartGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoStartGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TWuWaGoHintStep HintStepsType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TWuWaGoHintStep.NONE;
		}
		return (TWuWaGoHintStep)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TWuWaGoHintStep> GetHintStepsTypeBytes()
	{
		return __p.__vector_as_span<TWuWaGoHintStep>(8, 1);
	}

	public TWuWaGoHintStep[] GetHintStepsTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TWuWaGoHintStep[] array = new TWuWaGoHintStep[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TWuWaGoHintStep)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? HintSteps<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IWuWaGoStartGrid> CreateIWuWaGoStartGrid(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, IWuWaGoGridLinkDataT LinkData = null, VectorOffset HintSteps_typeOffset = default(VectorOffset), VectorOffset HintStepsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddHintSteps(builder, HintStepsOffset);
		AddHintStepsType(builder, HintSteps_typeOffset);
		AddLinkData(builder, IWuWaGoGridLinkData.Pack(builder, LinkData));
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIWuWaGoStartGrid(builder);
	}

	public static void StartIWuWaGoStartGrid(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> linkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(1, linkDataOffset.Value, 0);
	}

	public static void AddHintStepsType(FlatBufferBuilder builder, VectorOffset hintStepsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, hintStepsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateHintStepsTypeVector(FlatBufferBuilder builder, TWuWaGoHintStep[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, TWuWaGoHintStep[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TWuWaGoHintStep>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TWuWaGoHintStep> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TWuWaGoHintStep>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TWuWaGoHintStep>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHintStepsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddHintSteps(FlatBufferBuilder builder, VectorOffset hintStepsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, hintStepsOffset.Value, 0);
	}

	public static VectorOffset CreateHintStepsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHintStepsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHintStepsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IWuWaGoStartGrid> EndIWuWaGoStartGrid(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoStartGrid>(builder.EndTable());
	}

	public IWuWaGoStartGridT UnPack()
	{
		IWuWaGoStartGridT wuWaGoStartGridT = new IWuWaGoStartGridT();
		UnPackTo(wuWaGoStartGridT);
		return wuWaGoStartGridT;
	}

	public void UnPackTo(IWuWaGoStartGridT _o)
	{
		_o.Type = Type;
		_o.LinkData = (LinkData.HasValue ? LinkData.Value.UnPack() : null);
		_o.HintSteps = new List<TWuWaGoHintStepUnion>();
		for (int i = 0; i < HintStepsLength; i++)
		{
			TWuWaGoHintStepUnion tWuWaGoHintStepUnion = new TWuWaGoHintStepUnion();
			tWuWaGoHintStepUnion.Type = HintStepsType(i);
			switch (HintStepsType(i))
			{
			case TWuWaGoHintStep.IWuWaGoHintStepInteract:
				tWuWaGoHintStepUnion.Value = (this.HintSteps<IWuWaGoHintStepInteract>(i).HasValue ? this.HintSteps<IWuWaGoHintStepInteract>(i).Value.UnPack() : null);
				break;
			case TWuWaGoHintStep.IWuWaGoHintStepMove:
				tWuWaGoHintStepUnion.Value = (this.HintSteps<IWuWaGoHintStepMove>(i).HasValue ? this.HintSteps<IWuWaGoHintStepMove>(i).Value.UnPack() : null);
				break;
			}
			_o.HintSteps.Add(tWuWaGoHintStepUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IWuWaGoStartGrid> Pack(FlatBufferBuilder builder, IWuWaGoStartGridT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset hintSteps_typeOffset = default;
		if (_o.HintSteps != null)
		{
			TWuWaGoHintStep[] array = new TWuWaGoHintStep[_o.HintSteps.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.HintSteps[i].Type;
			}
			hintSteps_typeOffset = CreateHintStepsTypeVector(builder, array);
		}
		VectorOffset hintStepsOffset = default;
		if (_o.HintSteps != null)
		{
			int[] array2 = new int[_o.HintSteps.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TWuWaGoHintStepUnion.Pack(builder, _o.HintSteps[j]);
			}
			hintStepsOffset = CreateHintStepsVector(builder, array2);
		}
		return CreateIWuWaGoStartGrid(builder, _o.Type, _o.LinkData, hintSteps_typeOffset, hintStepsOffset, _o.NullMask);
	}
}
