using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExhibitItemType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExhibitItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExhibitItemType.Phantom;
			}
			return (EExhibitItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExhibitItemType GetRootAsIExhibitItemType(ByteBuffer _bb)
	{
		return GetRootAsIExhibitItemType(_bb, default);
	}

	public static IExhibitItemType GetRootAsIExhibitItemType(ByteBuffer _bb, IExhibitItemType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExhibitItemType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExhibitItemType> CreateIExhibitItemType(FlatBufferBuilder builder, EExhibitItemType Type = EExhibitItemType.Phantom)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExhibitItemType(builder);
	}

	public static void StartIExhibitItemType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExhibitItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExhibitItemType> EndIExhibitItemType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExhibitItemType>(builder.EndTable());
	}

	public IExhibitItemTypeT UnPack()
	{
		IExhibitItemTypeT exhibitItemTypeT = new IExhibitItemTypeT();
		UnPackTo(exhibitItemTypeT);
		return exhibitItemTypeT;
	}

	public void UnPackTo(IExhibitItemTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExhibitItemType> Pack(FlatBufferBuilder builder, IExhibitItemTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExhibitItemType(builder, _o.Type);
	}
}
