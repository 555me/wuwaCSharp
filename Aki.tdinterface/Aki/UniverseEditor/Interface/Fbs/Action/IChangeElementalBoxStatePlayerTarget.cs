using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeElementalBoxStatePlayerTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeElementalBoxStateTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeElementalBoxStateTargetType.Player;
			}
			return (EChangeElementalBoxStateTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeElementalBoxStatePlayerTarget GetRootAsIChangeElementalBoxStatePlayerTarget(ByteBuffer _bb)
	{
		return GetRootAsIChangeElementalBoxStatePlayerTarget(_bb, default);
	}

	public static IChangeElementalBoxStatePlayerTarget GetRootAsIChangeElementalBoxStatePlayerTarget(ByteBuffer _bb, IChangeElementalBoxStatePlayerTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeElementalBoxStatePlayerTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeElementalBoxStatePlayerTarget> CreateIChangeElementalBoxStatePlayerTarget(FlatBufferBuilder builder, EChangeElementalBoxStateTargetType Type = EChangeElementalBoxStateTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIChangeElementalBoxStatePlayerTarget(builder);
	}

	public static void StartIChangeElementalBoxStatePlayerTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeElementalBoxStateTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IChangeElementalBoxStatePlayerTarget> EndIChangeElementalBoxStatePlayerTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeElementalBoxStatePlayerTarget>(builder.EndTable());
	}

	public IChangeElementalBoxStatePlayerTargetT UnPack()
	{
		IChangeElementalBoxStatePlayerTargetT changeElementalBoxStatePlayerTargetT = new IChangeElementalBoxStatePlayerTargetT();
		UnPackTo(changeElementalBoxStatePlayerTargetT);
		return changeElementalBoxStatePlayerTargetT;
	}

	public void UnPackTo(IChangeElementalBoxStatePlayerTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IChangeElementalBoxStatePlayerTarget> Pack(FlatBufferBuilder builder, IChangeElementalBoxStatePlayerTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeElementalBoxStatePlayerTarget(builder, _o.Type);
	}
}
