using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseSkillCheckByVisionShowId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUseSkillCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUseSkillCheckType.CheckSkillGenre;
			}
			return (EUseSkillCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int VisionId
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

	public static IUseSkillCheckByVisionShowId GetRootAsIUseSkillCheckByVisionShowId(ByteBuffer _bb)
	{
		return GetRootAsIUseSkillCheckByVisionShowId(_bb, default);
	}

	public static IUseSkillCheckByVisionShowId GetRootAsIUseSkillCheckByVisionShowId(ByteBuffer _bb, IUseSkillCheckByVisionShowId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseSkillCheckByVisionShowId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseSkillCheckByVisionShowId> CreateIUseSkillCheckByVisionShowId(FlatBufferBuilder builder, EUseSkillCheckType Type = EUseSkillCheckType.CheckSkillGenre, int VisionId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddVisionId(builder, VisionId);
		AddType(builder, Type);
		return EndIUseSkillCheckByVisionShowId(builder);
	}

	public static void StartIUseSkillCheckByVisionShowId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUseSkillCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVisionId(FlatBufferBuilder builder, int visionId)
	{
		builder.AddInt(1, visionId, 0);
	}

	public static Offset<IUseSkillCheckByVisionShowId> EndIUseSkillCheckByVisionShowId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseSkillCheckByVisionShowId>(builder.EndTable());
	}

	public IUseSkillCheckByVisionShowIdT UnPack()
	{
		IUseSkillCheckByVisionShowIdT useSkillCheckByVisionShowIdT = new IUseSkillCheckByVisionShowIdT();
		UnPackTo(useSkillCheckByVisionShowIdT);
		return useSkillCheckByVisionShowIdT;
	}

	public void UnPackTo(IUseSkillCheckByVisionShowIdT _o)
	{
		_o.Type = Type;
		_o.VisionId = VisionId;
	}

	public static Offset<IUseSkillCheckByVisionShowId> Pack(FlatBufferBuilder builder, IUseSkillCheckByVisionShowIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUseSkillCheckByVisionShowId(builder, _o.Type, _o.VisionId);
	}
}
