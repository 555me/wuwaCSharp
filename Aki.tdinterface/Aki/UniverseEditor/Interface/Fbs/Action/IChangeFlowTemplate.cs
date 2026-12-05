using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeFlowTemplate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFlowTemplateMode? TemplateMode
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTemplateMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPosA? TargetPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActorIdArrayLength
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

	public int TalkerIdsLength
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

	public static IChangeFlowTemplate GetRootAsIChangeFlowTemplate(ByteBuffer _bb)
	{
		return GetRootAsIChangeFlowTemplate(_bb, default);
	}

	public static IChangeFlowTemplate GetRootAsIChangeFlowTemplate(ByteBuffer _bb, IChangeFlowTemplate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeFlowTemplate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ActorIdArray(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetActorIdArrayBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetActorIdArrayArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int TalkerIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTalkerIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetTalkerIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IChangeFlowTemplate> CreateIChangeFlowTemplate(FlatBufferBuilder builder, Offset<IFlowTemplateMode> TemplateModeOffset = default(Offset<IFlowTemplateMode>), Offset<IPosA> TargetPosOffset = default(Offset<IPosA>), VectorOffset ActorIdArrayOffset = default(VectorOffset), VectorOffset TalkerIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTalkerIds(builder, TalkerIdsOffset);
		AddActorIdArray(builder, ActorIdArrayOffset);
		AddTargetPos(builder, TargetPosOffset);
		AddTemplateMode(builder, TemplateModeOffset);
		AddNullMask(builder, NullMask);
		return EndIChangeFlowTemplate(builder);
	}

	public static void StartIChangeFlowTemplate(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTemplateMode(FlatBufferBuilder builder, Offset<IFlowTemplateMode> templateModeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, templateModeOffset.Value, 0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IPosA> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetPosOffset.Value, 0);
	}

	public static void AddActorIdArray(FlatBufferBuilder builder, VectorOffset actorIdArrayOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actorIdArrayOffset.Value, 0);
	}

	public static VectorOffset CreateActorIdArrayVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIdArrayVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIdArrayVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorIdArrayVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorIdArrayVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTalkerIds(FlatBufferBuilder builder, VectorOffset talkerIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, talkerIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTalkerIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkerIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkerIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTalkerIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTalkerIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IChangeFlowTemplate> EndIChangeFlowTemplate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeFlowTemplate>(builder.EndTable());
	}

	public IChangeFlowTemplateT UnPack()
	{
		IChangeFlowTemplateT changeFlowTemplateT = new IChangeFlowTemplateT();
		UnPackTo(changeFlowTemplateT);
		return changeFlowTemplateT;
	}

	public void UnPackTo(IChangeFlowTemplateT _o)
	{
		_o.TemplateMode = (TemplateMode.HasValue ? TemplateMode.Value.UnPack() : null);
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.ActorIdArray = new List<int>();
		for (int i = 0; i < ActorIdArrayLength; i++)
		{
			_o.ActorIdArray.Add(ActorIdArray(i));
		}
		_o.TalkerIds = new List<int>();
		for (int j = 0; j < TalkerIdsLength; j++)
		{
			_o.TalkerIds.Add(TalkerIds(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IChangeFlowTemplate> Pack(FlatBufferBuilder builder, IChangeFlowTemplateT _o)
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowTemplateMode> templateModeOffset = ((_o.TemplateMode == null) ? default(Offset<IFlowTemplateMode>) : IFlowTemplateMode.Pack(builder, _o.TemplateMode));
		Offset<IPosA> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.TargetPos));
		VectorOffset actorIdArrayOffset = default;
		if (_o.ActorIdArray != null)
		{
			int[] data = _o.ActorIdArray.ToArray();
			actorIdArrayOffset = CreateActorIdArrayVector(builder, data);
		}
		VectorOffset talkerIdsOffset = default;
		if (_o.TalkerIds != null)
		{
			int[] data2 = _o.TalkerIds.ToArray();
			talkerIdsOffset = CreateTalkerIdsVector(builder, data2);
		}
		return CreateIChangeFlowTemplate(builder, templateModeOffset, targetPosOffset, actorIdArrayOffset, talkerIdsOffset, _o.NullMask);
	}
}
