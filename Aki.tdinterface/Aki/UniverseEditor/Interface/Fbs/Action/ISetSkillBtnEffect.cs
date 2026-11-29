using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetSkillBtnEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillButtonType SkillBtnType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillButtonType.None;
			}
			return (ESkillButtonType)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public IMusicBattleBtnEffect? SkillBtnEffectData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMusicBattleBtnEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Time
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetSkillBtnEffect GetRootAsISetSkillBtnEffect(ByteBuffer _bb)
	{
		return GetRootAsISetSkillBtnEffect(_bb, default);
	}

	public static ISetSkillBtnEffect GetRootAsISetSkillBtnEffect(ByteBuffer _bb, ISetSkillBtnEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetSkillBtnEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetSkillBtnEffect> CreateISetSkillBtnEffect(FlatBufferBuilder builder, ESkillButtonType SkillBtnType = ESkillButtonType.None, Offset<IMusicBattleBtnEffect> SkillBtnEffectDataOffset = default(Offset<IMusicBattleBtnEffect>), float Time = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTime(builder, Time);
		AddSkillBtnEffectData(builder, SkillBtnEffectDataOffset);
		AddSkillBtnType(builder, SkillBtnType);
		return EndISetSkillBtnEffect(builder);
	}

	public static void StartISetSkillBtnEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSkillBtnType(FlatBufferBuilder builder, ESkillButtonType skillBtnType)
	{
		builder.AddUshort(0, (ushort)skillBtnType, (ushort)0);
	}

	public static void AddSkillBtnEffectData(FlatBufferBuilder builder, Offset<IMusicBattleBtnEffect> skillBtnEffectDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, skillBtnEffectDataOffset.Value, 0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(2, time, 0.0);
	}

	public static Offset<ISetSkillBtnEffect> EndISetSkillBtnEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetSkillBtnEffect>(builder.EndTable());
	}

	public ISetSkillBtnEffectT UnPack()
	{
		ISetSkillBtnEffectT setSkillBtnEffectT = new ISetSkillBtnEffectT();
		UnPackTo(setSkillBtnEffectT);
		return setSkillBtnEffectT;
	}

	public void UnPackTo(ISetSkillBtnEffectT _o)
	{
		_o.SkillBtnType = SkillBtnType;
		_o.SkillBtnEffectData = (SkillBtnEffectData.HasValue ? SkillBtnEffectData.Value.UnPack() : null);
		_o.Time = Time;
	}

	public static Offset<ISetSkillBtnEffect> Pack(FlatBufferBuilder builder, ISetSkillBtnEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMusicBattleBtnEffect> skillBtnEffectDataOffset = ((_o.SkillBtnEffectData == null) ? default(Offset<IMusicBattleBtnEffect>) : IMusicBattleBtnEffect.Pack(builder, _o.SkillBtnEffectData));
		return CreateISetSkillBtnEffect(builder, _o.SkillBtnType, skillBtnEffectDataOffset, _o.Time);
	}
}
