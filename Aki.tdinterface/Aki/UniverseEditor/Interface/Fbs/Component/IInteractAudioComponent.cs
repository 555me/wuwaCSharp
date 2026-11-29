using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractAudioComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EInteractAudioMaterial CollisionMaterial
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EInteractAudioMaterial.GrowSolution;
			}
			return (EInteractAudioMaterial)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAudioEventConfig? InteractEventConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAudioEventConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractAudioComponent GetRootAsIInteractAudioComponent(ByteBuffer _bb)
	{
		return GetRootAsIInteractAudioComponent(_bb, default);
	}

	public static IInteractAudioComponent GetRootAsIInteractAudioComponent(ByteBuffer _bb, IInteractAudioComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractAudioComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractAudioComponent> CreateIInteractAudioComponent(FlatBufferBuilder builder, bool Disabled = false, EInteractAudioMaterial CollisionMaterial = EInteractAudioMaterial.GrowSolution, Offset<IAudioEventConfig> InteractEventConfigOffset = default(Offset<IAudioEventConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddInteractEventConfig(builder, InteractEventConfigOffset);
		AddNullMask(builder, NullMask);
		AddCollisionMaterial(builder, CollisionMaterial);
		AddDisabled(builder, Disabled);
		return EndIInteractAudioComponent(builder);
	}

	public static void StartIInteractAudioComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddCollisionMaterial(FlatBufferBuilder builder, EInteractAudioMaterial collisionMaterial)
	{
		builder.AddByte(1, (byte)collisionMaterial, (byte)0);
	}

	public static void AddInteractEventConfig(FlatBufferBuilder builder, Offset<IAudioEventConfig> interactEventConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, interactEventConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IInteractAudioComponent> EndIInteractAudioComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractAudioComponent>(builder.EndTable());
	}

	public IInteractAudioComponentT UnPack()
	{
		IInteractAudioComponentT interactAudioComponentT = new IInteractAudioComponentT();
		UnPackTo(interactAudioComponentT);
		return interactAudioComponentT;
	}

	public void UnPackTo(IInteractAudioComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.CollisionMaterial = CollisionMaterial;
		_o.InteractEventConfig = (InteractEventConfig.HasValue ? InteractEventConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractAudioComponent> Pack(FlatBufferBuilder builder, IInteractAudioComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAudioEventConfig> interactEventConfigOffset = ((_o.InteractEventConfig == null) ? default(Offset<IAudioEventConfig>) : IAudioEventConfig.Pack(builder, _o.InteractEventConfig));
		return CreateIInteractAudioComponent(builder, _o.Disabled, _o.CollisionMaterial, interactEventConfigOffset, _o.NullMask);
	}
}
