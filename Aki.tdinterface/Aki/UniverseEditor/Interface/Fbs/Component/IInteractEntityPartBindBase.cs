using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractEntityPartBindBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEntityPartBindType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEntityPartBindType.Prefab;
			}
			return (EInteractEntityPartBindType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractEntityPartBindBase GetRootAsIInteractEntityPartBindBase(ByteBuffer _bb)
	{
		return GetRootAsIInteractEntityPartBindBase(_bb, default);
	}

	public static IInteractEntityPartBindBase GetRootAsIInteractEntityPartBindBase(ByteBuffer _bb, IInteractEntityPartBindBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractEntityPartBindBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractEntityPartBindBase> CreateIInteractEntityPartBindBase(FlatBufferBuilder builder, EInteractEntityPartBindType Type = EInteractEntityPartBindType.Prefab)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractEntityPartBindBase(builder);
	}

	public static void StartIInteractEntityPartBindBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractEntityPartBindType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractEntityPartBindBase> EndIInteractEntityPartBindBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractEntityPartBindBase>(builder.EndTable());
	}

	public IInteractEntityPartBindBaseT UnPack()
	{
		IInteractEntityPartBindBaseT interactEntityPartBindBaseT = new IInteractEntityPartBindBaseT();
		UnPackTo(interactEntityPartBindBaseT);
		return interactEntityPartBindBaseT;
	}

	public void UnPackTo(IInteractEntityPartBindBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractEntityPartBindBase> Pack(FlatBufferBuilder builder, IInteractEntityPartBindBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractEntityPartBindBase(builder, _o.Type);
	}
}
