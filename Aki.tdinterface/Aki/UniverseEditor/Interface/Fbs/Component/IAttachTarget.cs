using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAttachTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachType.Actor;
			}
			return (EAttachType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAttachTarget GetRootAsIAttachTarget(ByteBuffer _bb)
	{
		return GetRootAsIAttachTarget(_bb, default);
	}

	public static IAttachTarget GetRootAsIAttachTarget(ByteBuffer _bb, IAttachTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAttachTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAttachTarget> CreateIAttachTarget(FlatBufferBuilder builder, EAttachType Type = EAttachType.Actor)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAttachTarget(builder);
	}

	public static void StartIAttachTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAttachTarget> EndIAttachTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAttachTarget>(builder.EndTable());
	}

	public IAttachTargetT UnPack()
	{
		IAttachTargetT attachTargetT = new IAttachTargetT();
		UnPackTo(attachTargetT);
		return attachTargetT;
	}

	public void UnPackTo(IAttachTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAttachTarget> Pack(FlatBufferBuilder builder, IAttachTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAttachTarget(builder, _o.Type);
	}
}
