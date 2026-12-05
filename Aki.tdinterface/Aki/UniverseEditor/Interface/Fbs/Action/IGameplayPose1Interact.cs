using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGameplayPose1Interact : IFlatbufferObject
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

	public static IGameplayPose1Interact GetRootAsIGameplayPose1Interact(ByteBuffer _bb)
	{
		return GetRootAsIGameplayPose1Interact(_bb, default);
	}

	public static IGameplayPose1Interact GetRootAsIGameplayPose1Interact(ByteBuffer _bb, IGameplayPose1Interact obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameplayPose1Interact __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameplayPose1Interact> CreateIGameplayPose1Interact(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGameplayPose1Interact(builder);
	}

	public static void StartIGameplayPose1Interact(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGameplayPose1Interact> EndIGameplayPose1Interact(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameplayPose1Interact>(builder.EndTable());
	}

	public IGameplayPose1InteractT UnPack()
	{
		IGameplayPose1InteractT gameplayPose1InteractT = new IGameplayPose1InteractT();
		UnPackTo(gameplayPose1InteractT);
		return gameplayPose1InteractT;
	}

	public void UnPackTo(IGameplayPose1InteractT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGameplayPose1Interact> Pack(FlatBufferBuilder builder, IGameplayPose1InteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGameplayPose1Interact(builder, _o.Type);
	}
}
