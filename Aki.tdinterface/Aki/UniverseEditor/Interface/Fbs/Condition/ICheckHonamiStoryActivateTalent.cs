using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckHonamiStoryActivateTalent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TalentId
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

	public bool IsActivated
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckHonamiStoryActivateTalent GetRootAsICheckHonamiStoryActivateTalent(ByteBuffer _bb)
	{
		return GetRootAsICheckHonamiStoryActivateTalent(_bb, default);
	}

	public static ICheckHonamiStoryActivateTalent GetRootAsICheckHonamiStoryActivateTalent(ByteBuffer _bb, ICheckHonamiStoryActivateTalent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckHonamiStoryActivateTalent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckHonamiStoryActivateTalent> CreateICheckHonamiStoryActivateTalent(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TalentId = 0, bool IsActivated = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTalentId(builder, TalentId);
		AddIsActivated(builder, IsActivated);
		AddType(builder, Type);
		return EndICheckHonamiStoryActivateTalent(builder);
	}

	public static void StartICheckHonamiStoryActivateTalent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTalentId(FlatBufferBuilder builder, int talentId)
	{
		builder.AddInt(1, talentId, 0);
	}

	public static void AddIsActivated(FlatBufferBuilder builder, bool isActivated)
	{
		builder.AddBool(2, isActivated, false);
	}

	public static Offset<ICheckHonamiStoryActivateTalent> EndICheckHonamiStoryActivateTalent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckHonamiStoryActivateTalent>(builder.EndTable());
	}

	public ICheckHonamiStoryActivateTalentT UnPack()
	{
		ICheckHonamiStoryActivateTalentT checkHonamiStoryActivateTalentT = new ICheckHonamiStoryActivateTalentT();
		UnPackTo(checkHonamiStoryActivateTalentT);
		return checkHonamiStoryActivateTalentT;
	}

	public void UnPackTo(ICheckHonamiStoryActivateTalentT _o)
	{
		_o.Type = Type;
		_o.TalentId = TalentId;
		_o.IsActivated = IsActivated;
	}

	public static Offset<ICheckHonamiStoryActivateTalent> Pack(FlatBufferBuilder builder, ICheckHonamiStoryActivateTalentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckHonamiStoryActivateTalent(builder, _o.Type, _o.TalentId, _o.IsActivated);
	}
}
