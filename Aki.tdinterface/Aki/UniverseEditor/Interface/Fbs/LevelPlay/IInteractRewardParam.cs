using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IInteractRewardParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayRewardType.None;
			}
			return (ELevelPlayRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RewardId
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

	public int FirstRewardId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardEntityId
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

	public ILevelPlayInteractResetOption? Reset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayInteractResetOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RewardCompleteActionsLength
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

	public int FirstCompleteActionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IInteractRewardParam GetRootAsIInteractRewardParam(ByteBuffer _bb)
	{
		return GetRootAsIInteractRewardParam(_bb, default);
	}

	public static IInteractRewardParam GetRootAsIInteractRewardParam(ByteBuffer _bb, IInteractRewardParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractRewardParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? RewardCompleteActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? FirstCompleteActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IInteractRewardParam> CreateIInteractRewardParam(FlatBufferBuilder builder, ELevelPlayRewardType Type = ELevelPlayRewardType.None, int RewardId = 0, int FirstRewardId = 0, int RewardEntityId = 0, Offset<ILevelPlayInteractResetOption> ResetOffset = default(Offset<ILevelPlayInteractResetOption>), VectorOffset RewardCompleteActionsOffset = default(VectorOffset), VectorOffset FirstCompleteActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddFirstCompleteActions(builder, FirstCompleteActionsOffset);
		AddRewardCompleteActions(builder, RewardCompleteActionsOffset);
		AddReset(builder, ResetOffset);
		AddRewardEntityId(builder, RewardEntityId);
		AddFirstRewardId(builder, FirstRewardId);
		AddRewardId(builder, RewardId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIInteractRewardParam(builder);
	}

	public static void StartIInteractRewardParam(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRewardId(FlatBufferBuilder builder, int rewardId)
	{
		builder.AddInt(1, rewardId, 0);
	}

	public static void AddFirstRewardId(FlatBufferBuilder builder, int firstRewardId)
	{
		builder.AddInt(2, firstRewardId, 0);
	}

	public static void AddRewardEntityId(FlatBufferBuilder builder, int rewardEntityId)
	{
		builder.AddInt(3, rewardEntityId, 0);
	}

	public static void AddReset(FlatBufferBuilder builder, Offset<ILevelPlayInteractResetOption> resetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, resetOffset.Value, 0);
	}

	public static void AddRewardCompleteActions(FlatBufferBuilder builder, VectorOffset rewardCompleteActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rewardCompleteActionsOffset.Value, 0);
	}

	public static VectorOffset CreateRewardCompleteActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardCompleteActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardCompleteActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardCompleteActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardCompleteActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFirstCompleteActions(FlatBufferBuilder builder, VectorOffset firstCompleteActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, firstCompleteActionsOffset.Value, 0);
	}

	public static VectorOffset CreateFirstCompleteActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFirstCompleteActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFirstCompleteActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFirstCompleteActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFirstCompleteActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IInteractRewardParam> EndIInteractRewardParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractRewardParam>(builder.EndTable());
	}

	public IInteractRewardParamT UnPack()
	{
		IInteractRewardParamT interactRewardParamT = new IInteractRewardParamT();
		UnPackTo(interactRewardParamT);
		return interactRewardParamT;
	}

	public void UnPackTo(IInteractRewardParamT _o)
	{
		_o.Type = Type;
		_o.RewardId = RewardId;
		_o.FirstRewardId = FirstRewardId;
		_o.RewardEntityId = RewardEntityId;
		_o.Reset = (Reset.HasValue ? Reset.Value.UnPack() : null);
		_o.RewardCompleteActions = new List<IActionInfoT>();
		for (int i = 0; i < RewardCompleteActionsLength; i++)
		{
			_o.RewardCompleteActions.Add(RewardCompleteActions(i).HasValue ? RewardCompleteActions(i).Value.UnPack() : null);
		}
		_o.FirstCompleteActions = new List<IActionInfoT>();
		for (int j = 0; j < FirstCompleteActionsLength; j++)
		{
			_o.FirstCompleteActions.Add(FirstCompleteActions(j).HasValue ? FirstCompleteActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractRewardParam> Pack(FlatBufferBuilder builder, IInteractRewardParamT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILevelPlayInteractResetOption> resetOffset = ((_o.Reset == null) ? default(Offset<ILevelPlayInteractResetOption>) : ILevelPlayInteractResetOption.Pack(builder, _o.Reset));
		VectorOffset rewardCompleteActionsOffset = default;
		if (_o.RewardCompleteActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.RewardCompleteActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.RewardCompleteActions[i]);
			}
			rewardCompleteActionsOffset = CreateRewardCompleteActionsVector(builder, array);
		}
		VectorOffset firstCompleteActionsOffset = default;
		if (_o.FirstCompleteActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.FirstCompleteActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.FirstCompleteActions[j]);
			}
			firstCompleteActionsOffset = CreateFirstCompleteActionsVector(builder, array2);
		}
		return CreateIInteractRewardParam(builder, _o.Type, _o.RewardId, _o.FirstRewardId, _o.RewardEntityId, resetOffset, rewardCompleteActionsOffset, firstCompleteActionsOffset, _o.NullMask);
	}
}
