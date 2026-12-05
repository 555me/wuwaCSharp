using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IGameCurrBreakNodeInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ENodeBreakMoment BreakMoment
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ENodeBreakMoment.Null;
			}
			return (ENodeBreakMoment)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RefVarsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameCurrBreakNodeInfo GetRootAsIGameCurrBreakNodeInfo(ByteBuffer _bb)
	{
		return GetRootAsIGameCurrBreakNodeInfo(_bb, default);
	}

	public static IGameCurrBreakNodeInfo GetRootAsIGameCurrBreakNodeInfo(ByteBuffer _bb, IGameCurrBreakNodeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameCurrBreakNodeInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGameCurrBreakNodeInfo_RefVars? RefVars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IGameCurrBreakNodeInfo_RefVars).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGameCurrBreakNodeInfo> CreateIGameCurrBreakNodeInfo(FlatBufferBuilder builder, int Id = 0, ENodeBreakMoment BreakMoment = ENodeBreakMoment.Null, VectorOffset RefVarsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRefVars(builder, RefVarsOffset);
		AddId(builder, Id);
		AddBreakMoment(builder, BreakMoment);
		return EndIGameCurrBreakNodeInfo(builder);
	}

	public static void StartIGameCurrBreakNodeInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddBreakMoment(FlatBufferBuilder builder, ENodeBreakMoment breakMoment)
	{
		builder.AddByte(1, (byte)breakMoment, (byte)0);
	}

	public static void AddRefVars(FlatBufferBuilder builder, VectorOffset refVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, refVarsOffset.Value, 0);
	}

	public static VectorOffset CreateRefVarsVector(FlatBufferBuilder builder, Offset<IGameCurrBreakNodeInfo_RefVars>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRefVarsVectorBlock(FlatBufferBuilder builder, Offset<IGameCurrBreakNodeInfo_RefVars>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGameCurrBreakNodeInfo_RefVars>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGameCurrBreakNodeInfo_RefVars>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGameCurrBreakNodeInfo_RefVars>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGameCurrBreakNodeInfo_RefVars>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRefVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGameCurrBreakNodeInfo> EndIGameCurrBreakNodeInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameCurrBreakNodeInfo>(builder.EndTable());
	}

	public IGameCurrBreakNodeInfoT UnPack()
	{
		IGameCurrBreakNodeInfoT gameCurrBreakNodeInfoT = new IGameCurrBreakNodeInfoT();
		UnPackTo(gameCurrBreakNodeInfoT);
		return gameCurrBreakNodeInfoT;
	}

	public void UnPackTo(IGameCurrBreakNodeInfoT _o)
	{
		_o.Id = Id;
		_o.BreakMoment = BreakMoment;
		_o.RefVars = new List<IGameCurrBreakNodeInfo_RefVarsT>();
		for (int i = 0; i < RefVarsLength; i++)
		{
			_o.RefVars.Add(RefVars(i).HasValue ? RefVars(i).Value.UnPack() : null);
		}
	}

	public static Offset<IGameCurrBreakNodeInfo> Pack(FlatBufferBuilder builder, IGameCurrBreakNodeInfoT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset refVarsOffset = default;
		if (_o.RefVars != null)
		{
			Offset<IGameCurrBreakNodeInfo_RefVars>[] array = new Offset<IGameCurrBreakNodeInfo_RefVars>[_o.RefVars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IGameCurrBreakNodeInfo_RefVars.Pack(builder, _o.RefVars[i]);
			}
			refVarsOffset = CreateRefVarsVector(builder, array);
		}
		return CreateIGameCurrBreakNodeInfo(builder, _o.Id, _o.BreakMoment, refVarsOffset);
	}
}
