using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningFlowInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsPlaying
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

	public int ActionInfoLength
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

	public static IRunningFlowInfo GetRootAsIRunningFlowInfo(ByteBuffer _bb)
	{
		return GetRootAsIRunningFlowInfo(_bb, default);
	}

	public static IRunningFlowInfo GetRootAsIRunningFlowInfo(ByteBuffer _bb, IRunningFlowInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningFlowInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Record_Int_EActionState? ActionInfo(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_EActionState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IRunningFlowInfo> CreateIRunningFlowInfo(FlatBufferBuilder builder, bool IsPlaying = false, VectorOffset ActionInfoOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActionInfo(builder, ActionInfoOffset);
		AddIsPlaying(builder, IsPlaying);
		return EndIRunningFlowInfo(builder);
	}

	public static void StartIRunningFlowInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsPlaying(FlatBufferBuilder builder, bool isPlaying)
	{
		builder.AddBool(0, isPlaying, false);
	}

	public static void AddActionInfo(FlatBufferBuilder builder, VectorOffset actionInfoOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actionInfoOffset.Value, 0);
	}

	public static VectorOffset CreateActionInfoVector(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionInfoVectorBlock(FlatBufferBuilder builder, Offset<Record_Int_EActionState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionInfoVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Record_Int_EActionState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<Record_Int_EActionState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionInfoVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<Record_Int_EActionState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionInfoVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRunningFlowInfo> EndIRunningFlowInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningFlowInfo>(builder.EndTable());
	}

	public IRunningFlowInfoT UnPack()
	{
		IRunningFlowInfoT runningFlowInfoT = new IRunningFlowInfoT();
		UnPackTo(runningFlowInfoT);
		return runningFlowInfoT;
	}

	public void UnPackTo(IRunningFlowInfoT _o)
	{
		_o.IsPlaying = IsPlaying;
		_o.ActionInfo = new List<Record_Int_EActionStateT>();
		for (int i = 0; i < ActionInfoLength; i++)
		{
			_o.ActionInfo.Add(ActionInfo(i).HasValue ? ActionInfo(i).Value.UnPack() : null);
		}
	}

	public static Offset<IRunningFlowInfo> Pack(FlatBufferBuilder builder, IRunningFlowInfoT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actionInfoOffset = default;
		if (_o.ActionInfo != null)
		{
			Offset<Record_Int_EActionState>[] array = new Offset<Record_Int_EActionState>[_o.ActionInfo.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Record_Int_EActionState.Pack(builder, _o.ActionInfo[i]);
			}
			actionInfoOffset = CreateActionInfoVector(builder, array);
		}
		return CreateIRunningFlowInfo(builder, _o.IsPlaying, actionInfoOffset);
	}
}
