using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMusicBattleBtnEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillBtnEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillBtnEffectType.MusicBattleBtnEffect;
			}
			return (ESkillBtnEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMusicBattleBtnEffect GetRootAsIMusicBattleBtnEffect(ByteBuffer _bb)
	{
		return GetRootAsIMusicBattleBtnEffect(_bb, default);
	}

	public static IMusicBattleBtnEffect GetRootAsIMusicBattleBtnEffect(ByteBuffer _bb, IMusicBattleBtnEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMusicBattleBtnEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMusicBattleBtnEffect> CreateIMusicBattleBtnEffect(FlatBufferBuilder builder, ESkillBtnEffectType Type = ESkillBtnEffectType.MusicBattleBtnEffect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIMusicBattleBtnEffect(builder);
	}

	public static void StartIMusicBattleBtnEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillBtnEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IMusicBattleBtnEffect> EndIMusicBattleBtnEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMusicBattleBtnEffect>(builder.EndTable());
	}

	public IMusicBattleBtnEffectT UnPack()
	{
		IMusicBattleBtnEffectT musicBattleBtnEffectT = new IMusicBattleBtnEffectT();
		UnPackTo(musicBattleBtnEffectT);
		return musicBattleBtnEffectT;
	}

	public void UnPackTo(IMusicBattleBtnEffectT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IMusicBattleBtnEffect> Pack(FlatBufferBuilder builder, IMusicBattleBtnEffectT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMusicBattleBtnEffect(builder, _o.Type);
	}
}
