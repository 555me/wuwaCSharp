using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IHasUpgradableVision : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFormationRoleInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFormationRoleInfoType.RoleLevel;
			}
			return (EFormationRoleInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHasUpgradableVisionType Option
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EHasUpgradableVisionType.AnyRole;
			}
			return (EHasUpgradableVisionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHasUpgradableVision GetRootAsIHasUpgradableVision(ByteBuffer _bb)
	{
		return GetRootAsIHasUpgradableVision(_bb, default);
	}

	public static IHasUpgradableVision GetRootAsIHasUpgradableVision(ByteBuffer _bb, IHasUpgradableVision obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHasUpgradableVision __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHasUpgradableVision> CreateIHasUpgradableVision(FlatBufferBuilder builder, EFormationRoleInfoType Type = EFormationRoleInfoType.RoleLevel, EHasUpgradableVisionType Option = EHasUpgradableVisionType.AnyRole)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, Option);
		AddType(builder, Type);
		return EndIHasUpgradableVision(builder);
	}

	public static void StartIHasUpgradableVision(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFormationRoleInfoType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, EHasUpgradableVisionType option)
	{
		builder.AddByte(1, (byte)option, (byte)0);
	}

	public static Offset<IHasUpgradableVision> EndIHasUpgradableVision(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHasUpgradableVision>(builder.EndTable());
	}

	public IHasUpgradableVisionT UnPack()
	{
		IHasUpgradableVisionT hasUpgradableVisionT = new IHasUpgradableVisionT();
		UnPackTo(hasUpgradableVisionT);
		return hasUpgradableVisionT;
	}

	public void UnPackTo(IHasUpgradableVisionT _o)
	{
		_o.Type = Type;
		_o.Option = Option;
	}

	public static Offset<IHasUpgradableVision> Pack(FlatBufferBuilder builder, IHasUpgradableVisionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHasUpgradableVision(builder, _o.Type, _o.Option);
	}
}
