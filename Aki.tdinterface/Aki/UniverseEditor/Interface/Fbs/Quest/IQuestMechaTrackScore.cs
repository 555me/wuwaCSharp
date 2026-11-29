using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestMechaTrackScore : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStatisticsEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStatisticsEventType.Collect;
			}
			return (EStatisticsEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ScoreGroupId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DetectionTypesTypeLength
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

	public int DetectionTypesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestMechaTrackScore GetRootAsIQuestMechaTrackScore(ByteBuffer _bb)
	{
		return GetRootAsIQuestMechaTrackScore(_bb, default);
	}

	public static IQuestMechaTrackScore GetRootAsIQuestMechaTrackScore(ByteBuffer _bb, IQuestMechaTrackScore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestMechaTrackScore __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public TMechaTrackScoreDetectionType DetectionTypesType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TMechaTrackScoreDetectionType.NONE;
		}
		return (TMechaTrackScoreDetectionType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMechaTrackScoreDetectionType> GetDetectionTypesTypeBytes()
	{
		return __p.__vector_as_span<TMechaTrackScoreDetectionType>(12, 1);
	}

	public TMechaTrackScoreDetectionType[] GetDetectionTypesTypeArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMechaTrackScoreDetectionType[] array = new TMechaTrackScoreDetectionType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMechaTrackScoreDetectionType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? DetectionTypes<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IQuestMechaTrackScore> CreateIQuestMechaTrackScore(FlatBufferBuilder builder, EStatisticsEventType Type = EStatisticsEventType.Collect, TVarRef Var_type = TVarRef.NONE, int VarOffset = 0, int ScoreGroupId = 0, VectorOffset DetectionTypes_typeOffset = default(VectorOffset), VectorOffset DetectionTypesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDetectionTypes(builder, DetectionTypesOffset);
		AddDetectionTypesType(builder, DetectionTypes_typeOffset);
		AddScoreGroupId(builder, ScoreGroupId);
		AddVar(builder, VarOffset);
		AddVarType(builder, Var_type);
		AddType(builder, Type);
		return EndIQuestMechaTrackScore(builder);
	}

	public static void StartIQuestMechaTrackScore(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EStatisticsEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVarType(FlatBufferBuilder builder, TVarRef varType)
	{
		builder.AddByte(1, (byte)varType, (byte)0);
	}

	public static void AddVar(FlatBufferBuilder builder, int varOffset)
	{
		builder.AddOffset(2, varOffset, 0);
	}

	public static void AddScoreGroupId(FlatBufferBuilder builder, int scoreGroupId)
	{
		builder.AddInt(3, scoreGroupId, 0);
	}

	public static void AddDetectionTypesType(FlatBufferBuilder builder, VectorOffset detectionTypesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, detectionTypesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateDetectionTypesTypeVector(FlatBufferBuilder builder, TMechaTrackScoreDetectionType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesTypeVectorBlock(FlatBufferBuilder builder, TMechaTrackScoreDetectionType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMechaTrackScoreDetectionType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMechaTrackScoreDetectionType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMechaTrackScoreDetectionType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMechaTrackScoreDetectionType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDetectionTypesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddDetectionTypes(FlatBufferBuilder builder, VectorOffset detectionTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, detectionTypesOffset.Value, 0);
	}

	public static VectorOffset CreateDetectionTypesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDetectionTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDetectionTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IQuestMechaTrackScore> EndIQuestMechaTrackScore(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestMechaTrackScore>(builder.EndTable());
	}

	public IQuestMechaTrackScoreT UnPack()
	{
		IQuestMechaTrackScoreT questMechaTrackScoreT = new IQuestMechaTrackScoreT();
		UnPackTo(questMechaTrackScoreT);
		return questMechaTrackScoreT;
	}

	public void UnPackTo(IQuestMechaTrackScoreT _o)
	{
		_o.Type = Type;
		_o.Var = new TVarRefUnion();
		_o.Var.Type = VarType;
		switch (VarType)
		{
		case TVarRef.IConstVarRef:
			_o.Var.Value = (this.Var<IConstVarRef>().HasValue ? this.Var<IConstVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IGlobalVarRef:
			_o.Var.Value = (this.Var<IGlobalVarRef>().HasValue ? this.Var<IGlobalVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.IOtherVarRef:
			_o.Var.Value = (this.Var<IOtherVarRef>().HasValue ? this.Var<IOtherVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISelfVarRef:
			_o.Var.Value = (this.Var<ISelfVarRef>().HasValue ? this.Var<ISelfVarRef>().Value.UnPack() : null);
			break;
		case TVarRef.ISystemVarRef:
			_o.Var.Value = (this.Var<ISystemVarRef>().HasValue ? this.Var<ISystemVarRef>().Value.UnPack() : null);
			break;
		}
		_o.ScoreGroupId = ScoreGroupId;
		_o.DetectionTypes = new List<TMechaTrackScoreDetectionTypeUnion>();
		for (int i = 0; i < DetectionTypesLength; i++)
		{
			TMechaTrackScoreDetectionTypeUnion tMechaTrackScoreDetectionTypeUnion = new TMechaTrackScoreDetectionTypeUnion();
			tMechaTrackScoreDetectionTypeUnion.Type = DetectionTypesType(i);
			switch (DetectionTypesType(i))
			{
			case TMechaTrackScoreDetectionType.IMechaTrackScoreMechanismState:
				tMechaTrackScoreDetectionTypeUnion.Value = (this.DetectionTypes<IMechaTrackScoreMechanismState>(i).HasValue ? this.DetectionTypes<IMechaTrackScoreMechanismState>(i).Value.UnPack() : null);
				break;
			case TMechaTrackScoreDetectionType.IMechaTrackScoreStuntAction:
				tMechaTrackScoreDetectionTypeUnion.Value = (this.DetectionTypes<IMechaTrackScoreStuntAction>(i).HasValue ? this.DetectionTypes<IMechaTrackScoreStuntAction>(i).Value.UnPack() : null);
				break;
			case TMechaTrackScoreDetectionType.IMechaTrackScoreTagDetection:
				tMechaTrackScoreDetectionTypeUnion.Value = (this.DetectionTypes<IMechaTrackScoreTagDetection>(i).HasValue ? this.DetectionTypes<IMechaTrackScoreTagDetection>(i).Value.UnPack() : null);
				break;
			}
			_o.DetectionTypes.Add(tMechaTrackScoreDetectionTypeUnion);
		}
	}

	public static Offset<IQuestMechaTrackScore> Pack(FlatBufferBuilder builder, IQuestMechaTrackScoreT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarRef var_type = ((_o.Var != null) ? _o.Var.Type : TVarRef.NONE);
		int varOffset = ((_o.Var != null) ? TVarRefUnion.Pack(builder, _o.Var) : 0);
		VectorOffset detectionTypes_typeOffset = default;
		if (_o.DetectionTypes != null)
		{
			TMechaTrackScoreDetectionType[] array = new TMechaTrackScoreDetectionType[_o.DetectionTypes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.DetectionTypes[i].Type;
			}
			detectionTypes_typeOffset = CreateDetectionTypesTypeVector(builder, array);
		}
		VectorOffset detectionTypesOffset = default;
		if (_o.DetectionTypes != null)
		{
			int[] array2 = new int[_o.DetectionTypes.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMechaTrackScoreDetectionTypeUnion.Pack(builder, _o.DetectionTypes[j]);
			}
			detectionTypesOffset = CreateDetectionTypesVector(builder, array2);
		}
		return CreateIQuestMechaTrackScore(builder, _o.Type, var_type, varOffset, _o.ScoreGroupId, detectionTypes_typeOffset, detectionTypesOffset);
	}
}
