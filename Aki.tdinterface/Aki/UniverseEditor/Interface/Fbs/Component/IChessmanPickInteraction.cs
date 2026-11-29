using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IChessmanPickInteraction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPickInteraction Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPickInteraction.ChessmanInteract;
			}
			return (EPickInteraction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CheckedActionsLength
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

	public int UncheckedActionsLength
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

	public int TargetChessboard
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

	public string AvailablePosEffect
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IChessmanPickInteraction GetRootAsIChessmanPickInteraction(ByteBuffer _bb)
	{
		return GetRootAsIChessmanPickInteraction(_bb, default);
	}

	public static IChessmanPickInteraction GetRootAsIChessmanPickInteraction(ByteBuffer _bb, IChessmanPickInteraction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChessmanPickInteraction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? CheckedActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? UncheckedActions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetAvailablePosEffectBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetAvailablePosEffectArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IChessmanPickInteraction> CreateIChessmanPickInteraction(FlatBufferBuilder builder, EPickInteraction Type = EPickInteraction.ChessmanInteract, VectorOffset CheckedActionsOffset = default(VectorOffset), VectorOffset UncheckedActionsOffset = default(VectorOffset), int TargetChessboard = 0, StringOffset AvailablePosEffectOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAvailablePosEffect(builder, AvailablePosEffectOffset);
		AddTargetChessboard(builder, TargetChessboard);
		AddUncheckedActions(builder, UncheckedActionsOffset);
		AddCheckedActions(builder, CheckedActionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIChessmanPickInteraction(builder);
	}

	public static void StartIChessmanPickInteraction(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EPickInteraction type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckedActions(FlatBufferBuilder builder, VectorOffset checkedActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, checkedActionsOffset.Value, 0);
	}

	public static VectorOffset CreateCheckedActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckedActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckedActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckedActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCheckedActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUncheckedActions(FlatBufferBuilder builder, VectorOffset uncheckedActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, uncheckedActionsOffset.Value, 0);
	}

	public static VectorOffset CreateUncheckedActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateUncheckedActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUncheckedActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateUncheckedActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartUncheckedActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetChessboard(FlatBufferBuilder builder, int targetChessboard)
	{
		builder.AddInt(3, targetChessboard, 0);
	}

	public static void AddAvailablePosEffect(FlatBufferBuilder builder, StringOffset availablePosEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, availablePosEffectOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IChessmanPickInteraction> EndIChessmanPickInteraction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChessmanPickInteraction>(builder.EndTable());
	}

	public IChessmanPickInteractionT UnPack()
	{
		IChessmanPickInteractionT chessmanPickInteractionT = new IChessmanPickInteractionT();
		UnPackTo(chessmanPickInteractionT);
		return chessmanPickInteractionT;
	}

	public void UnPackTo(IChessmanPickInteractionT _o)
	{
		_o.Type = Type;
		_o.CheckedActions = new List<IActionInfoT>();
		for (int i = 0; i < CheckedActionsLength; i++)
		{
			_o.CheckedActions.Add(CheckedActions(i).HasValue ? CheckedActions(i).Value.UnPack() : null);
		}
		_o.UncheckedActions = new List<IActionInfoT>();
		for (int j = 0; j < UncheckedActionsLength; j++)
		{
			_o.UncheckedActions.Add(UncheckedActions(j).HasValue ? UncheckedActions(j).Value.UnPack() : null);
		}
		_o.TargetChessboard = TargetChessboard;
		_o.AvailablePosEffect = AvailablePosEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<IChessmanPickInteraction> Pack(FlatBufferBuilder builder, IChessmanPickInteractionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset checkedActionsOffset = default;
		if (_o.CheckedActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.CheckedActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.CheckedActions[i]);
			}
			checkedActionsOffset = CreateCheckedActionsVector(builder, array);
		}
		VectorOffset uncheckedActionsOffset = default;
		if (_o.UncheckedActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.UncheckedActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.UncheckedActions[j]);
			}
			uncheckedActionsOffset = CreateUncheckedActionsVector(builder, array2);
		}
		StringOffset availablePosEffectOffset = ((_o.AvailablePosEffect == null) ? default(StringOffset) : builder.CreateString(_o.AvailablePosEffect));
		return CreateIChessmanPickInteraction(builder, _o.Type, checkedActionsOffset, uncheckedActionsOffset, _o.TargetChessboard, availablePosEffectOffset, _o.NullMask);
	}
}
