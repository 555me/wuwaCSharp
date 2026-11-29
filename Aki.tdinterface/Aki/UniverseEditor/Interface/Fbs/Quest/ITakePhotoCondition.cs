using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhotoCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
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

	public ITakePhotoTimeCondition? TimeCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhotoTimeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITakePhotoPosCondition? PosCondition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITakePhotoPosCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int PhotoTargetsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ITakePhotoCondition GetRootAsITakePhotoCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhotoCondition(_bb, default);
	}

	public static ITakePhotoCondition GetRootAsITakePhotoCondition(ByteBuffer _bb, ITakePhotoCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhotoCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPhotoTarget? PhotoTargets(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IPhotoTarget).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITakePhotoCondition> CreateITakePhotoCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<ITakePhotoTimeCondition> TimeConditionOffset = default(Offset<ITakePhotoTimeCondition>), Offset<ITakePhotoPosCondition> PosConditionOffset = default(Offset<ITakePhotoPosCondition>), VectorOffset PhotoTargetsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPhotoTargets(builder, PhotoTargetsOffset);
		AddPosCondition(builder, PosConditionOffset);
		AddTimeCondition(builder, TimeConditionOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndITakePhotoCondition(builder);
	}

	public static void StartITakePhotoCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddTimeCondition(FlatBufferBuilder builder, Offset<ITakePhotoTimeCondition> timeConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, timeConditionOffset.Value, 0);
	}

	public static void AddPosCondition(FlatBufferBuilder builder, Offset<ITakePhotoPosCondition> posConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, posConditionOffset.Value, 0);
	}

	public static void AddPhotoTargets(FlatBufferBuilder builder, VectorOffset photoTargetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, photoTargetsOffset.Value, 0);
	}

	public static VectorOffset CreatePhotoTargetsVector(FlatBufferBuilder builder, Offset<IPhotoTarget>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, Offset<IPhotoTarget>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPhotoTarget>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPhotoTarget>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPhotoTarget>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPhotoTarget>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPhotoTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITakePhotoCondition> EndITakePhotoCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhotoCondition>(builder.EndTable());
	}

	public ITakePhotoConditionT UnPack()
	{
		ITakePhotoConditionT takePhotoConditionT = new ITakePhotoConditionT();
		UnPackTo(takePhotoConditionT);
		return takePhotoConditionT;
	}

	public void UnPackTo(ITakePhotoConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.TimeCondition = (TimeCondition.HasValue ? TimeCondition.Value.UnPack() : null);
		_o.PosCondition = (PosCondition.HasValue ? PosCondition.Value.UnPack() : null);
		_o.PhotoTargets = new List<IPhotoTargetT>();
		for (int i = 0; i < PhotoTargetsLength; i++)
		{
			_o.PhotoTargets.Add(PhotoTargets(i).HasValue ? PhotoTargets(i).Value.UnPack() : null);
		}
	}

	public static Offset<ITakePhotoCondition> Pack(FlatBufferBuilder builder, ITakePhotoConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<ITakePhotoTimeCondition> timeConditionOffset = ((_o.TimeCondition == null) ? default(Offset<ITakePhotoTimeCondition>) : ITakePhotoTimeCondition.Pack(builder, _o.TimeCondition));
		Offset<ITakePhotoPosCondition> posConditionOffset = ((_o.PosCondition == null) ? default(Offset<ITakePhotoPosCondition>) : ITakePhotoPosCondition.Pack(builder, _o.PosCondition));
		VectorOffset photoTargetsOffset = default;
		if (_o.PhotoTargets != null)
		{
			Offset<IPhotoTarget>[] array = new Offset<IPhotoTarget>[_o.PhotoTargets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPhotoTarget.Pack(builder, _o.PhotoTargets[i]);
			}
			photoTargetsOffset = CreatePhotoTargetsVector(builder, array);
		}
		return CreateITakePhotoCondition(builder, _o.Type, preConditionsOffset, timeConditionOffset, posConditionOffset, photoTargetsOffset);
	}
}
