using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographSubTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographSubTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographSubTargetType.SpecificRole;
			}
			return (EPhotographSubTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographSubTarget GetRootAsIPhotographSubTarget(ByteBuffer _bb)
	{
		return GetRootAsIPhotographSubTarget(_bb, default);
	}

	public static IPhotographSubTarget GetRootAsIPhotographSubTarget(ByteBuffer _bb, IPhotographSubTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographSubTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographSubTarget> CreateIPhotographSubTarget(FlatBufferBuilder builder, EPhotographSubTargetType Type = EPhotographSubTargetType.SpecificRole)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhotographSubTarget(builder);
	}

	public static void StartIPhotographSubTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographSubTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhotographSubTarget> EndIPhotographSubTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographSubTarget>(builder.EndTable());
	}

	public IPhotographSubTargetT UnPack()
	{
		IPhotographSubTargetT photographSubTargetT = new IPhotographSubTargetT();
		UnPackTo(photographSubTargetT);
		return photographSubTargetT;
	}

	public void UnPackTo(IPhotographSubTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhotographSubTarget> Pack(FlatBufferBuilder builder, IPhotographSubTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhotographSubTarget(builder, _o.Type);
	}
}
