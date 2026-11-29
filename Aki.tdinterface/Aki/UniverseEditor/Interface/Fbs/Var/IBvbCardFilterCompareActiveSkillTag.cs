using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCompareActiveSkillTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActiveSkillTag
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbCardFilterCompareActiveSkillTag GetRootAsIBvbCardFilterCompareActiveSkillTag(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCompareActiveSkillTag(_bb, default);
	}

	public static IBvbCardFilterCompareActiveSkillTag GetRootAsIBvbCardFilterCompareActiveSkillTag(ByteBuffer _bb, IBvbCardFilterCompareActiveSkillTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCompareActiveSkillTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterCompareActiveSkillTag> CreateIBvbCardFilterCompareActiveSkillTag(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, int ActiveSkillTag = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActiveSkillTag(builder, ActiveSkillTag);
		AddType(builder, Type);
		return EndIBvbCardFilterCompareActiveSkillTag(builder);
	}

	public static void StartIBvbCardFilterCompareActiveSkillTag(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActiveSkillTag(FlatBufferBuilder builder, int activeSkillTag)
	{
		builder.AddInt(1, activeSkillTag, 0);
	}

	public static Offset<IBvbCardFilterCompareActiveSkillTag> EndIBvbCardFilterCompareActiveSkillTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCompareActiveSkillTag>(builder.EndTable());
	}

	public IBvbCardFilterCompareActiveSkillTagT UnPack()
	{
		IBvbCardFilterCompareActiveSkillTagT bvbCardFilterCompareActiveSkillTagT = new IBvbCardFilterCompareActiveSkillTagT();
		UnPackTo(bvbCardFilterCompareActiveSkillTagT);
		return bvbCardFilterCompareActiveSkillTagT;
	}

	public void UnPackTo(IBvbCardFilterCompareActiveSkillTagT _o)
	{
		_o.Type = Type;
		_o.ActiveSkillTag = ActiveSkillTag;
	}

	public static Offset<IBvbCardFilterCompareActiveSkillTag> Pack(FlatBufferBuilder builder, IBvbCardFilterCompareActiveSkillTagT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterCompareActiveSkillTag(builder, _o.Type, _o.ActiveSkillTag);
	}
}
