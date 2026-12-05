using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsGramophonePlayingMusic : IFlatbufferObject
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

	public int TargetGramophone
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

	public IGramophoneCheckCondition? CheckCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IGramophoneCheckCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckIsGramophonePlayingMusic GetRootAsICheckIsGramophonePlayingMusic(ByteBuffer _bb)
	{
		return GetRootAsICheckIsGramophonePlayingMusic(_bb, default);
	}

	public static ICheckIsGramophonePlayingMusic GetRootAsICheckIsGramophonePlayingMusic(ByteBuffer _bb, ICheckIsGramophonePlayingMusic obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsGramophonePlayingMusic __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsGramophonePlayingMusic> CreateICheckIsGramophonePlayingMusic(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int TargetGramophone = 0, Offset<IGramophoneCheckCondition> CheckConditionOffset = default(Offset<IGramophoneCheckCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCheckCondition(builder, CheckConditionOffset);
		AddTargetGramophone(builder, TargetGramophone);
		AddType(builder, Type);
		return EndICheckIsGramophonePlayingMusic(builder);
	}

	public static void StartICheckIsGramophonePlayingMusic(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetGramophone(FlatBufferBuilder builder, int targetGramophone)
	{
		builder.AddInt(1, targetGramophone, 0);
	}

	public static void AddCheckCondition(FlatBufferBuilder builder, Offset<IGramophoneCheckCondition> checkConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, checkConditionOffset.Value, 0);
	}

	public static Offset<ICheckIsGramophonePlayingMusic> EndICheckIsGramophonePlayingMusic(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsGramophonePlayingMusic>(builder.EndTable());
	}

	public ICheckIsGramophonePlayingMusicT UnPack()
	{
		ICheckIsGramophonePlayingMusicT checkIsGramophonePlayingMusicT = new ICheckIsGramophonePlayingMusicT();
		UnPackTo(checkIsGramophonePlayingMusicT);
		return checkIsGramophonePlayingMusicT;
	}

	public void UnPackTo(ICheckIsGramophonePlayingMusicT _o)
	{
		_o.Type = Type;
		_o.TargetGramophone = TargetGramophone;
		_o.CheckCondition = (CheckCondition.HasValue ? CheckCondition.Value.UnPack() : null);
	}

	public static Offset<ICheckIsGramophonePlayingMusic> Pack(FlatBufferBuilder builder, ICheckIsGramophonePlayingMusicT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGramophoneCheckCondition> checkConditionOffset = ((_o.CheckCondition == null) ? default(Offset<IGramophoneCheckCondition>) : IGramophoneCheckCondition.Pack(builder, _o.CheckCondition));
		return CreateICheckIsGramophonePlayingMusic(builder, _o.Type, _o.TargetGramophone, checkConditionOffset);
	}
}
