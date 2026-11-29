using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IControlPointEventConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Index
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

	public int LeftInEventActionsLength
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

	public int LeftOutEventActionsLength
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

	public int RightInEventActionsLength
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

	public int RightOutEventActionsLength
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

	public static IControlPointEventConfig GetRootAsIControlPointEventConfig(ByteBuffer _bb)
	{
		return GetRootAsIControlPointEventConfig(_bb, default);
	}

	public static IControlPointEventConfig GetRootAsIControlPointEventConfig(ByteBuffer _bb, IControlPointEventConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IControlPointEventConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? LeftInEventActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LeftOutEventActions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? RightInEventActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? RightOutEventActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IControlPointEventConfig> CreateIControlPointEventConfig(FlatBufferBuilder builder, int Index = 0, VectorOffset LeftInEventActionsOffset = default(VectorOffset), VectorOffset LeftOutEventActionsOffset = default(VectorOffset), VectorOffset RightInEventActionsOffset = default(VectorOffset), VectorOffset RightOutEventActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRightOutEventActions(builder, RightOutEventActionsOffset);
		AddRightInEventActions(builder, RightInEventActionsOffset);
		AddLeftOutEventActions(builder, LeftOutEventActionsOffset);
		AddLeftInEventActions(builder, LeftInEventActionsOffset);
		AddIndex(builder, Index);
		AddNullMask(builder, NullMask);
		return EndIControlPointEventConfig(builder);
	}

	public static void StartIControlPointEventConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddIndex(FlatBufferBuilder builder, int index)
	{
		builder.AddInt(0, index, 0);
	}

	public static void AddLeftInEventActions(FlatBufferBuilder builder, VectorOffset leftInEventActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, leftInEventActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLeftInEventActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftInEventActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftInEventActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftInEventActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLeftInEventActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLeftOutEventActions(FlatBufferBuilder builder, VectorOffset leftOutEventActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, leftOutEventActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLeftOutEventActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftOutEventActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftOutEventActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLeftOutEventActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLeftOutEventActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRightInEventActions(FlatBufferBuilder builder, VectorOffset rightInEventActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rightInEventActionsOffset.Value, 0);
	}

	public static VectorOffset CreateRightInEventActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRightInEventActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRightInEventActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRightInEventActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRightInEventActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRightOutEventActions(FlatBufferBuilder builder, VectorOffset rightOutEventActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rightOutEventActionsOffset.Value, 0);
	}

	public static VectorOffset CreateRightOutEventActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRightOutEventActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRightOutEventActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRightOutEventActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRightOutEventActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IControlPointEventConfig> EndIControlPointEventConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IControlPointEventConfig>(builder.EndTable());
	}

	public IControlPointEventConfigT UnPack()
	{
		IControlPointEventConfigT controlPointEventConfigT = new IControlPointEventConfigT();
		UnPackTo(controlPointEventConfigT);
		return controlPointEventConfigT;
	}

	public void UnPackTo(IControlPointEventConfigT _o)
	{
		_o.Index = Index;
		_o.LeftInEventActions = new List<IActionInfoT>();
		for (int i = 0; i < LeftInEventActionsLength; i++)
		{
			_o.LeftInEventActions.Add(LeftInEventActions(i).HasValue ? LeftInEventActions(i).Value.UnPack() : null);
		}
		_o.LeftOutEventActions = new List<IActionInfoT>();
		for (int j = 0; j < LeftOutEventActionsLength; j++)
		{
			_o.LeftOutEventActions.Add(LeftOutEventActions(j).HasValue ? LeftOutEventActions(j).Value.UnPack() : null);
		}
		_o.RightInEventActions = new List<IActionInfoT>();
		for (int k = 0; k < RightInEventActionsLength; k++)
		{
			_o.RightInEventActions.Add(RightInEventActions(k).HasValue ? RightInEventActions(k).Value.UnPack() : null);
		}
		_o.RightOutEventActions = new List<IActionInfoT>();
		for (int l = 0; l < RightOutEventActionsLength; l++)
		{
			_o.RightOutEventActions.Add(RightOutEventActions(l).HasValue ? RightOutEventActions(l).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IControlPointEventConfig> Pack(FlatBufferBuilder builder, IControlPointEventConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset leftInEventActionsOffset = default;
		if (_o.LeftInEventActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.LeftInEventActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.LeftInEventActions[i]);
			}
			leftInEventActionsOffset = CreateLeftInEventActionsVector(builder, array);
		}
		VectorOffset leftOutEventActionsOffset = default;
		if (_o.LeftOutEventActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.LeftOutEventActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.LeftOutEventActions[j]);
			}
			leftOutEventActionsOffset = CreateLeftOutEventActionsVector(builder, array2);
		}
		VectorOffset rightInEventActionsOffset = default;
		if (_o.RightInEventActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.RightInEventActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.RightInEventActions[k]);
			}
			rightInEventActionsOffset = CreateRightInEventActionsVector(builder, array3);
		}
		VectorOffset rightOutEventActionsOffset = default;
		if (_o.RightOutEventActions != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.RightOutEventActions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.RightOutEventActions[l]);
			}
			rightOutEventActionsOffset = CreateRightOutEventActionsVector(builder, array4);
		}
		return CreateIControlPointEventConfig(builder, _o.Index, leftInEventActionsOffset, leftOutEventActionsOffset, rightInEventActionsOffset, rightOutEventActionsOffset, _o.NullMask);
	}
}
