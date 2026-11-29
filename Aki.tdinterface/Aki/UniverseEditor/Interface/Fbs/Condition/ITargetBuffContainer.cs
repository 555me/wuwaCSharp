using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ITargetBuffContainer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetBuffContainer Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetBuffContainer.Monster;
			}
			return (ETargetBuffContainer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITargetBuffContainer GetRootAsITargetBuffContainer(ByteBuffer _bb)
	{
		return GetRootAsITargetBuffContainer(_bb, default);
	}

	public static ITargetBuffContainer GetRootAsITargetBuffContainer(ByteBuffer _bb, ITargetBuffContainer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetBuffContainer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITargetBuffContainer> CreateITargetBuffContainer(FlatBufferBuilder builder, ETargetBuffContainer Type = ETargetBuffContainer.Monster)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITargetBuffContainer(builder);
	}

	public static void StartITargetBuffContainer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetBuffContainer type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITargetBuffContainer> EndITargetBuffContainer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetBuffContainer>(builder.EndTable());
	}

	public ITargetBuffContainerT UnPack()
	{
		ITargetBuffContainerT targetBuffContainerT = new ITargetBuffContainerT();
		UnPackTo(targetBuffContainerT);
		return targetBuffContainerT;
	}

	public void UnPackTo(ITargetBuffContainerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITargetBuffContainer> Pack(FlatBufferBuilder builder, ITargetBuffContainerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITargetBuffContainer(builder, _o.Type);
	}
}
