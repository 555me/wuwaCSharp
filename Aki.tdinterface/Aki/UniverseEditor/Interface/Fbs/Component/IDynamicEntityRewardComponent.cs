using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicEntityRewardComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public IDynamicTrafficReward? RewardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicTrafficReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ClaimTypesLength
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

	public int RewardActionsLength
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

	public static IDynamicEntityRewardComponent GetRootAsIDynamicEntityRewardComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicEntityRewardComponent(_bb, default);
	}

	public static IDynamicEntityRewardComponent GetRootAsIDynamicEntityRewardComponent(ByteBuffer _bb, IDynamicEntityRewardComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicEntityRewardComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EClaimDynamicEntityRewardType ClaimTypes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return EClaimDynamicEntityRewardType.Hook;
		}
		return (EClaimDynamicEntityRewardType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EClaimDynamicEntityRewardType> GetClaimTypesBytes()
	{
		return __p.__vector_as_span<EClaimDynamicEntityRewardType>(8, 1);
	}

	public EClaimDynamicEntityRewardType[] GetClaimTypesArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EClaimDynamicEntityRewardType[] array = new EClaimDynamicEntityRewardType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EClaimDynamicEntityRewardType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public IActionInfo? RewardActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicEntityRewardComponent> CreateIDynamicEntityRewardComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IDynamicTrafficReward> RewardTypeOffset = default(Offset<IDynamicTrafficReward>), VectorOffset ClaimTypesOffset = default(VectorOffset), VectorOffset RewardActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRewardActions(builder, RewardActionsOffset);
		AddClaimTypes(builder, ClaimTypesOffset);
		AddRewardType(builder, RewardTypeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicEntityRewardComponent(builder);
	}

	public static void StartIDynamicEntityRewardComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRewardType(FlatBufferBuilder builder, Offset<IDynamicTrafficReward> rewardTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rewardTypeOffset.Value, 0);
	}

	public static void AddClaimTypes(FlatBufferBuilder builder, VectorOffset claimTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, claimTypesOffset.Value, 0);
	}

	public static VectorOffset CreateClaimTypesVector(FlatBufferBuilder builder, EClaimDynamicEntityRewardType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClaimTypesVectorBlock(FlatBufferBuilder builder, EClaimDynamicEntityRewardType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EClaimDynamicEntityRewardType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClaimTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<EClaimDynamicEntityRewardType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EClaimDynamicEntityRewardType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClaimTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EClaimDynamicEntityRewardType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClaimTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddRewardActions(FlatBufferBuilder builder, VectorOffset rewardActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rewardActionsOffset.Value, 0);
	}

	public static VectorOffset CreateRewardActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRewardActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRewardActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IDynamicEntityRewardComponent> EndIDynamicEntityRewardComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicEntityRewardComponent>(builder.EndTable());
	}

	public IDynamicEntityRewardComponentT UnPack()
	{
		IDynamicEntityRewardComponentT dynamicEntityRewardComponentT = new IDynamicEntityRewardComponentT();
		UnPackTo(dynamicEntityRewardComponentT);
		return dynamicEntityRewardComponentT;
	}

	public void UnPackTo(IDynamicEntityRewardComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.RewardType = (RewardType.HasValue ? RewardType.Value.UnPack() : null);
		_o.ClaimTypes = new List<EClaimDynamicEntityRewardType>();
		for (int i = 0; i < ClaimTypesLength; i++)
		{
			_o.ClaimTypes.Add(ClaimTypes(i));
		}
		_o.RewardActions = new List<IActionInfoT>();
		for (int j = 0; j < RewardActionsLength; j++)
		{
			_o.RewardActions.Add(RewardActions(j).HasValue ? RewardActions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicEntityRewardComponent> Pack(FlatBufferBuilder builder, IDynamicEntityRewardComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDynamicTrafficReward> rewardTypeOffset = ((_o.RewardType == null) ? default(Offset<IDynamicTrafficReward>) : IDynamicTrafficReward.Pack(builder, _o.RewardType));
		VectorOffset claimTypesOffset = default;
		if (_o.ClaimTypes != null)
		{
			EClaimDynamicEntityRewardType[] data = _o.ClaimTypes.ToArray();
			claimTypesOffset = CreateClaimTypesVector(builder, data);
		}
		VectorOffset rewardActionsOffset = default;
		if (_o.RewardActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.RewardActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.RewardActions[i]);
			}
			rewardActionsOffset = CreateRewardActionsVector(builder, array);
		}
		return CreateIDynamicEntityRewardComponent(builder, _o.Disabled, rewardTypeOffset, claimTypesOffset, rewardActionsOffset, _o.NullMask);
	}
}
