using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClaimDynamicEntityRewardType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicEntityRewardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicEntityRewardType.Traffic;
			}
			return (EDynamicEntityRewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClaimDynamicEntityRewardType GetRootAsIClaimDynamicEntityRewardType(ByteBuffer _bb)
	{
		return GetRootAsIClaimDynamicEntityRewardType(_bb, default);
	}

	public static IClaimDynamicEntityRewardType GetRootAsIClaimDynamicEntityRewardType(ByteBuffer _bb, IClaimDynamicEntityRewardType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClaimDynamicEntityRewardType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClaimDynamicEntityRewardType> CreateIClaimDynamicEntityRewardType(FlatBufferBuilder builder, EDynamicEntityRewardType Type = EDynamicEntityRewardType.Traffic)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClaimDynamicEntityRewardType(builder);
	}

	public static void StartIClaimDynamicEntityRewardType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicEntityRewardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClaimDynamicEntityRewardType> EndIClaimDynamicEntityRewardType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClaimDynamicEntityRewardType>(builder.EndTable());
	}

	public IClaimDynamicEntityRewardTypeT UnPack()
	{
		IClaimDynamicEntityRewardTypeT claimDynamicEntityRewardTypeT = new IClaimDynamicEntityRewardTypeT();
		UnPackTo(claimDynamicEntityRewardTypeT);
		return claimDynamicEntityRewardTypeT;
	}

	public void UnPackTo(IClaimDynamicEntityRewardTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClaimDynamicEntityRewardType> Pack(FlatBufferBuilder builder, IClaimDynamicEntityRewardTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClaimDynamicEntityRewardType(builder, _o.Type);
	}
}
