using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawItemMatchedConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPieceIndex? TargetIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPieceIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int JigsawItemIdsLength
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

	public int ActionsLength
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

	public int ConditionActionsLength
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

	public int UnmatchedActionsLength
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

	public static IJigsawItemMatchedConfig GetRootAsIJigsawItemMatchedConfig(ByteBuffer _bb)
	{
		return GetRootAsIJigsawItemMatchedConfig(_bb, default);
	}

	public static IJigsawItemMatchedConfig GetRootAsIJigsawItemMatchedConfig(ByteBuffer _bb, IJigsawItemMatchedConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawItemMatchedConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int JigsawItemIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetJigsawItemIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetJigsawItemIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IConditionAction? ConditionActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? UnmatchedActions(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IJigsawItemMatchedConfig> CreateIJigsawItemMatchedConfig(FlatBufferBuilder builder, Offset<IPieceIndex> TargetIndexOffset = default(Offset<IPieceIndex>), VectorOffset JigsawItemIdsOffset = default(VectorOffset), VectorOffset ActionsOffset = default(VectorOffset), VectorOffset ConditionActionsOffset = default(VectorOffset), VectorOffset UnmatchedActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddUnmatchedActions(builder, UnmatchedActionsOffset);
		AddConditionActions(builder, ConditionActionsOffset);
		AddActions(builder, ActionsOffset);
		AddJigsawItemIds(builder, JigsawItemIdsOffset);
		AddTargetIndex(builder, TargetIndexOffset);
		AddNullMask(builder, NullMask);
		return EndIJigsawItemMatchedConfig(builder);
	}

	public static void StartIJigsawItemMatchedConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTargetIndex(FlatBufferBuilder builder, Offset<IPieceIndex> targetIndexOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetIndexOffset.Value, 0);
	}

	public static void AddJigsawItemIds(FlatBufferBuilder builder, VectorOffset jigsawItemIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, jigsawItemIdsOffset.Value, 0);
	}

	public static VectorOffset CreateJigsawItemIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateJigsawItemIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateJigsawItemIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateJigsawItemIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartJigsawItemIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddConditionActions(FlatBufferBuilder builder, VectorOffset conditionActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, conditionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionActionsVector(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, Offset<IConditionAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUnmatchedActions(FlatBufferBuilder builder, VectorOffset unmatchedActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, unmatchedActionsOffset.Value, 0);
	}

	public static VectorOffset CreateUnmatchedActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateUnmatchedActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnmatchedActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUnmatchedActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartUnmatchedActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IJigsawItemMatchedConfig> EndIJigsawItemMatchedConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawItemMatchedConfig>(builder.EndTable());
	}

	public IJigsawItemMatchedConfigT UnPack()
	{
		IJigsawItemMatchedConfigT jigsawItemMatchedConfigT = new IJigsawItemMatchedConfigT();
		UnPackTo(jigsawItemMatchedConfigT);
		return jigsawItemMatchedConfigT;
	}

	public void UnPackTo(IJigsawItemMatchedConfigT _o)
	{
		_o.TargetIndex = (TargetIndex.HasValue ? TargetIndex.Value.UnPack() : null);
		_o.JigsawItemIds = new List<int>();
		for (int i = 0; i < JigsawItemIdsLength; i++)
		{
			_o.JigsawItemIds.Add(JigsawItemIds(i));
		}
		_o.Actions = new List<IActionInfoT>();
		for (int j = 0; j < ActionsLength; j++)
		{
			_o.Actions.Add(Actions(j).HasValue ? Actions(j).Value.UnPack() : null);
		}
		_o.ConditionActions = new List<IConditionActionT>();
		for (int k = 0; k < ConditionActionsLength; k++)
		{
			_o.ConditionActions.Add(ConditionActions(k).HasValue ? ConditionActions(k).Value.UnPack() : null);
		}
		_o.UnmatchedActions = new List<IActionInfoT>();
		for (int l = 0; l < UnmatchedActionsLength; l++)
		{
			_o.UnmatchedActions.Add(UnmatchedActions(l).HasValue ? UnmatchedActions(l).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IJigsawItemMatchedConfig> Pack(FlatBufferBuilder builder, IJigsawItemMatchedConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPieceIndex> targetIndexOffset = ((_o.TargetIndex == null) ? default(Offset<IPieceIndex>) : IPieceIndex.Pack(builder, _o.TargetIndex));
		VectorOffset jigsawItemIdsOffset = default;
		if (_o.JigsawItemIds != null)
		{
			int[] data = _o.JigsawItemIds.ToArray();
			jigsawItemIdsOffset = CreateJigsawItemIdsVector(builder, data);
		}
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		VectorOffset conditionActionsOffset = default;
		if (_o.ConditionActions != null)
		{
			Offset<IConditionAction>[] array2 = new Offset<IConditionAction>[_o.ConditionActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IConditionAction.Pack(builder, _o.ConditionActions[j]);
			}
			conditionActionsOffset = CreateConditionActionsVector(builder, array2);
		}
		VectorOffset unmatchedActionsOffset = default;
		if (_o.UnmatchedActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.UnmatchedActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.UnmatchedActions[k]);
			}
			unmatchedActionsOffset = CreateUnmatchedActionsVector(builder, array3);
		}
		return CreateIJigsawItemMatchedConfig(builder, targetIndexOffset, jigsawItemIdsOffset, actionsOffset, conditionActionsOffset, unmatchedActionsOffset, _o.NullMask);
	}
}
