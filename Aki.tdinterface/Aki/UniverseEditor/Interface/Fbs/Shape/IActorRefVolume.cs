using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IActorRefVolume : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETriggerShape Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETriggerShape.Box;
			}
			return (ETriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorRefVolume GetRootAsIActorRefVolume(ByteBuffer _bb)
	{
		return GetRootAsIActorRefVolume(_bb, default);
	}

	public static IActorRefVolume GetRootAsIActorRefVolume(ByteBuffer _bb, IActorRefVolume obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorRefVolume __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorRefVolume> CreateIActorRefVolume(FlatBufferBuilder builder, ETriggerShape Type = ETriggerShape.Box)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIActorRefVolume(builder);
	}

	public static void StartIActorRefVolume(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETriggerShape type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IActorRefVolume> EndIActorRefVolume(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorRefVolume>(builder.EndTable());
	}

	public IActorRefVolumeT UnPack()
	{
		IActorRefVolumeT actorRefVolumeT = new IActorRefVolumeT();
		UnPackTo(actorRefVolumeT);
		return actorRefVolumeT;
	}

	public void UnPackTo(IActorRefVolumeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IActorRefVolume> Pack(FlatBufferBuilder builder, IActorRefVolumeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorRefVolume(builder, _o.Type);
	}
}
