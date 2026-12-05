using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IPlayerTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTargetType.Player;
			}
			return (ECommonTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerTarget GetRootAsIPlayerTarget(ByteBuffer _bb)
	{
		return GetRootAsIPlayerTarget(_bb, default);
	}

	public static IPlayerTarget GetRootAsIPlayerTarget(ByteBuffer _bb, IPlayerTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerTarget> CreateIPlayerTarget(FlatBufferBuilder builder, ECommonTargetType Type = ECommonTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerTarget(builder);
	}

	public static void StartIPlayerTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerTarget> EndIPlayerTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerTarget>(builder.EndTable());
	}

	public IPlayerTargetT UnPack()
	{
		IPlayerTargetT playerTargetT = new IPlayerTargetT();
		UnPackTo(playerTargetT);
		return playerTargetT;
	}

	public void UnPackTo(IPlayerTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerTarget> Pack(FlatBufferBuilder builder, IPlayerTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerTarget(builder, _o.Type);
	}
}
