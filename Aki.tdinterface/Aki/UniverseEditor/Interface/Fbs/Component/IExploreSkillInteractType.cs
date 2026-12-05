using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillInteractType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillInteractType GetRootAsIExploreSkillInteractType(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillInteractType(_bb, default);
	}

	public static IExploreSkillInteractType GetRootAsIExploreSkillInteractType(ByteBuffer _bb, IExploreSkillInteractType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillInteractType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillInteractType> CreateIExploreSkillInteractType(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExploreSkillInteractType(builder);
	}

	public static void StartIExploreSkillInteractType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExploreSkillInteractType> EndIExploreSkillInteractType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillInteractType>(builder.EndTable());
	}

	public IExploreSkillInteractTypeT UnPack()
	{
		IExploreSkillInteractTypeT exploreSkillInteractTypeT = new IExploreSkillInteractTypeT();
		UnPackTo(exploreSkillInteractTypeT);
		return exploreSkillInteractTypeT;
	}

	public void UnPackTo(IExploreSkillInteractTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExploreSkillInteractType> Pack(FlatBufferBuilder builder, IExploreSkillInteractTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreSkillInteractType(builder, _o.Type);
	}
}
