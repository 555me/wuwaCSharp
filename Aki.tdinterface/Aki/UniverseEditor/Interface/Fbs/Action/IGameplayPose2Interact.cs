using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGameplayPose2Interact : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameplayPose2Interact GetRootAsIGameplayPose2Interact(ByteBuffer _bb)
	{
		return GetRootAsIGameplayPose2Interact(_bb, default);
	}

	public static IGameplayPose2Interact GetRootAsIGameplayPose2Interact(ByteBuffer _bb, IGameplayPose2Interact obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameplayPose2Interact __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameplayPose2Interact> CreateIGameplayPose2Interact(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGameplayPose2Interact(builder);
	}

	public static void StartIGameplayPose2Interact(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGameplayPose2Interact> EndIGameplayPose2Interact(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameplayPose2Interact>(builder.EndTable());
	}

	public IGameplayPose2InteractT UnPack()
	{
		IGameplayPose2InteractT gameplayPose2InteractT = new IGameplayPose2InteractT();
		UnPackTo(gameplayPose2InteractT);
		return gameplayPose2InteractT;
	}

	public void UnPackTo(IGameplayPose2InteractT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGameplayPose2Interact> Pack(FlatBufferBuilder builder, IGameplayPose2InteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGameplayPose2Interact(builder, _o.Type);
	}
}
