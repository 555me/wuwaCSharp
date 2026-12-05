using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICustomSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCommonTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCommonTarget.NONE;
			}
			return (TCommonTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomSkill GetRootAsICustomSkill(ByteBuffer _bb)
	{
		return GetRootAsICustomSkill(_bb, default);
	}

	public static ICustomSkill GetRootAsICustomSkill(ByteBuffer _bb, ICustomSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterTarget TargetAsIAssistCharacterTarget()
	{
		return this.Target<IAssistCharacterTarget>().Value;
	}

	public IPlayerTarget TargetAsIPlayerTarget()
	{
		return this.Target<IPlayerTarget>().Value;
	}

	public static Offset<ICustomSkill> CreateICustomSkill(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, TCommonTarget Target_type = TCommonTarget.NONE, int TargetOffset = 0, int SkillId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSkillId(builder, SkillId);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICustomSkill(builder);
	}

	public static void StartICustomSkill(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCommonTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddSkillId(FlatBufferBuilder builder, int skillId)
	{
		builder.AddInt(3, skillId, 0);
	}

	public static Offset<ICustomSkill> EndICustomSkill(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomSkill>(builder.EndTable());
	}

	public ICustomSkillT UnPack()
	{
		ICustomSkillT customSkillT = new ICustomSkillT();
		UnPackTo(customSkillT);
		return customSkillT;
	}

	public void UnPackTo(ICustomSkillT _o)
	{
		_o.Type = Type;
		_o.Target = new TCommonTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCommonTarget.IAssistCharacterTarget:
			_o.Target.Value = (this.Target<IAssistCharacterTarget>().HasValue ? this.Target<IAssistCharacterTarget>().Value.UnPack() : null);
			break;
		case TCommonTarget.IPlayerTarget:
			_o.Target.Value = (this.Target<IPlayerTarget>().HasValue ? this.Target<IPlayerTarget>().Value.UnPack() : null);
			break;
		}
		_o.SkillId = SkillId;
	}

	public static Offset<ICustomSkill> Pack(FlatBufferBuilder builder, ICustomSkillT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCommonTarget target_type = ((_o.Target != null) ? _o.Target.Type : TCommonTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TCommonTargetUnion.Pack(builder, _o.Target) : 0);
		return CreateICustomSkill(builder, _o.Type, target_type, targetOffset, _o.SkillId);
	}
}
