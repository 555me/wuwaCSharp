using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoEntityBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoEntityBase GetRootAsIWuWaGoEntityBase(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoEntityBase(_bb, default);
	}

	public static IWuWaGoEntityBase GetRootAsIWuWaGoEntityBase(ByteBuffer _bb, IWuWaGoEntityBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoEntityBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoEntityBase> CreateIWuWaGoEntityBase(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWuWaGoEntityBase(builder);
	}

	public static void StartIWuWaGoEntityBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWuWaGoEntityBase> EndIWuWaGoEntityBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoEntityBase>(builder.EndTable());
	}

	public IWuWaGoEntityBaseT UnPack()
	{
		IWuWaGoEntityBaseT wuWaGoEntityBaseT = new IWuWaGoEntityBaseT();
		UnPackTo(wuWaGoEntityBaseT);
		return wuWaGoEntityBaseT;
	}

	public void UnPackTo(IWuWaGoEntityBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWuWaGoEntityBase> Pack(FlatBufferBuilder builder, IWuWaGoEntityBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoEntityBase(builder, _o.Type);
	}
}
