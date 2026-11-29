using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractAdditionalInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractAdditionalInfoType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractAdditionalInfoType.FishingPoint;
			}
			return (EInteractAdditionalInfoType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractAdditionalInfo GetRootAsIInteractAdditionalInfo(ByteBuffer _bb)
	{
		return GetRootAsIInteractAdditionalInfo(_bb, default);
	}

	public static IInteractAdditionalInfo GetRootAsIInteractAdditionalInfo(ByteBuffer _bb, IInteractAdditionalInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractAdditionalInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractAdditionalInfo> CreateIInteractAdditionalInfo(FlatBufferBuilder builder, EInteractAdditionalInfoType Type = EInteractAdditionalInfoType.FishingPoint)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractAdditionalInfo(builder);
	}

	public static void StartIInteractAdditionalInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractAdditionalInfoType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractAdditionalInfo> EndIInteractAdditionalInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractAdditionalInfo>(builder.EndTable());
	}

	public IInteractAdditionalInfoT UnPack()
	{
		IInteractAdditionalInfoT interactAdditionalInfoT = new IInteractAdditionalInfoT();
		UnPackTo(interactAdditionalInfoT);
		return interactAdditionalInfoT;
	}

	public void UnPackTo(IInteractAdditionalInfoT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractAdditionalInfo> Pack(FlatBufferBuilder builder, IInteractAdditionalInfoT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractAdditionalInfo(builder, _o.Type);
	}
}
